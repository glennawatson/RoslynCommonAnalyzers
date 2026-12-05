// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic path of the doubled-negation code fix.</summary>
public class DoubledNegationCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not on a prefix operator offers no fix.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOnAnotherNodeOffersNoFixAsync() =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<DoubledNegationCodeFixProvider>("class C { bool M(bool a) => a; }", "SST1190", "a;");
}
