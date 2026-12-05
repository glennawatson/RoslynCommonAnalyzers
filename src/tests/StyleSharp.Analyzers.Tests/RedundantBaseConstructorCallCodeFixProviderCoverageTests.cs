// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic path of the redundant-base-call code fix.</summary>
public class RedundantBaseConstructorCallCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not on a constructor initializer offers no fix.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOnAnotherNodeOffersNoFixAsync() =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<RedundantBaseConstructorCallCodeFixProvider>("class C { C() { } }", "SST1199", "C()");
}
