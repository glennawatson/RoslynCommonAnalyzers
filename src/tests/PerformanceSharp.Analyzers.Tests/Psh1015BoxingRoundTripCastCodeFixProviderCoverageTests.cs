// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1015BoxingRoundTripCastCodeFixProvider"/> targets.</summary>
public class Psh1015BoxingRoundTripCastCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not a cast registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonCastTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1015BoxingRoundTripCastCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a cast that does not go through object registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CastWithoutObjectRoundTripIsIgnoredAsync()
    {
        const string Source = "class C { int M(long x) => (int)x; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1015BoxingRoundTripCastCodeFixProvider>(Source, "(int)x");
    }

    /// <summary>Verifies a round-trip cast through object is rewritten to a direct cast.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ObjectRoundTripCastIsRewrittenAsync()
    {
        const string Source = "class C { int M(long x) => (int)(object)x; }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1015BoxingRoundTripCastCodeFixProvider>(Source, "(int)(object)x");
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { int M(long x) => (int)x; }");
    }
}
