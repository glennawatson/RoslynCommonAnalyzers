// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers;

/// <summary>
/// Allocation-free navigation over XML documentation comments. Everything works
/// directly on the parsed trivia (no strings are materialized) so a member's
/// documentation can be checked once, cheaply, in a single pass.
/// </summary>
internal static class XmlDocumentationHelper
{
    /// <summary>The name of the element that takes its documentation from another member.</summary>
    private const string InheritDocElementName = "inheritdoc";

    /// <summary>Returns the documentation comment attached to <paramref name="member"/>, or <see langword="null"/>.</summary>
    /// <param name="member">The member declaration.</param>
    /// <returns>The documentation comment trivia, or <see langword="null"/>.</returns>
    internal static DocumentationCommentTriviaSyntax? GetDocumentationComment(SyntaxNode member)
    {
        foreach (var trivia in member.GetLeadingTrivia())
        {
            if ((trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                && trivia.GetStructure() is DocumentationCommentTriviaSyntax documentation)
            {
                return documentation;
            }
        }

        return null;
    }

    /// <summary>Returns the first top-level element named <paramref name="name"/>, or <see langword="null"/>.</summary>
    /// <param name="documentation">The documentation comment.</param>
    /// <param name="name">The element name (e.g. <c>summary</c>).</param>
    /// <returns>The matching node, or <see langword="null"/>.</returns>
    internal static XmlNodeSyntax? FindElement(DocumentationCommentTriviaSyntax documentation, string name)
    {
        foreach (var node in documentation.Content)
        {
            if (GetElementName(node) == name)
            {
                return node;
            }
        }

        return null;
    }

    /// <summary>Returns whether the documentation contains a top-level element named <paramref name="name"/>.</summary>
    /// <param name="documentation">The documentation comment.</param>
    /// <param name="name">The element name.</param>
    /// <returns><see langword="true"/> when present.</returns>
    internal static bool HasElement(DocumentationCommentTriviaSyntax documentation, string name) =>
        FindElement(documentation, name) is not null;

    /// <summary>Returns whether the documentation uses <c>&lt;inheritdoc&gt;</c> (so content rules are skipped).</summary>
    /// <param name="documentation">The documentation comment.</param>
    /// <returns><see langword="true"/> when an inheritdoc element is present.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsInheritDoc(DocumentationCommentTriviaSyntax documentation) =>
        HasElement(documentation, InheritDocElementName);

    /// <summary>Returns whether a declaration documents a further part of a partial declaration.</summary>
    /// <param name="member">The declaration carrying the documentation.</param>
    /// <param name="documentation">The documentation comment.</param>
    /// <returns><see langword="true"/> when the part describes itself with <c>&lt;content&gt;</c>.</returns>
    /// <remarks>
    /// A partial declaration is one type described in several files. One part carries the
    /// <c>&lt;summary&gt;</c> that says what the type is; the rest say what they add, in a
    /// <c>&lt;content&gt;</c> element. Repeating the summary in every part would state the same thing
    /// several times and leave the reader to work out which copy is authoritative.
    /// </remarks>
    internal static bool DocumentsPartialContent(SyntaxNode member, DocumentationCommentTriviaSyntax documentation) =>
        member is MemberDeclarationSyntax declaration
            && ModifierListHelper.Contains(declaration.Modifiers, SyntaxKind.PartialKeyword)
            && FindElement(documentation, "content") is { } content
            && HasText(content);

    /// <summary>Returns whether the documentation's <c>&lt;inheritdoc&gt;</c> names the member it inherits from.</summary>
    /// <param name="documentation">The documentation comment.</param>
    /// <returns><see langword="true"/> when the inheritdoc element carries a <c>cref</c> attribute.</returns>
    /// <remarks>
    /// <c>&lt;inheritdoc cref="..."/&gt;</c> takes its documentation from the member it names, which need not
    /// be a base type or an implemented interface — it can be any documented member at all. Rules that reason
    /// about what a bare inheritdoc would inherit from have nothing to say about that form.
    /// </remarks>
    internal static bool HasInheritDocCref(DocumentationCommentTriviaSyntax documentation) =>
        FindElement(documentation, InheritDocElementName) is { } element && HasCref(element);

    /// <summary>Returns whether an element contains a nested <c>&lt;inheritdoc&gt;</c> (so its content is inherited).</summary>
    /// <param name="element">The element to scan.</param>
    /// <returns><see langword="true"/> when an inheritdoc descendant is present.</returns>
    internal static bool ContainsInheritDoc(XmlNodeSyntax element)
    {
        var found = false;
        _ = DescendantTraversalHelper.VisitDescendants<XmlNodeSyntax, bool>(element, ref found, VisitInheritDocNode);
        return found;
    }

    /// <summary>Returns the <c>&lt;param name="..."&gt;</c> element documenting <paramref name="parameterName"/>, or <see langword="null"/>.</summary>
    /// <param name="documentation">The documentation comment.</param>
    /// <param name="parameterName">The parameter name.</param>
    /// <returns>The matching element, or <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static XmlNodeSyntax? FindParameterElement(DocumentationCommentTriviaSyntax documentation, string parameterName) =>
        FindNamedElement(documentation, "param", parameterName);

    /// <summary>Returns the <c>&lt;typeparam name="..."&gt;</c> element documenting <paramref name="typeParameterName"/>, or <see langword="null"/>.</summary>
    /// <param name="documentation">The documentation comment.</param>
    /// <param name="typeParameterName">The type parameter name.</param>
    /// <returns>The matching element, or <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static XmlNodeSyntax? FindTypeParameterElement(DocumentationCommentTriviaSyntax documentation, string typeParameterName) =>
        FindNamedElement(documentation, "typeparam", typeParameterName);

    /// <summary>Returns the first element named <paramref name="elementName"/> whose name attribute equals <paramref name="nameAttribute"/>.</summary>
    /// <param name="documentation">The documentation comment.</param>
    /// <param name="elementName">The element name (e.g. <c>param</c>).</param>
    /// <param name="nameAttribute">The required name attribute value.</param>
    /// <returns>The matching node, or <see langword="null"/>.</returns>
    internal static XmlNodeSyntax? FindNamedElement(DocumentationCommentTriviaSyntax documentation, string elementName, string nameAttribute)
    {
        foreach (var node in documentation.Content)
        {
            if (GetElementName(node) == elementName && NameAttribute(node) == nameAttribute)
            {
                return node;
            }
        }

        return null;
    }

    /// <summary>Returns the value of a node's <c>name</c> attribute, or <see langword="null"/>.</summary>
    /// <param name="node">The element node.</param>
    /// <returns>The name attribute value, or <see langword="null"/>.</returns>
    internal static string? NameAttribute(XmlNodeSyntax node)
    {
        var attributes = node switch
        {
            XmlElementSyntax element => element.StartTag.Attributes,
            XmlEmptyElementSyntax element => element.Attributes,
            _ => default
        };

        foreach (var attribute in attributes)
        {
            if (attribute is XmlNameAttributeSyntax nameAttribute)
            {
                return nameAttribute.Identifier.Identifier.ValueText;
            }
        }

        return null;
    }

    /// <summary>Returns the simple name an element's <c>cref</c> attribute refers to, or <see langword="null"/>.</summary>
    /// <param name="node">The element node.</param>
    /// <returns>The referenced member's rightmost identifier, stripped of any generic or parameter suffix.</returns>
    /// <remarks>
    /// The cref is rendered to text, so call this only once a rule has already decided to report — never on the
    /// clean path.
    /// </remarks>
    internal static string? CrefSimpleName(XmlNodeSyntax node)
    {
        var attributes = node switch
        {
            XmlElementSyntax element => element.StartTag.Attributes,
            XmlEmptyElementSyntax element => element.Attributes,
            _ => default
        };

        foreach (var attribute in attributes)
        {
            if (attribute is XmlCrefAttributeSyntax cref)
            {
                return LastNameSegment(cref.Cref.ToString());
            }
        }

        return null;
    }

    /// <summary>Returns whether an element carries a <c>cref</c> attribute.</summary>
    /// <param name="node">The element node.</param>
    /// <returns><see langword="true"/> when a cref is present.</returns>
    internal static bool HasCref(XmlNodeSyntax node)
    {
        var attributes = node switch
        {
            XmlElementSyntax element => element.StartTag.Attributes,
            XmlEmptyElementSyntax element => element.Attributes,
            _ => default
        };

        foreach (var attribute in attributes)
        {
            if (attribute is XmlCrefAttributeSyntax)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether an element contains any non-whitespace text.</summary>
    /// <param name="node">The element node.</param>
    /// <returns><see langword="true"/> when non-whitespace text is present.</returns>
    internal static bool HasText(XmlNodeSyntax node)
    {
        if (node is not XmlElementSyntax element)
        {
            return false;
        }

        return ContainsNonWhitespace(element);
    }

    /// <summary>Returns the element's text content with runs of whitespace collapsed to single spaces and trimmed.</summary>
    /// <param name="node">The element node.</param>
    /// <returns>The normalized text, or an empty string when there is none.</returns>
    internal static string NormalizedText(XmlNodeSyntax node)
    {
        if (node is not XmlElementSyntax element)
        {
            return string.Empty;
        }

        var state = new NormalizeState(new System.Text.StringBuilder(element.Span.Length));
        _ = DescendantTraversalHelper.VisitDescendantTokens(element, ref state, AppendNormalizedToken);
        return state.Builder.ToString();
    }

    /// <summary>
    /// Appends the element's normalized prose <em>and</em> the targets of any inline references
    /// (a <c>cref</c>, a <c>paramref</c>/<c>typeparamref</c> <c>name</c>, or another attribute value
    /// such as <c>langword</c>/<c>href</c>) to <paramref name="builder"/>, forming the comparison key
    /// for duplicate-documentation detection. Including the reference target is what stops two elements
    /// whose prose matches but whose references differ — e.g. <c>&lt;see cref="Write(string)"/&gt;</c>
    /// versus <c>&lt;see cref="Write(string, int)"/&gt;</c> — from being treated as copies. Only the
    /// element's own content is walked, so the element's own start-tag attributes (such as a
    /// <c>&lt;param&gt;</c>'s <c>name</c>) never enter the key — two equally-worded parameters with
    /// different names are still a genuine duplicate. The caller owns the builder so it can be cleared
    /// and reused across a comment's elements, keeping the scan to one buffer per documentation comment.
    /// </summary>
    /// <param name="element">The element whose comparison key is built.</param>
    /// <param name="builder">The reusable buffer that receives the key.</param>
    internal static void AppendDuplicateComparisonKey(XmlElementSyntax element, System.Text.StringBuilder builder)
    {
        var state = new NormalizeState(builder);
        AppendContentKey(element.Content, ref state);
    }

    /// <summary>
    /// Determines whether an element's prose should gain a terminal period — i.e.
    /// its last significant content is plain text not already ending in terminal
    /// punctuation. Skips elements whose content ends with an inline element (e.g.
    /// <c>&lt;see/&gt;</c>) to avoid false positives.
    /// </summary>
    /// <param name="element">The prose element (summary, returns, …).</param>
    /// <param name="insertPosition">Where a period should be inserted when the method returns <see langword="true"/>.</param>
    /// <returns><see langword="true"/> when a terminal period is missing.</returns>
    internal static bool NeedsTerminalPeriod(XmlElementSyntax element, out int insertPosition)
    {
        insertPosition = -1;

        // The element ends with an inline element (e.g. <see/>): no trailing period expected.
        if (LastSignificantContent(element) is not XmlTextSyntax lastText
            || !TryGetTrailingCharacters(lastText, out var last, out var secondLast, out var position))
        {
            return false;
        }

        // Accept terminal punctuation, optionally tucked inside a closing quote/paren ('text."', '(text.)').
        if (IsTerminalPunctuation(last) || (IsClosingDelimiter(last) && IsTerminalPunctuation(secondLast)))
        {
            return false;
        }

        insertPosition = position + 1;
        return true;
    }

    /// <summary>Finds the last non-whitespace text character of a node and its absolute position.</summary>
    /// <param name="node">The node to scan.</param>
    /// <param name="character">The last non-whitespace character when found.</param>
    /// <param name="position">The absolute source position of that character when found.</param>
    /// <returns><see langword="true"/> when the node has text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool TryGetLastTextCharacter(XmlNodeSyntax node, out char character, out int position) =>
        TryGetTrailingCharacters(node, out character, out _, out position);

    /// <summary>
    /// Returns whether an element's leading prose begins with <paramref name="expected"/>.
    /// The comparison runs over the existing <c>ValueText</c> via a span (no
    /// substring is allocated); an element whose first significant content is an
    /// inline element rather than text returns <see langword="false"/>.
    /// </summary>
    /// <param name="element">The prose element.</param>
    /// <param name="expected">The expected leading text.</param>
    /// <returns><see langword="true"/> when the leading text matches.</returns>
    internal static bool LeadingTextStartsWith(XmlElementSyntax element, ReadOnlySpan<char> expected)
    {
        foreach (var node in element.Content)
        {
            if (node is not XmlTextSyntax text)
            {
                // First significant content is an inline element, not text.
                return false;
            }

            foreach (var token in text.TextTokens)
            {
                if (!token.IsKind(SyntaxKind.XmlTextLiteralToken))
                {
                    continue;
                }

                var value = token.ValueText.AsSpan();
                var start = 0;
                while (start < value.Length && char.IsWhiteSpace(value[start]))
                {
                    start++;
                }

                if (start < value.Length)
                {
                    return value[start..].StartsWith(expected, StringComparison.Ordinal);
                }
            }
        }

        return false;
    }

    /// <summary>Finds the first non-whitespace text character of an element and its absolute position.</summary>
    /// <param name="element">The element to scan.</param>
    /// <param name="character">The first non-whitespace character when found.</param>
    /// <param name="position">The absolute source position of that character when found.</param>
    /// <returns><see langword="true"/> when the element has text.</returns>
    internal static bool TryGetFirstTextCharacter(XmlElementSyntax element, out char character, out int position)
    {
        character = default;
        position = -1;
        return FindFirstTextCharacter(element, ref character, ref position);
    }

    /// <summary>Returns the member declaration a documentation node belongs to (hopping out of the structured trivia).</summary>
    /// <param name="nodeInDocumentation">A node inside a documentation comment.</param>
    /// <returns>The documented member declaration, or <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static SyntaxNode? DocumentedMember(SyntaxNode nodeInDocumentation) =>
        nodeInDocumentation.FirstAncestorOrSelf<DocumentationCommentTriviaSyntax>()?.ParentTrivia.Token.Parent;

    /// <summary>Returns whether another part of a partial declaration already documents a type parameter.</summary>
    /// <param name="model">The semantic model for the declaration's tree.</param>
    /// <param name="declaration">The declaration part being checked.</param>
    /// <param name="name">The type parameter's name.</param>
    /// <param name="cancellationToken">A token that cancels binding.</param>
    /// <returns><see langword="true"/> when a sibling part carries the <c>&lt;typeparam&gt;</c>.</returns>
    /// <remarks>
    /// The compiler rejects a second <c>&lt;typeparam&gt;</c> for the same name (CS1710), so a part is satisfied by the
    /// documentation of whichever part carries it.
    /// </remarks>
    internal static bool IsTypeParameterDocumentedOnAnotherPart(SemanticModel model, SyntaxNode declaration, string name, CancellationToken cancellationToken)
    {
        if (model.GetDeclaredSymbol(declaration, cancellationToken) is not { } symbol)
        {
            return false;
        }

        var references = symbol.DeclaringSyntaxReferences;
        for (var i = 0; i < references.Length; i++)
        {
            var part = references[i].GetSyntax(cancellationToken);
            if (part == declaration)
            {
                continue;
            }

            if (GetDocumentationComment(part) is { } sibling && FindTypeParameterElement(sibling, name) is not null)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns the local name of an XML element or empty element, or <see langword="null"/> for other nodes.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The element's local name, or <see langword="null"/>.</returns>
    internal static string? GetElementName(XmlNodeSyntax node) => node switch
    {
        XmlElementSyntax element => element.StartTag.Name.LocalName.ValueText,
        XmlEmptyElementSyntax element => element.Name.LocalName.ValueText,
        _ => null
    };

    /// <summary>Extracts the rightmost identifier from a cref's textual form, dropping any generic or parameter suffix.</summary>
    /// <param name="cref">The cref text.</param>
    /// <returns>The rightmost identifier segment.</returns>
    private static string LastNameSegment(string cref)
    {
        var end = cref.Length;
        for (var i = 0; i < cref.Length; i++)
        {
            if (cref[i] is not ('{' or '(' or '<'))
            {
                continue;
            }

            end = i;
            break;
        }

        var start = 0;
        for (var i = end - 1; i >= 0; i--)
        {
            if (cref[i] is not ('.' or ':'))
            {
                continue;
            }

            start = i + 1;
            break;
        }

        return cref.Substring(start, end - start);
    }

    /// <summary>Returns whether a character is terminal sentence punctuation.</summary>
    /// <param name="character">The character.</param>
    /// <returns><see langword="true"/> for terminal punctuation.</returns>
    private static bool IsTerminalPunctuation(char character) =>
        character is '.' or '!' or '?' or ':' or ';';

    /// <summary>Returns whether a character is a closing quote or bracket.</summary>
    /// <param name="character">The character.</param>
    /// <returns><see langword="true"/> for a closing delimiter.</returns>
    private static bool IsClosingDelimiter(char character) =>
        character is '"' or '\'' or ')' or ']' or '”' or '’';

    /// <summary>Returns the last content node of an element that has significant (non-whitespace) text or is an inline element.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The last significant content node, or <see langword="null"/>.</returns>
    private static XmlNodeSyntax? LastSignificantContent(XmlElementSyntax element)
    {
        XmlNodeSyntax? lastSignificant = null;
        foreach (var node in element.Content)
        {
            if (node is not XmlTextSyntax text)
            {
                lastSignificant = node;
            }
            else if (ContainsNonWhitespace(text))
            {
                lastSignificant = text;
            }
        }

        return lastSignificant;
    }

    /// <summary>Returns the last two non-whitespace characters (and the last one's position) of a text node.</summary>
    /// <param name="node">The text node.</param>
    /// <param name="last">The last non-whitespace character.</param>
    /// <param name="secondLast">The character before it.</param>
    /// <param name="position">The absolute source position of the last character.</param>
    /// <returns><see langword="true"/> when the node has text.</returns>
    private static bool TryGetTrailingCharacters(XmlNodeSyntax node, out char last, out char secondLast, out int position)
    {
        last = default;
        secondLast = default;
        position = -1;
        RecordTrailingCharacters(node, ref last, ref secondLast, ref position);
        return position >= 0;
    }

    /// <summary>Returns whether a node contains any non-whitespace text.</summary>
    /// <param name="node">The node.</param>
    /// <returns><see langword="true"/> when non-whitespace text is present.</returns>
    private static bool ContainsNonWhitespace(XmlNodeSyntax node)
    {
        var found = false;
        _ = DescendantTraversalHelper.VisitDescendantTokens(node, ref found, RecordNonWhitespace);
        return found;
    }

    /// <summary>Records whether a token carries non-whitespace XML text, stopping the walk once found.</summary>
    /// <param name="token">The visited token.</param>
    /// <param name="found">Set to <see langword="true"/> when non-whitespace text is present.</param>
    /// <returns><see langword="true"/> to continue scanning, or <see langword="false"/> to stop.</returns>
    private static bool RecordNonWhitespace(in SyntaxToken token, ref bool found)
    {
        if (!token.IsKind(SyntaxKind.XmlTextLiteralToken))
        {
            return true;
        }

        foreach (var character in token.ValueText)
        {
            if (char.IsWhiteSpace(character))
            {
                continue;
            }

            found = true;
            return false;
        }

        return true;
    }

    /// <summary>Appends a token's XML text to the normalized-text builder, collapsing whitespace runs to single spaces.</summary>
    /// <param name="token">The visited token.</param>
    /// <param name="state">The accumulating builder state.</param>
    /// <returns><see langword="true"/> to continue scanning.</returns>
    private static bool AppendNormalizedToken(in SyntaxToken token, ref NormalizeState state)
    {
        if (!token.IsKind(SyntaxKind.XmlTextLiteralToken))
        {
            return true;
        }

        AppendCollapsed(token.ValueText, ref state);
        return true;
    }

    /// <summary>Appends a string to the builder, collapsing runs of whitespace to single spaces.</summary>
    /// <param name="value">The text to append.</param>
    /// <param name="state">The accumulating builder state.</param>
    private static void AppendCollapsed(string value, ref NormalizeState state)
    {
        foreach (var character in value)
        {
            if (char.IsWhiteSpace(character))
            {
                state.PendingSpace = state.Builder.Length > 0;
                continue;
            }

            if (state.PendingSpace)
            {
                _ = state.Builder.Append(' ');
                state.PendingSpace = false;
            }

            _ = state.Builder.Append(character);
        }
    }

    /// <summary>Appends the comparison-key text for a node list, recursing into nested elements.</summary>
    /// <param name="content">The content nodes to walk.</param>
    /// <param name="state">The accumulating builder state.</param>
    private static void AppendContentKey(SyntaxList<XmlNodeSyntax> content, ref NormalizeState state)
    {
        foreach (var node in content)
        {
            switch (node)
            {
                case XmlTextSyntax text:
                {
                    AppendTextTokens(text, ref state);
                    break;
                }

                case XmlEmptyElementSyntax empty:
                {
                    AppendAttributeValues(empty.Attributes, ref state);
                    break;
                }

                case XmlElementSyntax inner:
                {
                    AppendAttributeValues(inner.StartTag.Attributes, ref state);
                    AppendContentKey(inner.Content, ref state);
                    break;
                }
            }
        }
    }

    /// <summary>Appends the literal text tokens of an XML text node, collapsing whitespace.</summary>
    /// <param name="text">The XML text node.</param>
    /// <param name="state">The accumulating builder state.</param>
    private static void AppendTextTokens(XmlTextSyntax text, ref NormalizeState state)
    {
        foreach (var token in text.TextTokens)
        {
            if (token.IsKind(SyntaxKind.XmlTextLiteralToken))
            {
                AppendCollapsed(token.ValueText, ref state);
            }
        }
    }

    /// <summary>Appends the distinguishing values of an inline reference's attributes (cref, name, langword, …).</summary>
    /// <param name="attributes">The attributes of an inline reference element.</param>
    /// <param name="state">The accumulating builder state.</param>
    private static void AppendAttributeValues(SyntaxList<XmlAttributeSyntax> attributes, ref NormalizeState state)
    {
        foreach (var attribute in attributes)
        {
            switch (attribute)
            {
                case XmlCrefAttributeSyntax cref:
                {
                    state.PendingSpace = state.Builder.Length > 0;
                    _ = DescendantTraversalHelper.VisitDescendantTokens(cref.Cref, ref state, AppendTokenValue);
                    break;
                }

                case XmlNameAttributeSyntax name:
                {
                    state.PendingSpace = state.Builder.Length > 0;
                    AppendCollapsed(name.Identifier.Identifier.ValueText, ref state);
                    break;
                }

                // Roslyn parses all remaining XML attributes as XmlTextAttributeSyntax.
                default:
                {
                    var value = (XmlTextAttributeSyntax)attribute;
                    state.PendingSpace = state.Builder.Length > 0;
                    foreach (var token in value.TextTokens)
                    {
                        AppendCollapsed(token.ValueText, ref state);
                    }

                    break;
                }
            }
        }
    }

    /// <summary>Appends a token's value text to the builder (used for cref tokens), collapsing whitespace.</summary>
    /// <param name="token">The visited token.</param>
    /// <param name="state">The accumulating builder state.</param>
    /// <returns><see langword="true"/> to continue scanning.</returns>
    private static bool AppendTokenValue(in SyntaxToken token, ref NormalizeState state)
    {
        AppendCollapsed(token.ValueText, ref state);
        return true;
    }

    /// <summary>Walks a node's tokens in document order for the first non-whitespace XML text character.</summary>
    /// <param name="node">The node whose tokens are walked.</param>
    /// <param name="character">Receives the first non-whitespace character when found.</param>
    /// <param name="position">Receives the absolute source position of that character when found.</param>
    /// <returns><see langword="true"/> once the character is found, which ends the walk.</returns>
    private static bool FindFirstTextCharacter(SyntaxNode node, ref char character, ref int position)
    {
        var children = node.ChildNodesAndTokens();
        for (var i = 0; i < children.Count; i++)
        {
            var child = children[i];
            if (child.AsNode() is { } childNode)
            {
                if (FindFirstTextCharacter(childNode, ref character, ref position))
                {
                    return true;
                }

                continue;
            }

            var token = child.AsToken();
            if (!token.IsKind(SyntaxKind.XmlTextLiteralToken))
            {
                continue;
            }

            var text = token.ValueText;
            var index = NextNonWhitespace(text, 0);
            if (index < 0)
            {
                continue;
            }

            character = text[index];
            position = token.SpanStart + index;
            return true;
        }

        return false;
    }

    /// <summary>Walks every token of a node, recording the last two non-whitespace XML text characters and the last one's position.</summary>
    /// <param name="node">The node whose tokens are walked.</param>
    /// <param name="last">The last non-whitespace character seen so far.</param>
    /// <param name="secondLast">The character seen before <paramref name="last"/>.</param>
    /// <param name="position">The absolute source position of <paramref name="last"/>.</param>
    private static void RecordTrailingCharacters(SyntaxNode node, ref char last, ref char secondLast, ref int position)
    {
        var children = node.ChildNodesAndTokens();
        for (var i = 0; i < children.Count; i++)
        {
            var child = children[i];
            if (child.AsNode() is { } childNode)
            {
                RecordTrailingCharacters(childNode, ref last, ref secondLast, ref position);
                continue;
            }

            var token = child.AsToken();
            if (!token.IsKind(SyntaxKind.XmlTextLiteralToken))
            {
                continue;
            }

            var text = token.ValueText;
            for (var index = NextNonWhitespace(text, 0); index >= 0; index = NextNonWhitespace(text, index + 1))
            {
                secondLast = last;
                last = text[index];

                // ValueText positions line up with the token span for XML text literals.
                position = token.SpanStart + index;
            }
        }
    }

    /// <summary>Returns the index of the first non-whitespace character at or after a start index.</summary>
    /// <param name="text">The text to scan.</param>
    /// <param name="start">The index the scan starts at.</param>
    /// <returns>The index of the character, or <c>-1</c> when only whitespace remains.</returns>
    private static int NextNonWhitespace(string text, int start)
    {
        for (var i = start; i < text.Length; i++)
        {
            if (!char.IsWhiteSpace(text[i]))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>Records whether the traversal encountered an inheritdoc element.</summary>
    /// <param name="node">The visited XML node.</param>
    /// <param name="found">Whether an inheritdoc element has been found.</param>
    /// <returns><see langword="true"/> to continue scanning, or <see langword="false"/> to stop.</returns>
    private static bool VisitInheritDocNode(XmlNodeSyntax node, ref bool found)
    {
        if (GetElementName(node) != InheritDocElementName)
        {
            return true;
        }

        found = true;
        return false;
    }

    /// <summary>Mutable accumulator for <see cref="NormalizedText"/>'s whitespace-collapsing token walk.</summary>
    /// <param name="Builder">The builder that receives the normalized text.</param>
    private record struct NormalizeState(System.Text.StringBuilder Builder)
    {
        /// <summary>Gets or sets a value indicating whether a single collapsed space is owed before the next non-whitespace character.</summary>
        public bool PendingSpace { get; set; }
    }
}
