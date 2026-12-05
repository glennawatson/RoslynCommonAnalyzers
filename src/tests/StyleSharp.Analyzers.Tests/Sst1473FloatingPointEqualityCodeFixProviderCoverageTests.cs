// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1473 code fix when the diagnostic carries no usable rewrite.</summary>
public class Sst1473FloatingPointEqualityCodeFixProviderCoverageTests
{
    /// <summary>The identifier of the rule the code fix handles.</summary>
    private const string RuleId = "SST1473";

    /// <summary>The comparison text the diagnostic covers.</summary>
    private const string ComparisonText = "x == x";

    /// <summary>The comparison the diagnostic is placed on.</summary>
    private const string Source = "class C { bool M(double x) => x == x; }";

    /// <summary>Verifies a diagnostic with no rewrite properties, the general tolerance case, gets no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticWithoutRewritePropertiesIsDeclinedAsync() =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1473FloatingPointEqualityCodeFixProvider>(RuleId, Source, ComparisonText);

    /// <summary>Verifies a diagnostic with only one of the two properties gets no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticWithOnlyTheKeywordPropertyIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixWithPropertiesAsync<Sst1473FloatingPointEqualityCodeFixProvider>(
            RuleId,
            Source,
            ComparisonText,
            Sst1473FloatingPointEqualityAnalyzer.TypeKeywordKey,
            "double");

    /// <summary>Verifies a keyword the fix does not write gets no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnknownTypeKeywordIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixWithPropertiesAsync<Sst1473FloatingPointEqualityCodeFixProvider>(
            RuleId,
            Source,
            ComparisonText,
            Sst1473FloatingPointEqualityAnalyzer.TypeKeywordKey,
            "decimal",
            Sst1473FloatingPointEqualityAnalyzer.FixKindKey,
            Sst1473FloatingPointEqualityAnalyzer.IsNaNFixKind);

    /// <summary>Verifies a well-formed diagnostic that no longer sits on a comparison gets no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOffComparisonIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixWithPropertiesAsync<Sst1473FloatingPointEqualityCodeFixProvider>(
            RuleId,
            Source,
            "class C",
            Sst1473FloatingPointEqualityAnalyzer.TypeKeywordKey,
            "double",
            Sst1473FloatingPointEqualityAnalyzer.FixKindKey,
            Sst1473FloatingPointEqualityAnalyzer.IsNaNFixKind);
}
