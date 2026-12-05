// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic path of the empty-else code fix.</summary>
public class EmptyElseClauseCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not inside an else clause offers no fix.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOutsideElseOffersNoFixAsync() =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<EmptyElseClauseCodeFixProvider>("class C { void M(bool a) { if (a) { } } }", "SST1191", "if (a)");
}
