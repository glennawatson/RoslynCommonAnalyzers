// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths of the redundant-initializer code fix.</summary>
public class MemberInitializedToDefaultCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not inside an initializer offers no fix.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOutsideInitializerOffersNoFixAsync() =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<MemberInitializedToDefaultCodeFixProvider>("class C { int x; }", "SST1198", "int x");

    /// <summary>Verifies an initializer that is not on a field or property is left alone.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task InitializerOnParameterIsLeftAloneAsync()
    {
        const string Source = "class C { void M(int a = 0) { } }";
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyAsync<MemberInitializedToDefaultCodeFixProvider>(Source, "SST1198", "= 0");
        await Assert.That(fixedText).IsEqualTo(Source);
    }
}
