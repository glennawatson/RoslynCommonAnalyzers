// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the line-break mover when a diagnostic no longer describes a movable break.</summary>
public class TokenLineBreakCodeFixProviderCoverageTests
{
    /// <summary>The binary-operator break rule identifier.</summary>
    private const string BinaryOperatorId = "SST1526";

    /// <summary>The diagnostic property that names the wanted side.</summary>
    private const string BreakBeforeKey = "break_before";

    /// <summary>Verifies the fix declines an operator with no break on either side.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OperatorWithoutBreakIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoRegistrationAsync<TokenLineBreakCodeFixProvider>(
            BinaryOperatorId,
            "class C { int M(int a, int b) => a + b; }",
            "+");

    /// <summary>Verifies the fix declines an operator with a break on both sides.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OperatorWithBreaksOnBothSidesIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoRegistrationAsync<TokenLineBreakCodeFixProvider>(
            BinaryOperatorId,
            "class C { int M(int a, int b) => a\n+\nb; }",
            "+");

    /// <summary>Verifies the fix declines a break that already sits on the side the diagnostic does not want it moved from.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BreakAlreadyAfterTokenIsDeclinedWhenBreakAfterIsWantedAsync() => Batch05StaleDiagnosticHarness.VerifyNoRegistrationAsync<TokenLineBreakCodeFixProvider>(
            BinaryOperatorId,
            "class C { int M(int a, int b) => a +\nb; }",
            "+");

    /// <summary>Verifies the fix declines a break after the token when the diagnostic asks for it before the token and the break is before.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BreakBeforeTokenIsDeclinedWhenBreakBeforeIsWantedAsync() => Batch05StaleDiagnosticHarness.VerifyNoRegistrationAsync<TokenLineBreakCodeFixProvider>(
            BinaryOperatorId,
            "class C { int M(int a, int b) => a\n+ b; }",
            "+",
            BreakBeforeKey,
            "true");

    /// <summary>Verifies a property value other than true is read as wanting the break after the token.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BreakBeforeFalsePropertyIsDeclinedWhenBreakIsAfterAsync() => Batch05StaleDiagnosticHarness.VerifyNoRegistrationAsync<TokenLineBreakCodeFixProvider>(
            BinaryOperatorId,
            "class C { int M(int a, int b) => a +\nb; }",
            "+",
            BreakBeforeKey,
            "false");
}
