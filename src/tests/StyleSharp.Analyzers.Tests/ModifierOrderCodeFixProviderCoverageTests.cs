// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the modifier-order code fix when fewer than two modifiers remain.</summary>
public class ModifierOrderCodeFixProviderCoverageTests
{
    /// <summary>Verifies a declaration with a single modifier offers no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("public class C { }", "class")]
    [Arguments("class C { }", "class")]
    public Task FewerThanTwoModifiersOffersNoFixAsync(string source, string target) =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<ModifierOrderCodeFixProvider>(source, "SST1206", target);
}
