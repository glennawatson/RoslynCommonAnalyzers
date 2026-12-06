// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynCommon.Analyzers.Tests;

using VerifyObsolete = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2314ObsoleteWithoutDiagnosticIdAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2314 framework probe.</summary>
public class Sst2314ObsoleteWithoutDiagnosticIdAnalyzerCoverageTests
{
    /// <summary>Checks a framework whose obsolete attribute has no diagnostic id leaves the rule silent.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FrameworkWithoutDiagnosticIdIsCleanAsync() =>
        new VerifyObsolete.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net462,
            TestCode = """
                using System;

                public class C
                {
                    [Obsolete("Use something else.")]
                    public void Old()
                    {
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);

    /// <summary>Checks compilations without <c>ObsoleteAttribute</c> or with non-writable <c>DiagnosticId</c> members stay silent.</summary>
    /// <param name="source">The minimal compilation source.</param>
    /// <returns>The verification task.</returns>
    [Test]
    [Arguments("[Obsolete] class C { }")]
    [Arguments("namespace System { public class Attribute { } public sealed class ObsoleteAttribute : Attribute { public const int DiagnosticId = 0; } } [System.Obsolete] class C { }")]
    [Arguments("namespace System { public class Attribute { } public sealed class ObsoleteAttribute : Attribute { public string DiagnosticId { get; } } } [System.Obsolete] class C { }")]
    public async Task CustomOrMissingObsoleteAttributeShapesAreCleanAsync(string source)
    {
        var compilation = CSharpCompilation.Create(
            nameof(CustomOrMissingObsoleteAttributeShapesAreCleanAsync),
            [CSharpSyntaxTree.ParseText(source)],
            [RuntimeMetadataReferences.CoreLibrary]);
        var empty = source.StartsWith('[')
            ? CSharpCompilation.Create(nameof(CustomOrMissingObsoleteAttributeShapesAreCleanAsync), [CSharpSyntaxTree.ParseText(source)])
            : compilation;
        var diagnostics = await empty.WithAnalyzers([new Sst2314ObsoleteWithoutDiagnosticIdAnalyzer()]).GetAnalyzerDiagnosticsAsync(CancellationToken.None);
        await Assert.That(diagnostics).IsEmpty();
    }
}
