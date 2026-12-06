// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;
using VerifyPlacement = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1145ConditionalOperatorPlacementAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for both placement polarities of <see cref="Sst1145ConditionalOperatorPlacementAnalyzer"/>.</summary>
public class Sst1145ConditionalOperatorPlacementAnalyzerCoverageTests
{
    /// <summary>The configuration path read by the analyzer test harness.</summary>
    private const string EditorConfigPath = "/.editorconfig";

    /// <summary>Verifies an operator that leads its line but also breaks after itself is reported under the default leading placement.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LeadingOperatorWithBreakAfterIsReportedAsync()
    {
        var test = new VerifyPlacement.Test
        {
            TestCode = """
                       public class C
                       {
                           public int M(bool flag) =>
                               flag
                                   {|SST1145:?|}
                                   1
                                   : 2;
                       }
                       """,
        };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies operators that lead their line are reported when trailing placement is configured.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LeadingOperatorsAreReportedUnderTrailingPlacementAsync()
    {
        var test = new VerifyPlacement.Test
        {
            TestCode = """
                       public class C
                       {
                           public int M(bool flag) =>
                               flag
                                   {|SST1145:?|} 1
                                   {|SST1145::|} 2;
                       }
                       """,
        };
        test.TestState.AnalyzerConfigFiles.Add(
            (EditorConfigPath, "root = true\n\n[*.cs]\nstylesharp.conditional_operator_placement = trailing\n"));
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies incomplete conditionals and rule-specific or empty placement options are handled.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task IncompleteConditionalsAndSpecificOptionShapesAreHandledAsync()
    {
        await new VerifyPlacement.Test { CompilerDiagnostics = CompilerDiagnostics.None, TestCode = "public class C { public int M(bool flag) => flag ? 1; }" }
            .RunAsync(CancellationToken.None);

        var specificTrailing = new VerifyPlacement.Test
        {
            TestCode = """
                       public class C
                       {
                           public int M(bool flag) =>
                               flag
                                   {|SST1145:?|} 1
                                   {|SST1145::|} 2;
                       }
                       """,
        };
        specificTrailing.TestState.AnalyzerConfigFiles.Add(
            (EditorConfigPath, "root = true\n\n[*.cs]\nstylesharp.SST1145.conditional_operator_placement = trailing\n"));
        await specificTrailing.RunAsync(CancellationToken.None);

        var emptyKeys = new VerifyPlacement.Test
        {
            TestCode = """
                       public class C
                       {
                           public int M(bool flag) =>
                               flag
                                   ? 1
                                   : 2;
                       }
                       """,
        };
        emptyKeys.TestState.AnalyzerConfigFiles.Add(
            (EditorConfigPath, "root = true\n\n[*.cs]\nstylesharp.SST1145.conditional_operator_placement =\nstylesharp.conditional_operator_placement =\n"));
        await emptyKeys.RunAsync(CancellationToken.None);
    }
}
