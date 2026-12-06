// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the framework probe in <see cref="Psh1308CompletedTaskAnalyzer"/>.</summary>
public class Psh1308CompletedTaskAnalyzerCoverageTests
{
    /// <summary>Verifies a compilation without a task type that has <c>CompletedTask</c> is not told to use it.</summary>
    /// <param name="frameworkTypes">The framework stand-ins the compilation declares.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("")]
    [Arguments("namespace System.Threading.Tasks { public class Task { public static Task FromResult(object value) => null; } }")]
    public async Task CompilationWithoutCompletedTaskIsCleanAsync(string frameworkTypes)
    {
        var source = $"{frameworkTypes}\nclass C {{ object M() => System.Threading.Tasks.Task.FromResult(0); }}";
        var diagnostics = await ReferencelessCompilationAnalysis.GetAnalyzerDiagnosticsAsync(new Psh1308CompletedTaskAnalyzer(), source);
        await Assert.That(diagnostics).IsEmpty();
    }
}
