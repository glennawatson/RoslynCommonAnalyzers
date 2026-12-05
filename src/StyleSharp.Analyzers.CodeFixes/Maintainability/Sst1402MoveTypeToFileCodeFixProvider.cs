// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Text;

namespace StyleSharp.Analyzers;

/// <summary>
/// Moves a second-or-later top-level type out to its own file so the file declares a single
/// type (SST1402). The new file keeps the original namespace, using directives and file header
/// (the syntax is copied and the sibling types removed, so formatting is preserved verbatim —
/// no semantic model, formatter or simplifier runs). The new file is created once and linked
/// into every target framework, and its name follows the configured generic convention
/// (<c>Widget{T}.cs</c> by default, <c>Widget`1.cs</c> under <c>metadata</c>).
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sst1402MoveTypeToFileCodeFixProvider))]
[Shared]
public sealed class Sst1402MoveTypeToFileCodeFixProvider : CodeFixProvider
{
    /// <summary>Extracts every flagged type in the Fix All scope into its own file.</summary>
    private static readonly DocumentDiagnosticFixAllProvider FixAll = new("Move types to their own files", FixDocumentAsync);

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArrays.Of(MaintainabilityRules.SingleType.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => FixAll;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        // MSBuildWorkspace unconditionally adds a Compile Include for a new document, duplicating
        // SDK globbed items. Its document-add operation cannot safely apply this fix.
        if (!TypeFileDestination.IsSupported(context.Document))
        {
            return;
        }

        var root = await context.Document.GetRequiredSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var tree = await context.Document.GetSyntaxTreeAsync(context.CancellationToken).ConfigureAwait(false);

        // A type inside a conditional region belongs to the configurations that region selects, and a file
        // of its own has no way to say so. Which configurations the new file is for is the author's call.
        if (root is not CompilationUnitSyntax || tree is null || DirectiveBoundaries.AnyConditional(root))
        {
            return;
        }

        var options = context.Document.Project.AnalyzerOptions.AnalyzerConfigOptionsProvider.GetOptions(tree);
        var useMetadata = TypeFileNaming.UseMetadataConvention(options, MaintainabilityRules.SingleType.Id);

        foreach (var diagnostic in context.Diagnostics)
        {
            if (root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true).FirstAncestorOrSelf<BaseTypeDeclarationSyntax>() is not { } type)
            {
                continue;
            }

            var fileName = $"{TypeFileNaming.Stem(type, useMetadata)}.cs";
            if (!TypeFileDestination.IsAvailable(context.Document, fileName))
            {
                continue;
            }

            context.RegisterCodeFix(
                CodeAction.Create(
                    $"Move type to '{fileName}'",
                    cancellationToken => MoveAsync(context.Document, type, fileName, cancellationToken),
                    equivalenceKey: nameof(Sst1402MoveTypeToFileCodeFixProvider)),
                diagnostic);
        }
    }

    /// <summary>Extracts a single type into its own document and removes it from the original (and every linked copy).</summary>
    /// <param name="document">The document containing the type.</param>
    /// <param name="type">The type declaration to move.</param>
    /// <param name="fileName">The new file's name.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The updated solution.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<Solution> MoveAsync(Document document, BaseTypeDeclarationSyntax type, string fileName, CancellationToken cancellationToken) =>
        MoveAllAsync(document, [new(type, fileName)], cancellationToken);

    /// <summary>Extracts every supplied type into its own document in one pass, removing them all from the original.</summary>
    /// <param name="document">The document containing the types.</param>
    /// <param name="moves">The types to extract paired with their target file names.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The updated solution.</returns>
    /// <remarks>
    /// Every type node is resolved from the one original compilation unit before anything is removed, so
    /// the moves never invalidate each other's spans — this is what lets a Fix All extract all flagged
    /// types from a file at once.
    /// </remarks>
    internal static async Task<Solution> MoveAllAsync(Document document, IReadOnlyList<TypeFileMove> moves, CancellationToken cancellationToken)
    {
        if (!DestinationsAvailable(document, moves))
        {
            return document.Project.Solution;
        }

        var root = await document.GetRequiredSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is not CompilationUnitSyntax compilationUnit || moves.Count == 0)
        {
            return document.Project.Solution;
        }

        // Removing nodes leaves stray leading/trailing blank lines; normalise each file's text so the
        // output is clean (no extra blank lines) while preserving the file's existing newline style
        // and whether it ended with a trailing newline. This keeps each moved type's namespace,
        // usings and header intact. Newline/trailing state is read from the already-materialised
        // SourceText rather than re-serialising the whole green tree a third time.
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var newLine = DetectNewLine(sourceText);
        var endsWithNewLine = sourceText.Length > 0 && sourceText[sourceText.Length - 1] == '\n';

        var extracts = new List<ExtractedFile>(moves.Count);
        var typesToRemove = new List<SyntaxNode>(moves.Count);
        for (var index = 0; index < moves.Count; index++)
        {
            var extractedRoot = BuildExtractedRoot(compilationUnit, moves[index].Type);
            if (extractedRoot is null)
            {
                continue;
            }

            extracts.Add(new(moves[index].FileName, SourceText.From(Normalize(extractedRoot.ToFullString(), newLine, endsWithNewLine))));
            typesToRemove.Add(moves[index].Type);
        }

        var originalRoot = compilationUnit.RemoveNodes(typesToRemove, SyntaxRemoveOptions.KeepUnbalancedDirectives);
        if (originalRoot is null || extracts.Count == 0)
        {
            return document.Project.Solution;
        }

        var originalText = SourceText.From(Normalize(originalRoot.ToFullString(), newLine, endsWithNewLine));

        // The same physical file is a linked document in every target-framework project. Add each new
        // file once per linked project (a fresh DocumentId each) so it becomes a single file linked
        // into all of them, and strip the moved types from every linked copy of the original — this is
        // what avoids the "one file per TFM" duplication seen with naive single-project fixes.
        var solution = ApplyToTarget(document.Project.Solution, document.Id, extracts, originalText, document.Folders);
        foreach (var linkedId in document.GetLinkedDocumentIds())
        {
            solution = ApplyToTarget(solution, linkedId, extracts, originalText, document.Folders);
        }

        return solution;
    }

    /// <summary>Adds every extracted file beside one linked copy of the original and replaces that copy's text.</summary>
    /// <param name="solution">The solution to update.</param>
    /// <param name="targetId">The id of the original document (or one of its linked copies).</param>
    /// <param name="extracts">The extracted files to add.</param>
    /// <param name="originalText">The original document's text with the moved types removed.</param>
    /// <param name="folders">The folders the documents live in.</param>
    /// <returns>The updated solution.</returns>
    private static Solution ApplyToTarget(Solution solution, DocumentId targetId, List<ExtractedFile> extracts, SourceText originalText, IReadOnlyList<string> folders)
    {
        for (var index = 0; index < extracts.Count; index++)
        {
            solution = AddLinkedDocument(solution, targetId, extracts[index].FileName, extracts[index].Text, folders);
        }

        return solution.WithDocumentText(targetId, originalText);
    }

    /// <summary>Adds a new document mirroring an existing document's project and folders.</summary>
    /// <param name="solution">The solution to update.</param>
    /// <param name="siblingId">The id of an existing document in the target project.</param>
    /// <param name="fileName">The new file's name.</param>
    /// <param name="text">The new document's text.</param>
    /// <param name="folders">The folders the document lives in.</param>
    /// <returns>The updated solution.</returns>
    private static Solution AddLinkedDocument(Solution solution, DocumentId siblingId, string fileName, SourceText text, IReadOnlyList<string> folders)
    {
        var newId = DocumentId.CreateNewId(siblingId.ProjectId);
        var sibling = solution.GetDocument(siblingId)!;
        return solution.AddDocument(newId, fileName, text, folders, TypeFileDestination.GetPath(sibling, fileName));
    }

    /// <summary>Validates the whole batch before removing any declaration, including duplicate destinations.</summary>
    /// <param name="document">The original document.</param>
    /// <param name="moves">The requested extractions.</param>
    /// <returns>Whether every destination is distinct and unoccupied.</returns>
    private static bool DestinationsAvailable(Document document, IReadOnlyList<TypeFileMove> moves)
    {
        if (!TypeFileDestination.IsSupported(document))
        {
            return false;
        }

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var index = 0; index < moves.Count; index++)
        {
            if (!names.Add(moves[index].FileName) || !TypeFileDestination.IsAvailable(document, moves[index].FileName))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Detects the dominant newline of a source document from its first line break.</summary>
    /// <param name="text">The source text.</param>
    /// <returns><c>\r\n</c> when the first line ends with a carriage return + line feed; otherwise <c>\n</c>.</returns>
    private static string DetectNewLine(SourceText text)
    {
        if (text.Lines.Count <= 1)
        {
            return "\n";
        }

        const int carriageReturnLineFeedLength = 2;
        var first = text.Lines[0];
        return first.EndIncludingLineBreak - first.End == carriageReturnLineFeedLength ? "\r\n" : "\n";
    }

    /// <summary>Cleans the blank lines left at the removal seams, restoring the original file's trailing-newline state.</summary>
    /// <param name="text">The file text to normalize.</param>
    /// <param name="newLine">The newline sequence to join and terminate the file with.</param>
    /// <param name="endsWithNewLine">Whether the original file ended with a trailing newline.</param>
    /// <returns>The normalized text.</returns>
    /// <remarks>
    /// Removing nodes can leave a blank line after an opening brace, before a closing brace, or runs of
    /// blank lines — each of which would itself violate a layout rule (SST1505/SST1508/SST1507). Dropping
    /// only those keeps the moved type's own formatting intact while producing diagnostic-clean output.
    /// </remarks>
    private static string Normalize(string text, string newLine, bool endsWithNewLine)
    {
        var kept = CollectKeptLines(text);
        while (kept.Count > 0 && kept[kept.Count - 1].Length == 0)
        {
            kept.RemoveAt(kept.Count - 1);
        }

        var builder = new StringBuilder(text.Length);
        for (var index = 0; index < kept.Count; index++)
        {
            if (index > 0)
            {
                _ = builder.Append(newLine);
            }

            _ = builder.Append(text, kept[index].Start, kept[index].Length);
        }

        if (endsWithNewLine)
        {
            _ = builder.Append(newLine);
        }

        return builder.ToString();
    }

    /// <summary>Walks the text a line at a time, keeping the lines that survive normalisation.</summary>
    /// <param name="text">The file text to walk.</param>
    /// <returns>The kept lines, as spans into <paramref name="text"/>.</returns>
    /// <remarks>
    /// Splitting would allocate the array and a string for every line in the file, which allocation
    /// traces showed dominates this fix. Only the lines that survive are ever written.
    /// </remarks>
    private static List<LineSpan> CollectKeptLines(string text)
    {
        // Counting the breaks first is one cheap scan and sizes the list exactly enough that it never
        // has to grow; the doubling copies were the largest remaining allocation once the split went.
        var lineCount = 1;
        for (var index = 0; index < text.Length; index++)
        {
            if (text[index] == '\n')
            {
                lineCount++;
            }
        }

        var kept = new List<LineSpan>(lineCount);
        var start = 0;
        while (true)
        {
            var newLineIndex = text.IndexOf('\n', start);
            var end = newLineIndex < 0 ? text.Length : newLineIndex;
            var lineEnd = end > start && text[end - 1] == '\r' ? end - 1 : end;
            AppendNormalized(text, kept, new(start, lineEnd - start));
            if (newLineIndex < 0)
            {
                return kept;
            }

            start = newLineIndex + 1;
        }
    }

    /// <summary>Appends a line to the accumulator, dropping the blank lines that removal leaves at the seams.</summary>
    /// <param name="text">The file text the spans index into.</param>
    /// <param name="result">The accumulated output lines.</param>
    /// <param name="line">The candidate line.</param>
    private static void AppendNormalized(string text, List<LineSpan> result, LineSpan line)
    {
        if (IsBlank(text, line))
        {
            // Keep a blank only as a single separator between content lines (not leading, repeated, or after '{').
            if (ShouldKeepBlankSeparator(text, result))
            {
                result.Add(new(line.Start, 0));
            }

            return;
        }

        // Drop a blank line sitting immediately before a closing brace.
        if (result.Count > 0 && result[result.Count - 1].Length == 0 && FirstNonWhitespaceIs(text, line, '}'))
        {
            result.RemoveAt(result.Count - 1);
        }

        result.Add(line);
    }

    /// <summary>Returns whether a line holds nothing but whitespace.</summary>
    /// <param name="text">The file text the span indexes into.</param>
    /// <param name="line">The line to inspect.</param>
    /// <returns><see langword="true"/> when the line has no non-whitespace character.</returns>
    /// <remarks>Trimming to measure the result allocates a string per line for a question about one bit.</remarks>
    private static bool IsBlank(string text, LineSpan line)
    {
        for (var index = line.Start; index < line.Start + line.Length; index++)
        {
            if (!char.IsWhiteSpace(text[index]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Returns whether a line's first non-whitespace character is the one supplied.</summary>
    /// <param name="text">The file text the span indexes into.</param>
    /// <param name="line">The line to inspect.</param>
    /// <param name="value">The character to match.</param>
    /// <returns><see langword="true"/> when the line starts, after any indent, with that character.</returns>
    private static bool FirstNonWhitespaceIs(string text, LineSpan line, char value)
    {
        for (var index = line.Start; index < line.Start + line.Length; index++)
        {
            if (!char.IsWhiteSpace(text[index]))
            {
                return text[index] == value;
            }
        }

        return false;
    }

    /// <summary>Returns whether a line's last non-whitespace character is the one supplied.</summary>
    /// <param name="text">The file text the span indexes into.</param>
    /// <param name="line">The line to inspect.</param>
    /// <param name="value">The character to match.</param>
    /// <returns><see langword="true"/> when the line ends, before any trailing space, with that character.</returns>
    private static bool LastNonWhitespaceIs(string text, LineSpan line, char value)
    {
        for (var index = line.Start + line.Length - 1; index >= line.Start; index--)
        {
            if (!char.IsWhiteSpace(text[index]))
            {
                return text[index] == value;
            }
        }

        return false;
    }

    /// <summary>Returns whether a blank line should be kept as a separator after the lines emitted so far.</summary>
    /// <param name="text">The file text the spans index into.</param>
    /// <param name="result">The accumulated output lines.</param>
    /// <returns><see langword="true"/> when the preceding line is content not ending in an opening brace.</returns>
    private static bool ShouldKeepBlankSeparator(string text, List<LineSpan> result)
    {
        if (result.Count == 0)
        {
            return false;
        }

        var last = result[result.Count - 1];
        return last.Length != 0 && !LastNonWhitespaceIs(text, last, '{');
    }

    /// <summary>Clones the compilation unit, keeping only the moved type (and its enclosing namespaces, usings and header).</summary>
    /// <param name="compilationUnit">The original compilation unit.</param>
    /// <param name="type">The type declaration to keep.</param>
    /// <returns>The extracted root, or <see langword="null"/> when removal fails.</returns>
    private static CompilationUnitSyntax? BuildExtractedRoot(CompilationUnitSyntax compilationUnit, BaseTypeDeclarationSyntax type)
    {
        var topLevel = TypeFileNaming.TopLevelTypes(compilationUnit);
        var toRemove = new List<SyntaxNode>(topLevel.Count);
        for (var index = 0; index < topLevel.Count; index++)
        {
            if (!ReferenceEquals(topLevel[index], type))
            {
                toRemove.Add(topLevel[index]);
            }
        }

        return toRemove.Count == 0
            ? compilationUnit
            : compilationUnit.RemoveNodes(toRemove, SyntaxRemoveOptions.KeepUnbalancedDirectives);
    }

    /// <summary>Extracts every flagged type in one document into its own file.</summary>
    /// <param name="solution">The evolving solution.</param>
    /// <param name="document">The flagged document.</param>
    /// <param name="diagnostics">The diagnostics reported in the document.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The updated solution.</returns>
    private static async Task<Solution> FixDocumentAsync(Solution solution, Document document, ImmutableArray<Diagnostic> diagnostics, CancellationToken cancellationToken)
    {
        var root = await document.GetRequiredSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var tree = await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);
        if (root is not CompilationUnitSyntax || tree is null)
        {
            return solution;
        }

        var options = document.Project.AnalyzerOptions.AnalyzerConfigOptionsProvider.GetOptions(tree);
        var useMetadata = TypeFileNaming.UseMetadataConvention(options, MaintainabilityRules.SingleType.Id);

        // Resolve every flagged type against the one original root before any are removed.
        var moves = new List<TypeFileMove>(diagnostics.Length);
        foreach (var diagnostic in diagnostics)
        {
            if (root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true).FirstAncestorOrSelf<BaseTypeDeclarationSyntax>() is { } type)
            {
                moves.Add(new(type, $"{TypeFileNaming.Stem(type, useMetadata)}.cs"));
            }
        }

        return moves.Count == 0 ? solution : await MoveAllAsync(document, moves, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>A line of the file, as a position and length into the original text.</summary>
    /// <param name="Start">The line's start offset.</param>
    /// <param name="Length">The line's length, excluding its line break.</param>
    private readonly record struct LineSpan(int Start, int Length);
}
