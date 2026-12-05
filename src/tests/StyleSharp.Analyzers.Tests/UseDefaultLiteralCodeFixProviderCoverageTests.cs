// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic path of the default-literal code fix.</summary>
public class UseDefaultLiteralCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not on a default expression offers no fix.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOnAnotherNodeOffersNoFixAsync() => StaleDiagnosticCodeFixHarness.AssertNoFixAsync<UseDefaultLiteralCodeFixProvider>("class C { int x; }", "SST1183", "int x");
}
