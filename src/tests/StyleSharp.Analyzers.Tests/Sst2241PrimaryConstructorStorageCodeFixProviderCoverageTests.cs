// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2241 code fix when the diagnostic is not on a constructor.</summary>
public class Sst2241PrimaryConstructorStorageCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not inside a constructor.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOutsideConstructorIsDeclinedAsync() =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2241PrimaryConstructorStorageCodeFixProvider>("SST2241", "class C { }", "class C");
}
