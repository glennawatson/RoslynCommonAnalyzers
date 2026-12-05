// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for SST2600 when the legacy tracing type is missing from the compilation.</summary>
public class Sst2600LegacyTracingAnalyzerCoverageTests
{
    /// <summary>Verifies the rule stays silent when structured logging exists but the tracing type does not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SilentWhenTraceTypeIsMissingAsync()
    {
        var source = LoggingTestSource.Wrap("public sealed class C { public void M() => System.Diagnostics.Trace.WriteLine(\"x\"); }");
        var tree = CSharpSyntaxTree.ParseText(source);
        var compilation = CSharpCompilation.Create("NoTrace", [tree], [RuntimeMetadataReferences.CoreLibrary]);
        var diagnostics = await compilation.WithAnalyzers([new Sst2600LegacyTracingAnalyzer()]).GetAnalyzerDiagnosticsAsync();

        await Assert.That(diagnostics).IsEmpty();
    }
}
