// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace XenoAtom.Logging.Generators;

/// <summary>
/// Generates implementations for methods annotated with <c>[LogMethod]</c> and <c>[LogMethodMarkup]</c>.
/// </summary>
[Generator(LanguageNames.CSharp)]
public sealed class LogMethodGenerator : IIncrementalGenerator
{
    /// <inheritdoc />
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var logMethods = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                LogMethodUtilities.LogMethodAttributeMetadataName,
                static (node, _) => node is MethodDeclarationSyntax { AttributeLists.Count: > 0 },
                static (ctx, ct) => TryCreateGenerationResult(ctx, isMarkupMethod: false, ct));

        var logMarkupMethods = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                LogMethodUtilities.LogMethodMarkupAttributeMetadataName,
                static (node, _) => node is MethodDeclarationSyntax { AttributeLists.Count: > 0 },
                static (ctx, ct) => TryCreateGenerationResult(ctx, isMarkupMethod: true, ct));

        var generatedLogMethods = logMethods
            .Where(static result => result is not null)
            .Select(static (result, _) => result!.Value)
            .WithComparer(LogMethodGenerationResultComparer.Instance);

        var generatedLogMarkupMethods = logMarkupMethods
            .Where(static result => result is not null)
            .Select(static (result, _) => result!.Value)
            .WithComparer(LogMethodGenerationResultComparer.Instance);

        context.RegisterSourceOutput(generatedLogMethods, Emit);
        context.RegisterSourceOutput(generatedLogMarkupMethods, Emit);
    }

    private static LogMethodGenerationResult? TryCreateGenerationResult(GeneratorAttributeSyntaxContext context, bool isMarkupMethod, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (context.TargetSymbol is not IMethodSymbol methodSymbol)
        {
            return null;
        }

        if (methodSymbol.PartialImplementationPart is not null)
        {
            return null;
        }

        if (context.Attributes is not { Length: > 0 })
        {
            return null;
        }

        return GenerateMethod(context.SemanticModel.Compilation, methodSymbol, context.Attributes[0], isMarkupMethod);
    }

    private static void Emit(SourceProductionContext context, LogMethodGenerationResult result)
    {
        foreach (var diagnostic in result.Diagnostics)
        {
            context.ReportDiagnostic(diagnostic);
        }

        if (result.Source is not null && result.HintName is not null)
        {
            context.AddSource(result.HintName, result.Source);
        }
    }

    private static LogMethodGenerationResult GenerateMethod(Compilation compilation, IMethodSymbol methodSymbol, AttributeData attribute, bool isMarkupMethod)
    {
        var diagnostics = ImmutableArray.CreateBuilder<Diagnostic>();

        if (HasBothLogMethodAttributes(methodSymbol))
        {
            Report(
                diagnostics,
                LogMethodDiagnostics.InvalidMethodSignature,
                methodSymbol,
                methodSymbol.Name,
                "Only one of [LogMethod] or [LogMethodMarkup] can be applied.");
            return new LogMethodGenerationResult(null, null, diagnostics.ToImmutable());
        }

        if (!TryValidateMethod(methodSymbol, diagnostics, out var loggerParameter, out var exceptionParameter, out var propertiesParameter))
        {
            return new LogMethodGenerationResult(null, null, diagnostics.ToImmutable());
        }

        if (!TryGetLogLevel(methodSymbol, attribute, diagnostics, out var logLevelValue))
        {
            return new LogMethodGenerationResult(null, null, diagnostics.ToImmutable());
        }

        if (isMarkupMethod &&
            compilation.GetTypeByMetadataName(LogMethodUtilities.LoggerMarkupExtensionsMetadataName) is null)
        {
            Report(
                diagnostics,
                LogMethodDiagnostics.MissingMarkupSupport,
                methodSymbol,
                methodSymbol.Name);
            return new LogMethodGenerationResult(null, null, diagnostics.ToImmutable());
        }

        var messageTemplate = attribute.ConstructorArguments[1].Value as string;
        if (string.IsNullOrEmpty(messageTemplate))
        {
            Report(
                diagnostics,
                LogMethodDiagnostics.InvalidMethodSignature,
                methodSymbol,
                methodSymbol.Name,
                "The message template cannot be null or empty.");
            return new LogMethodGenerationResult(null, null, diagnostics.ToImmutable());
        }

        var nonNullTemplate = messageTemplate!;
        if (!LogMethodUtilities.TryParseTemplate(nonNullTemplate, out var tokens, out var parseError))
        {
            Report(
                diagnostics,
                LogMethodDiagnostics.TemplateParseError,
                methodSymbol,
                methodSymbol.Name,
                parseError);
            return new LogMethodGenerationResult(null, null, diagnostics.ToImmutable());
        }

        var templateParameters = BuildTemplateParameterMap(methodSymbol, loggerParameter, propertiesParameter);
        if (!ValidateTemplateParameters(methodSymbol, tokens, templateParameters, diagnostics))
        {
            return new LogMethodGenerationResult(null, null, diagnostics.ToImmutable());
        }

        var source = GenerateSource(
            compilation,
            methodSymbol,
            tokens,
            templateParameters,
            loggerParameter,
            exceptionParameter,
            propertiesParameter,
            logLevelValue,
            nonNullTemplate,
            isMarkupMethod,
            LogMethodUtilities.CapturesParameters(attribute),
            GetEventIdData(attribute, methodSymbol.Name));

        var hintName = CreateHintName(methodSymbol);
        return new LogMethodGenerationResult(hintName, source, diagnostics.ToImmutable());
    }

    private static bool TryValidateMethod(
        IMethodSymbol methodSymbol,
        ImmutableArray<Diagnostic>.Builder diagnostics,
        out IParameterSymbol loggerParameter,
        out IParameterSymbol? exceptionParameter,
        out IParameterSymbol? propertiesParameter)
    {
        loggerParameter = null!;
        exceptionParameter = null;
        propertiesParameter = null;

        if (!methodSymbol.IsStatic ||
            !methodSymbol.IsPartialDefinition ||
            !methodSymbol.ReturnsVoid ||
            methodSymbol.IsGenericMethod)
        {
            Report(
                diagnostics,
                LogMethodDiagnostics.InvalidMethodSignature,
                methodSymbol,
                methodSymbol.Name,
                "The method must be static partial void and cannot be generic.");
            return false;
        }

        if (methodSymbol.Parameters.Length == 0)
        {
            Report(
                diagnostics,
                LogMethodDiagnostics.InvalidMethodSignature,
                methodSymbol,
                methodSymbol.Name,
                "The first parameter must be a Logger.");
            return false;
        }

        var firstParameter = methodSymbol.Parameters[0];
        if (!LogMethodUtilities.IsLoggerParameter(firstParameter))
        {
            Report(
                diagnostics,
                LogMethodDiagnostics.InvalidMethodSignature,
                methodSymbol,
                methodSymbol.Name,
                "The first parameter must be a XenoAtom.Logging.Logger.");
            return false;
        }

        if (HasGenericContainingType(methodSymbol.ContainingType))
        {
            Report(
                diagnostics,
                LogMethodDiagnostics.InvalidMethodSignature,
                methodSymbol,
                methodSymbol.Name,
                "Containing types with generic parameters are not supported.");
            return false;
        }

        loggerParameter = firstParameter;

        foreach (var parameterSymbol in methodSymbol.Parameters)
        {
            if (parameterSymbol.Type.IsRefLikeType && !LogMethodUtilities.IsCharacterSpan(parameterSymbol.Type))
            {
                Report(diagnostics, LogMethodDiagnostics.InvalidMethodSignature, methodSymbol, methodSymbol.Name,
                    "Only Span<char> and ReadOnlySpan<char> ref-like parameters are supported.");
                return false;
            }

            if (parameterSymbol.RefKind != RefKind.None || parameterSymbol.IsParams || parameterSymbol.HasExplicitDefaultValue)
            {
                Report(
                    diagnostics,
                    LogMethodDiagnostics.InvalidMethodSignature,
                    methodSymbol,
                    methodSymbol.Name,
                    "ref/out/in/params/default parameters are not supported.");
                return false;
            }

            if (LogMethodUtilities.IsLogPropertiesParameter(parameterSymbol))
            {
                if (propertiesParameter is not null)
                {
                    Report(
                        diagnostics,
                        LogMethodDiagnostics.InvalidMethodSignature,
                        methodSymbol,
                        methodSymbol.Name,
                        "Only a single LogProperties parameter is supported.");
                    return false;
                }

                propertiesParameter = parameterSymbol;
                continue;
            }

            if (LogMethodUtilities.IsExceptionType(parameterSymbol.Type))
            {
                if (exceptionParameter is not null)
                {
                    Report(
                        diagnostics,
                        LogMethodDiagnostics.InvalidMethodSignature,
                        methodSymbol,
                        methodSymbol.Name,
                        "Only a single Exception parameter is supported.");
                    return false;
                }

                exceptionParameter = parameterSymbol;
            }
        }

        return true;
    }

    private static Dictionary<string, IParameterSymbol> BuildTemplateParameterMap(
        IMethodSymbol methodSymbol,
        IParameterSymbol loggerParameter,
        IParameterSymbol? propertiesParameter)
    {
        var result = new Dictionary<string, IParameterSymbol>(StringComparer.Ordinal);
        foreach (var parameterSymbol in methodSymbol.Parameters)
        {
            if (SymbolEqualityComparer.Default.Equals(parameterSymbol, loggerParameter))
            {
                continue;
            }

            if (propertiesParameter is not null && SymbolEqualityComparer.Default.Equals(parameterSymbol, propertiesParameter))
            {
                continue;
            }

            result[parameterSymbol.Name] = parameterSymbol;
        }

        return result;
    }

    private static bool ValidateTemplateParameters(
        IMethodSymbol methodSymbol,
        IEnumerable<TemplateToken> tokens,
        Dictionary<string, IParameterSymbol> templateParameters,
        ImmutableArray<Diagnostic>.Builder diagnostics)
    {
        foreach (var token in tokens)
        {
            if (!token.IsPlaceholder)
            {
                continue;
            }

            if (!templateParameters.ContainsKey(token.Text))
            {
                IParameterSymbol? match = null;
                foreach (var parameter in methodSymbol.Parameters)
                {
                    if (!templateParameters.ContainsKey(parameter.Name) ||
                        !string.Equals(parameter.Name, token.Text, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (match is not null)
                    {
                        Report(diagnostics, LogMethodDiagnostics.TemplateParseError, methodSymbol, methodSymbol.Name,
                            $"Placeholder '{token.Text}' matches more than one parameter. Use its exact case.");
                        return false;
                    }

                    match = parameter;
                }

                if (match is not null)
                {
                    templateParameters.Add(token.Text, match);
                    continue;
                }

                Report(
                    diagnostics,
                    LogMethodDiagnostics.TemplateParameterNotFound,
                    methodSymbol,
                    methodSymbol.Name,
                    token.Text);
                return false;
            }
        }

        return true;
    }

    private static bool TryGetLogLevel(
        IMethodSymbol methodSymbol,
        AttributeData attribute,
        ImmutableArray<Diagnostic>.Builder diagnostics,
        out int logLevelValue)
    {
        logLevelValue = (int)attribute.ConstructorArguments[0].Value!;
        if (LogMethodUtilities.GetLogMethodName(logLevelValue) is null)
        {
            Report(
                diagnostics,
                LogMethodDiagnostics.InvalidLogLevel,
                methodSymbol,
                methodSymbol.Name,
                LogMethodUtilities.GetLogLevelName(logLevelValue));
            return false;
        }

        return true;
    }

    private static (bool HasEventId, int EventId, string EventName) GetEventIdData(AttributeData attribute, string methodName)
    {
        var eventId = 0;
        var eventName = methodName;
        var hasEventId = false;

        foreach (var namedArgument in attribute.NamedArguments)
        {
            if (namedArgument.Key == "EventId")
            {
                eventId = (int)(namedArgument.Value.Value ?? 0);
                hasEventId = hasEventId || eventId != 0;
            }
            else if (namedArgument.Key == "EventName")
            {
                if (namedArgument.Value.Value is string name && name.Length > 0)
                {
                    eventName = name;
                }

                hasEventId = true;
            }
        }

        return (hasEventId, eventId, eventName);
    }

    private static string GenerateSource(
        Compilation compilation,
        IMethodSymbol methodSymbol,
        ImmutableArray<TemplateToken> tokens,
        IReadOnlyDictionary<string, IParameterSymbol> templateParameters,
        IParameterSymbol loggerParameter,
        IParameterSymbol? exceptionParameter,
        IParameterSymbol? propertiesParameter,
        int logLevelValue,
        string messageTemplate,
        bool isMarkupMethod,
        bool capturesParameters,
        (bool HasEventId, int EventId, string EventName) eventIdData)
    {
        var source = new StringBuilder();
        source.AppendLine("// <auto-generated/>");
        source.AppendLine("#nullable enable");

        var namespaceSymbol = methodSymbol.ContainingNamespace;
        if (!namespaceSymbol.IsGlobalNamespace)
        {
            source.Append("namespace ").Append(namespaceSymbol.ToDisplayString()).AppendLine();
            source.AppendLine("{");
        }

        var indent = namespaceSymbol.IsGlobalNamespace ? 0 : 4;

        var containingTypes = GetContainingTypes(methodSymbol.ContainingType);
        foreach (var type in containingTypes)
        {
            AppendIndent(source, indent);
            source.Append(GetAccessibilityKeyword(type.DeclaredAccessibility));
            if (type.IsStatic)
            {
                source.Append(" static");
            }

            source.Append(" partial ");
            source.Append(GetTypeKeyword(type));
            source.Append(' ');
            source.Append(LogMethodUtilities.EscapeIdentifier(type.Name));
            source.AppendLine();

            AppendIndent(source, indent);
            source.AppendLine("{");
            indent += 4;
        }

        AppendIndent(source, indent);
        var methodAccessibility = GetAccessibilityKeyword(methodSymbol.DeclaredAccessibility).Trim();
        if (methodSymbol.DeclaredAccessibility == Accessibility.Private &&
            methodSymbol.DeclaringSyntaxReferences[0].GetSyntax() is MethodDeclarationSyntax declaration &&
            !declaration.Modifiers.Any(SyntaxKind.PrivateKeyword))
        {
            // An implicit-private partial definition must also omit accessibility on its implementation.
            methodAccessibility = string.Empty;
        }

        if (methodAccessibility.Length > 0)
        {
            source.Append(methodAccessibility).Append(' ');
        }

        source.Append("static partial void ");
        source.Append(LogMethodUtilities.EscapeIdentifier(methodSymbol.Name));
        source.Append('(');
        source.Append(BuildParameterList(methodSymbol));
        source.AppendLine(")");

        AppendIndent(source, indent);
        source.AppendLine("{");
        indent += 4;

        var loggerIdentifier = LogMethodUtilities.EscapeIdentifier(loggerParameter.Name);
        AppendIndent(source, indent);
        source.Append("if (!");
        source.Append(loggerIdentifier);
        source.Append(".IsEnabled(global::XenoAtom.Logging.LogLevel.");
        source.Append(LogMethodUtilities.GetLogLevelName(logLevelValue));
        source.AppendLine("))");

        AppendIndent(source, indent);
        source.AppendLine("{");
        AppendIndent(source, indent + 4);
        source.AppendLine("return;");
        AppendIndent(source, indent);
        source.AppendLine("}");

        var level = $"global::XenoAtom.Logging.LogLevel.{LogMethodUtilities.GetLogLevelName(logLevelValue)}";
        var eventId = eventIdData.HasEventId
            ? $"new global::XenoAtom.Logging.LogEventId({eventIdData.EventId.ToString(CultureInfo.InvariantCulture)}, {LogMethodUtilities.ToStringLiteral(eventIdData.EventName)})"
            : "default";
        var attachment = exceptionParameter is null ? "null" : LogMethodUtilities.EscapeIdentifier(exceptionParameter.Name);
        var capturedParameters = capturesParameters
            ? GetCapturedParameters(methodSymbol, tokens, templateParameters, loggerParameter, exceptionParameter, propertiesParameter)
            : [];

        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var parameter in methodSymbol.Parameters)
        {
            names.Add(parameter.Name);
        }

        EmitMessage(source, indent, compilation, tokens, templateParameters, capturedParameters, propertiesParameter, loggerIdentifier,
            level, eventId, attachment, messageTemplate, isMarkupMethod, names);

        indent -= 4;
        AppendIndent(source, indent);
        source.AppendLine("}");

        foreach (var _ in containingTypes)
        {
            indent -= 4;
            AppendIndent(source, indent);
            source.AppendLine("}");
        }

        if (!namespaceSymbol.IsGlobalNamespace)
        {
            source.AppendLine("}");
        }

        return source.ToString();
    }

    /// <summary>
    /// Gets the parameters to add as properties with the name of each one: as written in the template, or else in the signature.
    /// </summary>
    private static List<(IParameterSymbol Parameter, string Name)> GetCapturedParameters(
        IMethodSymbol methodSymbol,
        ImmutableArray<TemplateToken> tokens,
        IReadOnlyDictionary<string, IParameterSymbol> templateParameters,
        params IParameterSymbol?[] excludedParameters)
    {
        var result = new List<(IParameterSymbol, string)>();
        foreach (var parameter in methodSymbol.Parameters)
        {
            if (Array.Exists(excludedParameters, excluded => SymbolEqualityComparer.Default.Equals(excluded, parameter)))
            {
                continue;
            }

            var name = parameter.Name;
            foreach (var token in tokens)
            {
                if (token.IsPlaceholder && SymbolEqualityComparer.Default.Equals(templateParameters[token.Text], parameter))
                {
                    name = token.Text;
                    break;
                }
            }

            result.Add((parameter, name));
        }

        return result;
    }

    private static void EmitMessage(
        StringBuilder source,
        int indent,
        Compilation compilation,
        ImmutableArray<TemplateToken> tokens,
        IReadOnlyDictionary<string, IParameterSymbol> templateParameters,
        List<(IParameterSymbol Parameter, string Name)> capturedParameters,
        IParameterSymbol? propertiesParameter,
        string loggerIdentifier,
        string level,
        string eventId,
        string attachment,
        string messageTemplate,
        bool isMarkupMethod,
        HashSet<string> names)
    {
        var builder = GetUniqueName("__builder", names);
        var template = isMarkupMethod ? "null" : LogMethodUtilities.ToStringLiteral(messageTemplate);
        var markup = isMarkupMethod ? ", isMarkup: true" : string.Empty;
        AppendLine(source, indent, $"using var {builder} = new global::XenoAtom.Logging.LogMessageBuilder({loggerIdentifier}, {level}, {eventId}, {attachment}, {template}{markup});");
        AppendLine(source, indent, $"if (!{builder}.IsEnabled)");
        AppendLine(source, indent, "{");
        AppendLine(source, indent + 4, "return;");
        AppendLine(source, indent, "}");
        source.AppendLine();

        var expressions = new Dictionary<IParameterSymbol, string>(SymbolEqualityComparer.Default);
        foreach (var token in tokens)
        {
            if (token.IsPlaceholder)
            {
                AddExpression(templateParameters[token.Text]);
            }
        }

        foreach (var (parameter, _) in capturedParameters)
        {
            AddExpression(parameter);
        }

        var remainingParameters = new List<(IParameterSymbol Parameter, string Name)>(capturedParameters);
        foreach (var token in tokens)
        {
            if (!token.IsPlaceholder)
            {
                AppendLine(source, indent, $"{builder}.AppendLiteral({LogMethodUtilities.ToStringLiteral(token.Text)});");
                continue;
            }

            // The first use of a parameter in the text also adds the property
            var parameter = templateParameters[token.Text];
            var value = expressions[parameter];
            var alignment = token.Alignment is { } width ? $", alignment: {width.ToString(CultureInfo.InvariantCulture)}" : string.Empty;
            var isFormattable = LogMethodUtilities.IsAllocationFriendlyType(parameter.Type, compilation) &&
                                parameter.Type.SpecialType is not (SpecialType.System_String or SpecialType.System_Boolean) &&
                                !LogMethodUtilities.IsCharacterSpan(parameter.Type) &&
                                !(parameter.Type is INamedTypeSymbol { IsGenericType: true } nullable &&
                                  nullable.ConstructedFrom.SpecialType == SpecialType.System_Nullable_T &&
                                  nullable.TypeArguments[0].SpecialType == SpecialType.System_Boolean);
            var format = isFormattable && !string.IsNullOrEmpty(token.Format) ? $", format: {LogMethodUtilities.ToStringLiteral(token.Format!)}" : string.Empty;
            var index = remainingParameters.FindIndex(captured => SymbolEqualityComparer.Default.Equals(captured.Parameter, parameter));
            if (index >= 0)
            {
                AppendLine(source, indent, $"{builder}.AppendProperty({LogMethodUtilities.ToStringLiteral(remainingParameters[index].Name)}, {value}{alignment}{format});");
                remainingParameters.RemoveAt(index);
            }
            else
            {
                AppendLine(source, indent, $"{builder}.AppendFormatted({value}{alignment}{format}, name: null);");
            }
        }

        foreach (var (parameter, name) in remainingParameters)
        {
            AppendLine(source, indent, $"{builder}.AddProperty({LogMethodUtilities.ToStringLiteral(name)}, {expressions[parameter]});");
        }

        if (propertiesParameter is not null)
        {
            AppendLine(source, indent, $"{builder}.AddProperties({LogMethodUtilities.EscapeIdentifier(propertiesParameter.Name)});");
        }

        AppendLine(source, indent, $"{builder}.Log();");

        void AddExpression(IParameterSymbol parameter)
        {
            if (expressions.ContainsKey(parameter))
            {
                return;
            }

            var identifier = LogMethodUtilities.EscapeIdentifier(parameter.Name);
            if (LogMethodUtilities.IsAllocationFriendlyType(parameter.Type, compilation))
            {
                expressions.Add(parameter, identifier);
                return;
            }

            // Unsupported values can allocate, but must be evaluated only once and must not throw into the caller.
            var value = GetUniqueName("__value", names);
            var error = GetUniqueName("__error", names);
            var nullCheck = parameter.Type.IsReferenceType || parameter.NullableAnnotation == NullableAnnotation.Annotated
                ? $"{identifier} is null ? null : "
                : string.Empty;
            AppendLine(source, indent, $"string? {value};");
            AppendLine(source, indent, "try");
            AppendLine(source, indent, "{");
            AppendLine(source, indent + 4, $"{value} = {nullCheck}global::System.Convert.ToString({identifier}, global::System.Globalization.CultureInfo.InvariantCulture);");
            AppendLine(source, indent, "}");
            AppendLine(source, indent, $"catch (global::System.Exception {error})");
            AppendLine(source, indent, "{");
            AppendLine(source, indent + 4, $"{value} = \"<format error: \" + {error}.GetType().Name + \">\";");
            AppendLine(source, indent, "}");
            expressions.Add(parameter, value);
        }
    }

    private static string GetUniqueName(string name, HashSet<string> names)
    {
        while (!names.Add(name))
        {
            name += "_";
        }

        return name;
    }

    private static string BuildParameterList(IMethodSymbol methodSymbol)
    {
        var builder = new StringBuilder();
        for (var index = 0; index < methodSymbol.Parameters.Length; index++)
        {
            var parameterSymbol = methodSymbol.Parameters[index];
            if (index > 0)
            {
                builder.Append(", ");
            }

            if (index == 0 && methodSymbol.IsExtensionMethod)
            {
                builder.Append("this ");
            }

            if (parameterSymbol.ScopedKind == ScopedKind.ScopedValue)
            {
                builder.Append("scoped ");
            }

            builder.Append(LogMethodUtilities.FormatType(parameterSymbol.Type));
            builder.Append(' ');
            builder.Append(LogMethodUtilities.EscapeIdentifier(parameterSymbol.Name));
        }

        return builder.ToString();
    }

    private static string GetAccessibilityKeyword(Accessibility accessibility)
    {
        return accessibility switch
        {
            Accessibility.Public => "public",
            Accessibility.Internal => "internal",
            Accessibility.Private => "private",
            Accessibility.Protected => "protected",
            Accessibility.ProtectedAndInternal => "private protected",
            Accessibility.ProtectedOrInternal => "protected internal",
            _ => string.Empty,
        };
    }

    private static string GetTypeKeyword(INamedTypeSymbol typeSymbol)
    {
        if (typeSymbol.IsRecord)
        {
            return typeSymbol.TypeKind == TypeKind.Struct ? "record struct" : "record class";
        }

        return typeSymbol.TypeKind == TypeKind.Struct ? "struct" : "class";
    }

    private static List<INamedTypeSymbol> GetContainingTypes(INamedTypeSymbol containingType)
    {
        var result = new List<INamedTypeSymbol>();
        var current = containingType;
        while (current is not null)
        {
            result.Add(current);
            current = current.ContainingType;
        }

        result.Reverse();
        return result;
    }

    private static bool HasGenericContainingType(INamedTypeSymbol? containingType)
    {
        var current = containingType;
        while (current is not null)
        {
            if (current.TypeParameters.Length > 0)
            {
                return true;
            }

            current = current.ContainingType;
        }

        return false;
    }

    private static bool HasBothLogMethodAttributes(IMethodSymbol methodSymbol)
    {
        var hasLogMethod = false;
        var hasLogMethodMarkup = false;
        foreach (var candidate in methodSymbol.GetAttributes())
        {
            var attributeName = candidate.AttributeClass?.ToDisplayString();
            if (attributeName == LogMethodUtilities.LogMethodAttributeMetadataName)
            {
                hasLogMethod = true;
            }
            else if (attributeName == LogMethodUtilities.LogMethodMarkupAttributeMetadataName)
            {
                hasLogMethodMarkup = true;
            }
        }

        return hasLogMethod && hasLogMethodMarkup;
    }

    private static string CreateHintName(IMethodSymbol methodSymbol)
    {
        // Overloads, and names that only differ by case, need different files. The hash of the signature keeps the name short, as it
        // can become the name of a file.
        var hash = 14695981039346656037UL;
        foreach (var character in methodSymbol.GetDocumentationCommentId()!)
        {
            hash = unchecked((hash ^ character) * 1099511628211UL);
        }

        var name = new StringBuilder();
        foreach (var character in $"{methodSymbol.ContainingType.Name}_{methodSymbol.Name}")
        {
            name.Append(char.IsLetterOrDigit(character) ? character : '_');
        }

        return $"{name}_{hash.ToString("x16", CultureInfo.InvariantCulture)}.LogMethod.g.cs";
    }

    private static void Report(
        ImmutableArray<Diagnostic>.Builder diagnostics,
        DiagnosticDescriptor descriptor,
        IMethodSymbol methodSymbol,
        params object[] arguments)
    {
        var location = methodSymbol.Locations.Length > 0 ? methodSymbol.Locations[0] : Location.None;
        diagnostics.Add(Diagnostic.Create(descriptor, location, arguments));
    }

    private static void AppendLine(StringBuilder builder, int indent, string line)
    {
        AppendIndent(builder, indent);
        builder.AppendLine(line);
    }

    private static void AppendIndent(StringBuilder builder, int indent)
    {
        if (indent > 0)
        {
            builder.Append(' ', indent);
        }
    }

    private readonly struct LogMethodGenerationResult
    {
        public LogMethodGenerationResult(string? hintName, string? source, ImmutableArray<Diagnostic> diagnostics)
        {
            HintName = hintName;
            Source = source;
            Diagnostics = diagnostics;
        }

        public string? HintName { get; }

        public string? Source { get; }

        public ImmutableArray<Diagnostic> Diagnostics { get; }
    }

    private sealed class LogMethodGenerationResultComparer : IEqualityComparer<LogMethodGenerationResult>
    {
        public static readonly LogMethodGenerationResultComparer Instance = new();

        public bool Equals(LogMethodGenerationResult x, LogMethodGenerationResult y)
        {
            if (!string.Equals(x.HintName, y.HintName, StringComparison.Ordinal) ||
                !string.Equals(x.Source, y.Source, StringComparison.Ordinal))
            {
                return false;
            }

            var xDiagnostics = x.Diagnostics;
            var yDiagnostics = y.Diagnostics;
            if (xDiagnostics.Length != yDiagnostics.Length)
            {
                return false;
            }

            for (var i = 0; i < xDiagnostics.Length; i++)
            {
                var left = xDiagnostics[i];
                var right = yDiagnostics[i];
                if (!string.Equals(left.Id, right.Id, StringComparison.Ordinal) ||
                    left.Severity != right.Severity ||
                    !string.Equals(left.GetMessage(CultureInfo.InvariantCulture), right.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return true;
        }

        public int GetHashCode(LogMethodGenerationResult obj)
        {
            unchecked
            {
                var hash = 17;
                hash = (hash * 31) + (obj.HintName is null ? 0 : StringComparer.Ordinal.GetHashCode(obj.HintName));
                hash = (hash * 31) + (obj.Source is null ? 0 : StringComparer.Ordinal.GetHashCode(obj.Source));

                foreach (var diagnostic in obj.Diagnostics)
                {
                    hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(diagnostic.Id);
                    hash = (hash * 31) + (int)diagnostic.Severity;
                    hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(diagnostic.GetMessage(CultureInfo.InvariantCulture));
                }

                return hash;
            }
        }
    }
}
