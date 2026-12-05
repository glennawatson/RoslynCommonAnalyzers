// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2300 code fix against stale diagnostics and unusual method shapes.</summary>
public class Sst2300DisposePatternCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2300";

    /// <summary>Checks the fix ignores diagnostics outside a method and methods whose diagnostic has no clause.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { void [|Dispose|]() { } }")]
    public Task DiagnosticWithoutMethodOrClauseIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2300DisposePatternCodeFixProvider>(markedSource, DiagnosticId);

    /// <summary>Checks that adding the suppress call leaves a method with no body unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SuppressFinalizeLeavesBodylessMethodUnchangedAsync()
    {
        const string Member = "public extern void Dispose();";
        var result = await ApplyAsync(Member, Sst2300DisposePatternAnalyzer.SuppressFinalizeClause, null);
        await Assert.That(result).IsEqualTo($"class C {{ {Member} }}");
    }

    /// <summary>Checks that modifiers other than public and virtual are kept when the signature is rewritten.</summary>
    /// <param name="replacement">The replacement modifiers.</param>
    /// <param name="expected">The text the rewritten method must contain.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("protected virtual", "protected virtual new void Dispose(bool disposing)")]
    [Arguments("private", "private new void Dispose(bool disposing)")]
    public async Task OtherModifiersAreKeptWhenRewritingAsync(string replacement, string expected)
    {
        var result = await ApplyAsync("public new void Dispose(bool disposing) { }", Sst2300DisposePatternAnalyzer.PublicDisposeBoolClause, replacement);
        await Assert.That(result).Contains(expected);
    }

    /// <summary>Applies the fix to the only member of a class and returns the changed source.</summary>
    /// <param name="member">The member declaration.</param>
    /// <param name="clause">The diagnostic clause.</param>
    /// <param name="replacement">The replacement modifiers, or <see langword="null"/>.</param>
    /// <returns>The changed source text.</returns>
    private static async Task<string> ApplyAsync(string member, string clause, string? replacement)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("DisposeApply", LanguageNames.CSharp).AddDocument("Test.cs", $"class C {{ {member} }}");
        var root = (await document.GetSyntaxRootAsync())!;
        var type = (ClassDeclarationSyntax)((CompilationUnitSyntax)root).Members[0];
        var method = (MethodDeclarationSyntax)type.Members[0];
        var changed = Sst2300DisposePatternCodeFixProvider.Apply(document, root, method, clause, replacement);
        return (await changed.GetSyntaxRootAsync())!.ToFullString();
    }
}
