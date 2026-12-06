// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2333 compilation that lacks the framework comparison contracts.</summary>
public class Sst2333NonGenericContractAnalyzerCoverageTests
{
    /// <summary>Checks look-alike generic contracts declared outside the framework are not reported.</summary>
    /// <param name="source">The minimal compilation source.</param>
    /// <returns>The verification task.</returns>
    [Test]
    [Arguments("namespace System { public class Object { } } public interface IComparable<T> { } public class C : IComparable<C> { }")]
    [Arguments("namespace System { public class Object { } public interface IComparable<T> { } } public class C : System.IComparable<C> { }")]
    public async Task CompilationWithoutFrameworkContractsIsCleanAsync(string source)
    {
        var options = new CSharpCompilationOptions(
            OutputKind.DynamicallyLinkedLibrary,
            specificDiagnosticOptions: [new KeyValuePair<string, ReportDiagnostic>("SST2333", ReportDiagnostic.Warn)]);
        var compilation = CSharpCompilation.Create(
            nameof(CompilationWithoutFrameworkContractsIsCleanAsync),
            [CSharpSyntaxTree.ParseText(source)],
            options: options);
        var diagnostics = await compilation.WithAnalyzers([new Sst2333NonGenericContractAnalyzer()]).GetAnalyzerDiagnosticsAsync();
        await Assert.That(diagnostics).IsEmpty();
    }
}
