// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Text;

namespace StyleSharp.Analyzers;

/// <summary>
/// Inserts (or removes) documentation stub elements for the coverage rules:
/// <c>&lt;param&gt;</c> (SST1611), <c>&lt;returns&gt;</c> (SST1615), a stray
/// <c>&lt;returns&gt;</c> removal (SST1617), and <c>&lt;typeparam&gt;</c>
/// (SST1618), plus the extension-block coverage rules <c>&lt;param&gt;</c>
/// (SST1655) and <c>&lt;typeparam&gt;</c> (SST1656). The summary rules (including
/// the extension-block SST1654) are intentionally not fixed — an empty summary
/// stub adds no value, and for members it would just re-trigger SST1606.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(DocumentationStubCodeFixProvider))]
[Shared]
public sealed class DocumentationStubCodeFixProvider : CodeFixProvider
{
    /// <summary>The attribute that names the parameter or type parameter an element documents.</summary>
    private const string NameAttributePrefix = "name=\"";

    /// <summary>The characters that end a tag name in the element text.</summary>
    private static readonly char[] TagNameTerminators = [' ', '>'];

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArrays.Of(
        DocumentationRules.ParametersMustBeDocumented.Id,
        DocumentationRules.ReturnValueMustBeDocumented.Id,
        DocumentationRules.VoidMustNotHaveReturn.Id,
        DocumentationRules.TypeParametersMustBeDocumented.Id,
        DocumentationRules.ExtensionBlockParametersMustBeDocumented.Id,
        DocumentationRules.ExtensionBlockTypeParametersMustBeDocumented.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetRequiredSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        foreach (var diagnostic in context.Diagnostics)
        {
            var node = root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true);
            if (OwningMember(node) is not { } member)
            {
                continue;
            }

            Register(context, diagnostic, node, member);
        }
    }

    /// <summary>Inserts a new documentation line for <paramref name="element"/> just above the member.</summary>
    /// <param name="document">The document being fixed.</param>
    /// <param name="member">The member declaration.</param>
    /// <param name="element">The documentation element text.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The updated document.</returns>
    /// <remarks>
    /// A diagnostic is resolved against the tree it was reported on, and another fix can document the member
    /// before this one runs. Inserting then produces a second element with the same name, which the compiler
    /// rejects, so the member's documentation is re-read before the stub is written.
    /// </remarks>
    internal static async Task<Document> InsertElementAsync(Document document, SyntaxNode member, string element, CancellationToken cancellationToken)
    {
        if (AlreadyDocuments(member, element))
        {
            return document;
        }

        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var newLine = LayoutFixHelpers.DetectNewLine(text);
        if (element.StartsWith("<returns>", StringComparison.Ordinal)
            && XmlDocumentationHelper.GetDocumentationComment(member) is { } documentation)
        {
            return InsertReturns(document, documentation, text, element, newLine, member);
        }

        var insertion = $"/// {element}{newLine}{Indent(member)}";
        return document.WithText(text.WithChanges(new TextChange(new(member.GetFirstToken().SpanStart, 0), insertion)));
    }

    /// <summary>Inserts returns documentation in the conventional element order.</summary>
    /// <param name="document">The document being fixed.</param>
    /// <param name="documentation">The existing documentation comment.</param>
    /// <param name="text">The document text.</param>
    /// <param name="element">The returns element text.</param>
    /// <param name="newLine">The document's line ending.</param>
    /// <param name="member">The documented member.</param>
    /// <returns>The updated document.</returns>
    private static Document InsertReturns(
        Document document,
        DocumentationCommentTriviaSyntax documentation,
        SourceText text,
        string element,
        string newLine,
        SyntaxNode member)
    {
        var returnsRank = DocumentationElementOrder.RankOf("returns");
        foreach (var node in documentation.Content)
        {
            if (DocumentationElementOrder.NameOf(node) is not { } name || DocumentationElementOrder.RankOf(name) <= returnsRank)
            {
                continue;
            }

            var start = node.SpanStart;
            var line = text.Lines.GetLineFromPosition(start);
            var prefix = text.ToString(TextSpan.FromBounds(line.Start, start));
            var insertion = prefix.Trim() == "///" ? $"{element}{newLine}{prefix}" : element;
            return document.WithText(text.WithChanges(new TextChange(new(start, 0), insertion)));
        }

        var change = documentation.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia)
            ? GetBlockReturnsChange(documentation, text, element)
            : new TextChange(new(member.GetFirstToken().SpanStart, 0), $"/// {element}{newLine}{Indent(member)}");
        return change is { } edit ? document.WithText(text.WithChanges(edit)) : document;
    }

    /// <summary>Places a returns element inside the closing delimiter of a block comment.</summary>
    /// <param name="documentation">The existing block comment.</param>
    /// <param name="text">The document text.</param>
    /// <param name="element">The returns element text.</param>
    /// <returns>The insertion, or null when there is no closing delimiter.</returns>
    private static TextChange? GetBlockReturnsChange(DocumentationCommentTriviaSyntax documentation, SourceText text, string element)
    {
        var span = documentation.FullSpan;
        var closingDelimiter = text.ToString(span).LastIndexOf("*/", StringComparison.Ordinal);
        return closingDelimiter >= 0 ? new TextChange(new(span.Start + closingDelimiter, 0), $"{element} ") : null;
    }

    /// <summary>Returns whether the member's documentation already carries the element about to be inserted.</summary>
    /// <param name="member">The member declaration.</param>
    /// <param name="element">The documentation element text.</param>
    /// <returns><see langword="true"/> when an element of the same name, and same <c>name</c> attribute, is present.</returns>
    private static bool AlreadyDocuments(SyntaxNode member, string element)
    {
        if (XmlDocumentationHelper.GetDocumentationComment(member) is not { } documentation)
        {
            return false;
        }

        var nameEnd = element.IndexOfAny(TagNameTerminators, 1);
        if (nameEnd < 1)
        {
            return false;
        }

        var elementName = element.AsSpan(1, nameEnd - 1);
        var attributeStart = element.IndexOf(NameAttributePrefix, StringComparison.Ordinal);
        ReadOnlySpan<char> nameAttribute = default;
        if (attributeStart >= 0)
        {
            attributeStart += NameAttributePrefix.Length;
            var attributeEnd = element.IndexOf('"', attributeStart);
            if (attributeEnd < 0)
            {
                return false;
            }

            nameAttribute = element.AsSpan(attributeStart, attributeEnd - attributeStart);
        }

        foreach (var node in documentation.Content)
        {
            if (XmlDocumentationHelper.GetElementName(node) is not { } name
                || !elementName.SequenceEqual(name.AsSpan()))
            {
                continue;
            }

            if (attributeStart < 0 || HasNameAttribute(node, nameAttribute))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Compares a present name attribute with the requested value without copying it.</summary>
    /// <param name="node">The documentation element.</param>
    /// <param name="expected">The requested name attribute value.</param>
    /// <returns>Whether the attribute is present and matches the value ordinally.</returns>
    private static bool HasNameAttribute(XmlNodeSyntax node, ReadOnlySpan<char> expected)
    {
        var name = XmlDocumentationHelper.NameAttribute(node);
        return name is not null && expected.SequenceEqual(name.AsSpan());
    }

    /// <summary>Registers the appropriate stub fix for one diagnostic.</summary>
    /// <param name="context">The code fix context.</param>
    /// <param name="diagnostic">The diagnostic being fixed.</param>
    /// <param name="node">The node at the diagnostic location.</param>
    /// <param name="member">The owning member declaration.</param>
    private static void Register(CodeFixContext context, Diagnostic diagnostic, SyntaxNode node, SyntaxNode member)
    {
        if (diagnostic.Id == DocumentationRules.VoidMustNotHaveReturn.Id)
        {
            context.RegisterCodeFix(
                CodeAction.Create("Remove <returns>", token => RemoveReturnsAsync(context.Document, member, token), equivalenceKey: "RemoveReturns"),
                diagnostic);
            return;
        }

        var element = ElementFor(diagnostic.Id, node);
        if (element is null)
        {
            return;
        }

        context.RegisterCodeFix(
            CodeAction.Create(
                "Add documentation element",
                token => AddElementAsync(context.Document, member, element, token),
                equivalenceKey: $"Add:{element}"),
            diagnostic);
    }

    /// <summary>Fills a returns element for an async method whose task carries no result.</summary>
    /// <param name="document">The document being fixed.</param>
    /// <param name="member">The documented member.</param>
    /// <param name="element">The requested documentation element.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The updated document.</returns>
    private static async Task<Document> AddElementAsync(Document document, SyntaxNode member, string element, CancellationToken cancellationToken)
    {
        if (element == "<returns></returns>" && member is MethodDeclarationSyntax method && method.Modifiers.Any(SyntaxKind.AsyncKeyword))
        {
            var model = await document.GetRequiredSemanticModelAsync(cancellationToken).ConfigureAwait(false);
            if (model.GetTypeInfo(method.ReturnType, cancellationToken).Type is INamedTypeSymbol { Arity: 0 } type
                && (SymbolEqualityComparer.Default.Equals(type, model.Compilation.GetTypeByMetadataName("System.Threading.Tasks.Task"))
                    || SymbolEqualityComparer.Default.Equals(type, model.Compilation.GetTypeByMetadataName("System.Threading.Tasks.ValueTask"))))
            {
                element = "<returns>A task that represents the asynchronous operation.</returns>";
            }
        }

        return await InsertElementAsync(document, member, element, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Returns the documentation element text to insert for a diagnostic, or <see langword="null"/>.</summary>
    /// <param name="id">The diagnostic id.</param>
    /// <param name="node">The node at the diagnostic location.</param>
    /// <returns>The element text, or <see langword="null"/>.</returns>
    private static string? ElementFor(string id, SyntaxNode node)
    {
        if (id == DocumentationRules.ReturnValueMustBeDocumented.Id)
        {
            return "<returns></returns>";
        }

        if (id == DocumentationRules.ParametersMustBeDocumented.Id || id == DocumentationRules.ExtensionBlockParametersMustBeDocumented.Id)
        {
            return node.FirstAncestorOrSelf<ParameterSyntax>() is { } parameter
                ? $"<param name=\"{parameter.Identifier.ValueText}\"></param>"
                : null;
        }

        if (id != DocumentationRules.TypeParametersMustBeDocumented.Id && id != DocumentationRules.ExtensionBlockTypeParametersMustBeDocumented.Id)
        {
            return null;
        }

        return node.FirstAncestorOrSelf<TypeParameterSyntax>() is { } typeParameter
            ? $"<typeparam name=\"{typeParameter.Identifier.ValueText}\"></typeparam>"
            : null;
    }

    /// <summary>Removes the <c>&lt;returns&gt;</c> documentation line from the member.</summary>
    /// <param name="document">The document being fixed.</param>
    /// <param name="member">The member declaration.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The updated document.</returns>
    private static async Task<Document> RemoveReturnsAsync(Document document, SyntaxNode member, CancellationToken cancellationToken)
    {
        var documentation = XmlDocumentationHelper.GetDocumentationComment(member);
        if (documentation is null || XmlDocumentationHelper.FindElement(documentation, "returns") is not { } returns)
        {
            return document;
        }

        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var startLine = text.Lines.GetLineFromPosition(returns.SpanStart);
        var endLine = text.Lines.GetLineFromPosition(returns.Span.End);
        return document.WithText(text.WithChanges(new TextChange(TextSpan.FromBounds(startLine.Start, endLine.EndIncludingLineBreak), string.Empty)));
    }

    /// <summary>Returns the nearest ancestor (or self) that owns a documentation comment.</summary>
    /// <param name="node">The starting node.</param>
    /// <returns>The owning member declaration, or <see langword="null"/>.</returns>
    private static SyntaxNode? OwningMember(SyntaxNode node)
    {
        for (var current = node; current is not null; current = current.Parent)
        {
            if (current is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax or MethodDeclarationSyntax
                or ConstructorDeclarationSyntax or PropertyDeclarationSyntax or IndexerDeclarationSyntax
                or EventDeclarationSyntax or EnumMemberDeclarationSyntax)
            {
                return current;
            }
        }

        return null;
    }

    /// <summary>Returns the leading whitespace indentation of a member declaration.</summary>
    /// <param name="member">The member declaration.</param>
    /// <returns>The indentation string.</returns>
    private static string Indent(SyntaxNode member)
    {
        var leading = member.GetLeadingTrivia();
        for (var i = leading.Count - 1; i >= 0; i--)
        {
            if (leading[i].IsKind(SyntaxKind.WhitespaceTrivia))
            {
                return leading[i].ToString();
            }
        }

        return string.Empty;
    }
}
