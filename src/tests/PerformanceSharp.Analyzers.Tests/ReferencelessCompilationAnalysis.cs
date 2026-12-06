// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Runs an analyzer over source compiled with no references, so no framework type resolves unless the source declares it.</summary>
internal static class ReferencelessCompilationAnalysis
{
    /// <summary>Compiles the source with no references and returns what the analyzer reports.</summary>
    /// <param name="analyzer">The analyzer to run.</param>
    /// <param name="source">The source, which may declare stand-ins for framework types.</param>
    /// <returns>The analyzer's diagnostics.</returns>
    /// <exception cref="AggregateException">The analyzer threw while analyzing the source.</exception>
    internal static async Task<ImmutableArray<Diagnostic>> GetAnalyzerDiagnosticsAsync(DiagnosticAnalyzer analyzer, string source)
    {
        // A crash would otherwise surface as an empty result, which every caller reads as a clean pass.
        var exceptions = new ConcurrentQueue<Exception>();
        var options = new CompilationWithAnalyzersOptions(
            new AnalyzerOptions([]),
            (exception, _, _) => exceptions.Enqueue(exception),
            concurrentAnalysis: false,
            logAnalyzerExecutionTime: false);
        var compilation = CSharpCompilation.Create("Referenceless", [CSharpSyntaxTree.ParseText(source)]);
        var diagnostics = await compilation.WithAnalyzers([analyzer], options).GetAnalyzerDiagnosticsAsync(CancellationToken.None);
        return exceptions.IsEmpty ? diagnostics : throw new AggregateException(exceptions);
    }
}
