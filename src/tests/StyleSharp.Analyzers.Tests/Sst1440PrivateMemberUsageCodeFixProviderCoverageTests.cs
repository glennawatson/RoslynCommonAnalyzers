// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1440 code fix when the reported variable is not a field or event.</summary>
public class Sst1440PrivateMemberUsageCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic on a local variable.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOnLocalVariableIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1440PrivateMemberUsageCodeFixProvider>(
            "SST1440",
            "class C { void M() { int local = 1; } }",
            "local");
}
