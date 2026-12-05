// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the unused extension-block receiver rule (SST1711).</summary>
public class Sst1711UnusedBlockReceiverAnalyzerCoverageTests
{
    /// <summary>Verifies a block with no parameter list at all is safely ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BlockWithoutParameterListIsIgnoredAsync()
    {
        var root = SyntaxFactory.ParseCompilationUnit("static class E { extension(string text) { public int M() => 1; } }");
        TypeDeclarationSyntax? block = null;
        foreach (var node in root.DescendantNodes())
        {
            if (node is not TypeDeclarationSyntax type || !ExtensionBlockHelper.IsExtensionBlock(type))
            {
                continue;
            }

            block = type;
            break;
        }

        var changed = root.ReplaceNode(block!, block!.WithParameterList(null));
        var tree = CSharpSyntaxTree.Create(changed, CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Preview));
        var compilation = CSharpCompilation.Create("NoParameterList", [tree], RuntimeMetadataReferences.Platform, new(OutputKind.DynamicallyLinkedLibrary));
        var diagnostics = await compilation.WithAnalyzers([new Sst1711UnusedBlockReceiverAnalyzer()]).GetAnalyzerDiagnosticsAsync();

        await Assert.That(diagnostics).IsEmpty();
    }
}
