// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the preserve-stack-trace code fix.</summary>
public class PreserveStackTraceCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on a throw statement.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOffThrowStatementIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixAsync<PreserveStackTraceCodeFixProvider>("SST1470", "class C { }", "class C");
}
