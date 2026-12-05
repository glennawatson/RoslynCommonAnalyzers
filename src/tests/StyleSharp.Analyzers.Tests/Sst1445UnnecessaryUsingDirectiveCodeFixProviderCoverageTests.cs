// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1445 code fix when the diagnostic is not on a using directive.</summary>
public class Sst1445UnnecessaryUsingDirectiveCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not inside a using directive.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOutsideUsingDirectiveIsDeclinedAsync() =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1445UnnecessaryUsingDirectiveCodeFixProvider>("SST1445", "class C { }", "class C");
}
