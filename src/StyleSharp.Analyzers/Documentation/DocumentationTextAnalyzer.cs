// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>
/// Reports documentation summaries whose prose falls short of basic quality checks: it
/// should begin with a capital letter (SST1628), contain more than one word (SST1630), be
/// made up mostly of letters rather than symbols (SST1631), and meet a minimum length
/// (SST1632). All four are opt-in by default.
/// </summary>
/// <remarks>
/// Diagnostics: SST1627, SST1628, SST1630, SST1631, SST1632.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class DocumentationTextAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The minimum number of characters expected in a meaningful summary.</summary>
    private const int MinimumLength = 4;

    /// <summary>The documentation-comment node kinds the rule inspects.</summary>
    private static readonly ImmutableArray<SyntaxKind> HandledKinds = ImmutableArrays.Of(
        SyntaxKind.SingleLineDocumentationCommentTrivia,
        SyntaxKind.MultiLineDocumentationCommentTrivia);

    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(
        DocumentationRules.TextBeginsWithCapital,
        DocumentationRules.TextContainsWhitespace,
        DocumentationRules.TextCharacterPercentage,
        DocumentationRules.TextMinimumLength,
        DocumentationRules.DocumentationTextNotEmpty);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterSyntaxNodeAction(Analyze, HandledKinds);
    }

    /// <summary>Runs the summary text-quality checks for a documentation comment.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var documentation = (DocumentationCommentTriviaSyntax)context.Node;
        CheckEmptySections(context, documentation);
        if (XmlDocumentationHelper.FindElement(documentation, "summary") is not { } summary)
        {
            return;
        }

        var text = XmlDocumentationHelper.NormalizedText(summary);
        if (text.Length == 0)
        {
            return;
        }

        var location = summary.GetLocation();
        CheckCapital(context, summary, text, location);
        CheckLength(context, text, location);
        if (IsCodeCaption(summary))
        {
            return;
        }

        CheckWhitespace(context, text, location);
        CheckPercentage(context, text, location);
    }

    /// <summary>Reports empty non-summary section elements.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="documentation">The documentation comment.</param>
    private static void CheckEmptySections(in SyntaxNodeAnalysisContext context, DocumentationCommentTriviaSyntax documentation)
    {
        for (var i = 0; i < documentation.Content.Count; i++)
        {
            if (documentation.Content[i] is not XmlElementSyntax element
                || !IsSectionElement(element.StartTag.Name.LocalName.ValueText.AsSpan())
                || HasChildElement(element)
                || XmlDocumentationHelper.NormalizedText(element).Length > 0)
            {
                continue;
            }

            context.ReportDiagnostic(Diagnostic.Create(DocumentationRules.DocumentationTextNotEmpty, element.GetLocation()));
        }
    }

    /// <summary>Returns whether an XML element contains another XML element.</summary>
    /// <param name="element">The element to inspect.</param>
    /// <returns><see langword="true"/> when a child element is present.</returns>
    private static bool HasChildElement(XmlElementSyntax element)
    {
        for (var i = 0; i < element.Content.Count; i++)
        {
            if (element.Content[i] is XmlElementSyntax or XmlEmptyElementSyntax)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether an element is a prose section that must contain text.</summary>
    /// <param name="name">The element name.</param>
    /// <returns><see langword="true"/> for handled section elements.</returns>
    private static bool IsSectionElement(ReadOnlySpan<char> name) =>
        name.SequenceEqual("remarks".AsSpan())
            || name.SequenceEqual("para".AsSpan())
            || name.SequenceEqual("note".AsSpan())
            || name.SequenceEqual("example".AsSpan())
            || name.SequenceEqual("value".AsSpan())
            || name.SequenceEqual("returns".AsSpan());

    /// <summary>Reports a summary that does not begin with a capital letter.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="summary">The summary element.</param>
    /// <param name="text">The normalized summary text.</param>
    /// <param name="location">The summary location.</param>
    private static void CheckCapital(in SyntaxNodeAnalysisContext context, XmlNodeSyntax summary, string text, Location location)
    {
        if (!char.IsLetter(text[0]) || !char.IsLower(text[0]) || BeginsWithElement(summary))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(DocumentationRules.TextBeginsWithCapital, location));
    }

    /// <summary>Returns whether a summary opens with an element rather than prose.</summary>
    /// <param name="summary">The summary element.</param>
    /// <returns><see langword="true"/> when the first thing in the summary is another element.</returns>
    /// <remarks>
    /// A summary that opens with <c>&lt;c&gt;</c>, <c>&lt;see&gt;</c> or a <c>&lt;paramref&gt;</c> starts with
    /// a code fragment or a name, whose casing the language decides and the author may not change. There is no
    /// sentence-initial letter to capitalise, and capitalising the one inside the element would break it.
    /// </remarks>
    private static bool BeginsWithElement(XmlNodeSyntax summary)
    {
        // Only called when normalized text starts with a lowercase letter, so `summary` is a non-empty XmlElementSyntax.
        var element = (XmlElementSyntax)summary;
        var i = 0;

        while (true)
        {
            switch (element.Content[i])
            {
                case XmlElementSyntax or XmlEmptyElementSyntax:
                    return true;
                case XmlTextSyntax text when HasLetterOrDigit(text):
                    return false;
            }
            i++;
        }
    }

    /// <summary>Returns whether a summary is a caption for a code form rather than prose.</summary>
    /// <param name="summary">The summary element.</param>
    /// <returns><see langword="true"/> when everything outside the summary's elements is punctuation.</returns>
    /// <remarks>
    /// A member whose whole meaning is one code form is documented as that form —
    /// <c>&lt;summary&gt;&lt;c&gt;while (true)&lt;/c&gt;.&lt;/summary&gt;</c>. Its spacing and its ratio of
    /// letters to symbols are the language's, not the author's, so the prose measures say nothing about it.
    /// </remarks>
    private static bool IsCodeCaption(XmlNodeSyntax summary)
    {
        if (summary is not XmlElementSyntax element || !HasChildElement(element))
        {
            return false;
        }

        for (var i = 0; i < element.Content.Count; i++)
        {
            if (element.Content[i] is XmlTextSyntax text && HasLetterOrDigit(text))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Returns whether a text node carries anything but punctuation and spacing.</summary>
    /// <param name="text">The text node to inspect.</param>
    /// <returns><see langword="true"/> when a letter or digit is present.</returns>
    private static bool HasLetterOrDigit(XmlTextSyntax text)
    {
        var tokens = text.TextTokens;
        for (var i = 0; i < tokens.Count; i++)
        {
            var value = tokens[i].ValueText;
            for (var j = 0; j < value.Length; j++)
            {
                if (char.IsLetterOrDigit(value[j]))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Reports a summary that is a single word (contains no whitespace).</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="text">The normalized summary text.</param>
    /// <param name="location">The summary location.</param>
    private static void CheckWhitespace(in SyntaxNodeAnalysisContext context, string text, Location location)
    {
        if (text.IndexOf(' ') >= 0)
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(DocumentationRules.TextContainsWhitespace, location));
    }

    /// <summary>Reports a summary made up mostly of non-letter characters.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="text">The normalized summary text.</param>
    /// <param name="location">The summary location.</param>
    private static void CheckPercentage(in SyntaxNodeAnalysisContext context, string text, Location location)
    {
        var letters = 0;
        foreach (var character in text)
        {
            if (char.IsLetter(character) || char.IsWhiteSpace(character))
            {
                letters++;
            }
        }

        if (letters >= text.Length - letters)
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(DocumentationRules.TextCharacterPercentage, location));
    }

    /// <summary>Reports a summary shorter than the minimum meaningful length.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="text">The normalized summary text.</param>
    /// <param name="location">The summary location.</param>
    private static void CheckLength(in SyntaxNodeAnalysisContext context, string text, Location location)
    {
        if (text.Length >= MinimumLength)
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(DocumentationRules.TextMinimumLength, location));
    }
}
