// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths of the throw-helper code fix.</summary>
public class ArgumentGuardCodeFixProviderCoverageTests
{
    /// <summary>Source holding an if statement that is not a guard.</summary>
    private const string PlainIf = "class C { void M(int x) { if (x > 0) { x++; } } }";

    /// <summary>Verifies a diagnostic on an if statement that is no longer a guard offers no fix for any helper.</summary>
    /// <param name="id">The diagnostic id that selects the helper.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("SST2000")]
    [Arguments("SST2001")]
    [Arguments("SST2002")]
    [Arguments("SST2003")]
    [Arguments("SST2004")]
    public Task NonGuardIfOffersNoFixAsync(string id) => StaleDiagnosticCodeFixHarness.AssertNoFixAsync<ArgumentGuardCodeFixProvider>(PlainIf, id, "x > 0");

    /// <summary>Verifies a diagnostic that is not inside any if statement offers no fix.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOutsideIfOffersNoFixAsync() => StaleDiagnosticCodeFixHarness.AssertNoFixAsync<ArgumentGuardCodeFixProvider>("class C { int x; }", "SST2000", "int x");
}
