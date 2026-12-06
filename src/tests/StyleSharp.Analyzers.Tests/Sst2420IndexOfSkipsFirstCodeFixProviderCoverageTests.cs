// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.Editing;
using RoslynCommon.Analyzers.Tests;
using VerifyIndexOfFix = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.Sst2420IndexOfSkipsFirstAnalyzer,
    StyleSharp.Analyzers.Sst2420IndexOfSkipsFirstCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for stale diagnostics in <see cref="Sst2420IndexOfSkipsFirstCodeFixProvider"/>.</summary>
public class Sst2420IndexOfSkipsFirstCodeFixProviderCoverageTests
{
    /// <summary>The synthetic diagnostic id used to exercise the provider.</summary>
    private const string DiagnosticId = "SST2420";

    /// <summary>Verifies diagnostics that no longer point at an index-of comparison register no fix and change nothing in a batch.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic points at.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class")]
    [Arguments("class C { bool M(int x) => x > 0; }", "x > 0")]
    [Arguments("class C { bool M(string s) => s.Length > 0; }", "s.Length > 0")]
    [Arguments("class C { bool M(string s) => s.IndexOf('a') > 1; }", "s.IndexOf('a') > 1")]
    [Arguments("class C { bool M(string s) => 0 < s.Length; }", "0 < s.Length")]
    [Arguments("class C { bool M(string s) => 0 < s.Trim(); }", "0 < s.Trim()")]
    public async Task StaleDiagnosticIsNotFixedAsync(string source, string target)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("IndexOf", LanguageNames.CSharp)
            .WithMetadataReferences(RuntimeMetadataReferences.Platform)
            .AddDocument("Test.cs", source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, DiagnosticId, target);
        var actions = new List<CodeAction>();
        var provider = Activator.CreateInstance<Sst2420IndexOfSkipsFirstCodeFixProvider>()!;

        await provider.RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<Sst2420IndexOfSkipsFirstCodeFixProvider>(editor, diagnostic, CancellationToken.None);

        await Assert.That(actions.Count).IsEqualTo(0);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(root.ToFullString());
    }

    /// <summary>Verifies the reversed <c>0 &lt;</c> form becomes <c>Contains</c> for <c>IndexOf</c> and <c>0 &lt;=</c> for <c>LastIndexOf</c>.</summary>
    /// <param name="comparison">The reported comparison.</param>
    /// <param name="expected">The fixed expression.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("0 < s.IndexOf('a')", "s.Contains('a')")]
    [Arguments("0 < s.LastIndexOf('a')", "0 <= s.LastIndexOf('a')")]
    public Task ReversedComparisonIsFixedAsync(string comparison, string expected) =>
        VerifyIndexOfFix.VerifyCodeFixAsync(
            $$"""
            public class C
            {
                public bool M(string s) => {|SST2420:{{comparison}}|};
            }
            """,
            $$"""
            public class C
            {
                public bool M(string s) => {{expected}};
            }
            """);
}
