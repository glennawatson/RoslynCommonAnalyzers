// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1481 code fix when the diagnostic carries no rewrite or the shape changed.</summary>
public class Sst1481RedundantBitwiseOperationCodeFixProviderCoverageTests
{
    /// <summary>The identifier of the rule the code fix handles.</summary>
    private const string RuleId = "SST1481";

    /// <summary>The addition text the diagnostic covers.</summary>
    private const string SumText = "a + 0";

    /// <summary>The document the stale diagnostics point into.</summary>
    private const string Source = "class C { int M(int a) => a + 0; }";

    /// <summary>Verifies a diagnostic with no surviving-operand property gets no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticWithoutSurvivingOperandIsDeclinedAsync() =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1481RedundantBitwiseOperationCodeFixProvider>(RuleId, Source, SumText);

    /// <summary>Verifies a diagnostic naming an unknown surviving side gets no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnknownSurvivingSideIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixWithPropertiesAsync<Sst1481RedundantBitwiseOperationCodeFixProvider>(
            RuleId,
            Source,
            SumText,
            Sst1481RedundantBitwiseOperationAnalyzer.SurvivingOperandKey,
            "middle");

    /// <summary>Verifies a diagnostic that is not on a binary expression gets no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOffBinaryExpressionIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixWithPropertiesAsync<Sst1481RedundantBitwiseOperationCodeFixProvider>(
            RuleId,
            Source,
            "class C",
            Sst1481RedundantBitwiseOperationAnalyzer.SurvivingOperandKey,
            Sst1481RedundantBitwiseOperationAnalyzer.LeftOperandSurvives);

    /// <summary>Verifies a diagnostic on a binary expression that is not a bitwise operation gets no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonBitwiseOperatorIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixWithPropertiesAsync<Sst1481RedundantBitwiseOperationCodeFixProvider>(
            RuleId,
            Source,
            SumText,
            Sst1481RedundantBitwiseOperationAnalyzer.SurvivingOperandKey,
            Sst1481RedundantBitwiseOperationAnalyzer.LeftOperandSurvives);
}
