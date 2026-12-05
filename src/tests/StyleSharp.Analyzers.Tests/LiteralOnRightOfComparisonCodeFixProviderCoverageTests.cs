// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic path of the literal-on-right code fix.</summary>
public class LiteralOnRightOfComparisonCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not on a comparison offers no fix.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOnAnotherNodeOffersNoFixAsync() =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<LiteralOnRightOfComparisonCodeFixProvider>("class C { int x; }", "SST1195", "int x");
}
