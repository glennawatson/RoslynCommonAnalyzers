// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynCommon.Analyzers.Tests;
using VerifyRedundantGetType = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2432RedundantGetTypeAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers an unresolved call in <see cref="Sst2432RedundantGetTypeAnalyzer"/>.</summary>
public class Sst2432RedundantGetTypeAnalyzerCoverageTests
{
    /// <summary>Verifies a GetType call that does not bind is left to the compiler.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task UnresolvedGetTypeIsCleanAsync()
    {
        const string Source = """
            public class C
            {
                public object M()
                {
                    return {|CS0103:missing|}.GetType();
                }
            }
            """;
        var test = new VerifyRedundantGetType.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a compilation without <c>System.Type</c> exits cleanly.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task MissingSystemTypeIsCleanAsync()
    {
        var tree = CSharpSyntaxTree.ParseText("class C { void M(C c) => c.GetType(); }");
        var compilation = CSharpCompilation.Create(nameof(MissingSystemTypeIsCleanAsync), [tree]);
        var diagnostics = await compilation.WithAnalyzers([new Sst2432RedundantGetTypeAnalyzer()]).GetAnalyzerDiagnosticsAsync(CancellationToken.None);
        await Assert.That(diagnostics).IsEmpty();
    }
}
