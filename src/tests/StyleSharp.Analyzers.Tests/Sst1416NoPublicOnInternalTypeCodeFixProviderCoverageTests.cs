// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1416 code fix when the diagnostic is not inside a member.</summary>
public class Sst1416NoPublicOnInternalTypeCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix-all edit does nothing when the diagnostic has no enclosing member.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOutsideAnyMemberIsDeclinedAsync() =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1416NoPublicOnInternalTypeCodeFixProvider>("SST1416", "using System;", "System");
}
