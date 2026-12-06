// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis.Text;

namespace StyleSharp.Analyzers;

/// <summary>
/// Replaces a <c>#pragma warning disable</c> directive (SST1426) with a scoped <c>[SuppressMessage]</c>
/// attribute on the nearest enclosing declaration, removing the matching <c>restore</c> directive. The
/// fix is offered only when every code on the directive is a suppressible analyzer id; a directive that
/// also carries a compiler (<c>CS</c>) code is left alone, because only a pragma can disable those.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sst1426PragmaWarningDisableCodeFixProvider))]
[Shared]
public sealed class Sst1426PragmaWarningDisableCodeFixProvider : CodeFixProvider
{
    /// <summary>The fully-qualified SuppressMessage type, emitted so the fix needs no <c>using</c>.</summary>
    private const string SuppressMessageType = "System.Diagnostics.CodeAnalysis.SuppressMessage";

    /// <summary>The placeholder justification, matching the IDE's built-in suppression fix.</summary>
    private const string PendingJustification = "<Pending>";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArrays.Of(MaintainabilityRules.PreferSuppressMessageOverPragma.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetRequiredSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        foreach (var diagnostic in context.Diagnostics)
        {
            var start = diagnostic.Location.SourceSpan.Start;
            if (!TryFindTarget(root, start, out var disable, out var member))
            {
                continue;
            }

            context.RegisterCodeFix(
                CodeAction.Create(
                    "Replace '#pragma warning disable' with [SuppressMessage]",
                    _ => Task.FromResult(Replace(context.Document, root, start, disable, member)),
                    nameof(Sst1426PragmaWarningDisableCodeFixProvider)),
                diagnostic);
        }
    }

    /// <summary>Finds an analyzer-only disable directive at a position and the one member it suppresses.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="position">The start of the directive.</param>
    /// <param name="disable">The disable directive.</param>
    /// <param name="member">The member the directive suppresses.</param>
    /// <returns><see langword="true"/> when the directive can move onto its member as an attribute.</returns>
    private static bool TryFindTarget(
        SyntaxNode root,
        int position,
        [NotNullWhen(true)] out PragmaWarningDirectiveTriviaSyntax? disable,
        [NotNullWhen(true)] out MemberDeclarationSyntax? member)
    {
        var trivia = root.FindTrivia(position);
        disable = trivia.GetStructure() as PragmaWarningDirectiveTriviaSyntax;
        member = trivia.Token.Parent?.FirstAncestorOrSelf<MemberDeclarationSyntax>();
        return disable is not null && !ContainsCompilerCode(disable) && member is not null && SuppressesOneMember(disable, member);
    }

    /// <summary>Moves the codes of an analyzer-only disable directive onto a member-level [SuppressMessage].</summary>
    /// <param name="document">The document being fixed.</param>
    /// <param name="root">The document's syntax root.</param>
    /// <param name="disableStart">The start of the disable directive.</param>
    /// <param name="disable">The disable directive.</param>
    /// <param name="member">The member the directive suppresses.</param>
    /// <returns>The updated document.</returns>
    private static Document Replace(Document document, SyntaxNode root, int disableStart, PragmaWarningDirectiveTriviaSyntax disable, MemberDeclarationSyntax member)
    {
        var movedCodes = CodesOf(disable);

        // TryFindTarget only accepts a disable that a matching restore closes.
        var restoreStart = FindMatchingRestore(disable, movedCodes)!.SpanStart;

        // Annotate the member so it can be re-found after the directive trivia is removed. Annotations do
        // not change text, so the directive spans stay valid on the annotated tree.
        var memberAnnotation = new SyntaxAnnotation();
        root = root.ReplaceNode(member, member.WithAdditionalAnnotations(memberAnnotation));

        // Each directive contributes itself and at most one indentation trivia.
        const int DirectivePairTriviaCapacity = 4;
        var removals = new List<SyntaxTrivia>(DirectivePairTriviaCapacity);
        CollectDirectiveLine(root.FindTrivia(disableStart), removals);
        CollectDirectiveLine(root.FindTrivia(restoreStart), removals);
        root = root.ReplaceTrivia(removals, static (_, _) => default);

        // Removing trivia keeps every node, so the annotated member is still in the tree.
        using var annotated = root.GetAnnotatedNodes(memberAnnotation).GetEnumerator();
        _ = annotated.MoveNext();
        var target = (MemberDeclarationSyntax)annotated.Current;
        return document.WithSyntaxRoot(root.ReplaceNode(target, AddSuppressions(target, movedCodes, LineEndingHelper.GetLineBreak(root))));
    }

    /// <summary>Reads the warning codes a directive lists.</summary>
    /// <param name="disable">The disable directive.</param>
    /// <returns>The codes, in the order written.</returns>
    private static List<string> CodesOf(PragmaWarningDirectiveTriviaSyntax disable)
    {
        var codes = new List<string>(disable.ErrorCodes.Count);
        for (var i = 0; i < disable.ErrorCodes.Count; i++)
        {
            codes.Add(PragmaWarningHelper.CodeText(disable.ErrorCodes[i]));
        }

        return codes;
    }

    /// <summary>Returns whether the directive pair covers the one member the attribute would go on.</summary>
    /// <param name="disable">The disable directive.</param>
    /// <param name="member">The member the attribute would be written on.</param>
    /// <returns><see langword="true"/> when no other member sits inside the suppressed region.</returns>
    /// <remarks>
    /// The fix erases both halves of the pair and writes one attribute. A pair that brackets several
    /// members would leave the others warning again, and a disable with no restore runs to the end of the
    /// file — neither is something one member-level attribute can stand in for.
    /// </remarks>
    private static bool SuppressesOneMember(PragmaWarningDirectiveTriviaSyntax disable, MemberDeclarationSyntax member)
    {
        if (FindMatchingRestore(disable, CodesOf(disable)) is not { } restore || member.Parent is not { } container)
        {
            return false;
        }

        var suppressed = TextSpan.FromBounds(disable.SpanStart, restore.Span.End);
        foreach (var child in container.ChildNodes())
        {
            if (child != member && child is MemberDeclarationSyntax sibling && suppressed.OverlapsWith(sibling.Span))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Returns whether a directive lists any compiler (<c>CS</c> or numeric) code.</summary>
    /// <param name="directive">The pragma directive.</param>
    /// <returns><see langword="true"/> when at least one code is a compiler warning.</returns>
    private static bool ContainsCompilerCode(PragmaWarningDirectiveTriviaSyntax directive)
    {
        var codes = directive.ErrorCodes;
        for (var i = 0; i < codes.Count; i++)
        {
            if (PragmaWarningHelper.IsCompilerWarningCode(codes[i]))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Finds the nearest following <c>restore</c> directive that lists every moved code.</summary>
    /// <param name="disable">The disable directive.</param>
    /// <param name="moved">The codes being moved.</param>
    /// <returns>The matching restore directive, or <see langword="null"/> when none is found.</returns>
    private static PragmaWarningDirectiveTriviaSyntax? FindMatchingRestore(PragmaWarningDirectiveTriviaSyntax disable, List<string> moved)
    {
        for (var directive = disable.GetNextDirective(); directive is not null; directive = directive.GetNextDirective())
        {
            if (directive is PragmaWarningDirectiveTriviaSyntax pragma
                && pragma.DisableOrRestoreKeyword.IsKind(SyntaxKind.RestoreKeyword)
                && RestoreCoversAll(pragma, moved))
            {
                return pragma;
            }
        }

        return null;
    }

    /// <summary>Returns whether a restore directive lists every moved code.</summary>
    /// <param name="restore">The restore directive.</param>
    /// <param name="moved">The codes being moved.</param>
    /// <returns><see langword="true"/> when every moved code is present.</returns>
    private static bool RestoreCoversAll(PragmaWarningDirectiveTriviaSyntax restore, List<string> moved)
    {
        var codes = restore.ErrorCodes;
        for (var i = 0; i < moved.Count; i++)
        {
            var found = false;
            for (var j = 0; j < codes.Count; j++)
            {
                if (!string.Equals(PragmaWarningHelper.CodeText(codes[j]), moved[i], StringComparison.Ordinal))
                {
                    continue;
                }

                found = true;
                break;
            }

            if (!found)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Collects a directive's trivia plus its line's leading indentation for removal.</summary>
    /// <param name="directiveTrivia">The directive's trivia (its text already includes the trailing newline).</param>
    /// <param name="removals">The distinct trivia to remove.</param>
    private static void CollectDirectiveLine(in SyntaxTrivia directiveTrivia, List<SyntaxTrivia> removals)
    {
        if (!removals.Contains(directiveTrivia))
        {
            removals.Add(directiveTrivia);
        }

        var leading = directiveTrivia.Token.LeadingTrivia;
        var index = leading.IndexOf(directiveTrivia);
        if (index <= 0 || !leading[index - 1].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            return;
        }

        var indentation = leading[index - 1];
        if (!removals.Contains(indentation))
        {
            removals.Add(indentation);
        }
    }

    /// <summary>Prepends a [SuppressMessage] attribute list for each moved code to the member.</summary>
    /// <param name="member">The member to annotate.</param>
    /// <param name="movedCodes">The codes to suppress.</param>
    /// <param name="newLine">The end-of-line trivia matching the document's existing line endings.</param>
    /// <returns>The member with the new attribute lists.</returns>
    private static MemberDeclarationSyntax AddSuppressions(MemberDeclarationSyntax member, List<string> movedCodes, in SyntaxTrivia newLine)
    {
        var leading = member.GetLeadingTrivia();
        var indent = CodeFixTriviaHelper.IndentTrivia(leading);
        var endOfLine = SyntaxFactory.TriviaList(newLine);

        var attributeLists = new AttributeListSyntax[movedCodes.Count];
        for (var i = 0; i < movedCodes.Count; i++)
        {
            var attribute = BuildAttribute(SuppressionCategoryResolver.Resolve(movedCodes[i]), movedCodes[i]);
            attributeLists[i] = SyntaxFactory.AttributeList(
                SyntaxFactory.Token(i == 0 ? leading : indent, SyntaxKind.OpenBracketToken, SyntaxFactory.TriviaList(SyntaxFactory.ElasticMarker)),
                target: null,
                SyntaxFactory.SingletonSeparatedList(attribute),
                SyntaxFactory.Token(SyntaxFactory.TriviaList(SyntaxFactory.ElasticMarker), SyntaxKind.CloseBracketToken, endOfLine));
        }

        var relocated = member.WithLeadingTrivia(indent);
        return relocated.WithAttributeLists(relocated.AttributeLists.InsertRange(0, attributeLists));
    }

    /// <summary>Builds a <c>[SuppressMessage(category, code, Justification = "&lt;Pending&gt;")]</c> attribute.</summary>
    /// <param name="category">The rule category.</param>
    /// <param name="code">The rule id to suppress.</param>
    /// <returns>The attribute syntax.</returns>
    private static AttributeSyntax BuildAttribute(string category, string code)
    {
        var arguments = new[]
        {
            SyntaxFactory.AttributeArgument(StringLiteral(category)),
            SyntaxFactory.AttributeArgument(
                nameEquals: null,
                nameColon: null,
                StringLiteral(code).WithLeadingTrivia(SyntaxFactory.Space)),
            SyntaxFactory.AttributeArgument(
                SyntaxFactory.NameEquals(SyntaxFactory.IdentifierName(SyntaxFactory.Identifier(
                    SyntaxFactory.TriviaList(SyntaxFactory.Space),
                    "Justification",
                    SyntaxFactory.TriviaList(SyntaxFactory.ElasticMarker)))),
                nameColon: null,
                StringLiteral(PendingJustification)),
        };

        var separators = new[]
        {
            SyntaxFactory.Token(SyntaxKind.CommaToken),
            SyntaxFactory.Token(SyntaxKind.CommaToken),
        };

        return SyntaxFactory.Attribute(
            SyntaxFactory.ParseName(SuppressMessageType),
            SyntaxFactory.AttributeArgumentList(SyntaxFactory.SeparatedList(arguments, separators)));
    }

    /// <summary>Creates a string literal expression.</summary>
    /// <param name="value">The literal value.</param>
    /// <returns>The literal expression.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static LiteralExpressionSyntax StringLiteral(string value) =>
        SyntaxFactory.LiteralExpression(SyntaxKind.StringLiteralExpression, SyntaxFactory.Literal(value));
}
