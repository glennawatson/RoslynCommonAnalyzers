// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1413UseUnixEpochFieldCodeFixProvider"/> targets.</summary>
public class Psh1413UseUnixEpochFieldCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an object creation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonCreationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1413UseUnixEpochFieldCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a creation too short to be an epoch registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ShortCreationIsIgnoredAsync()
    {
        const string Source = "class C { object M() => new System.DateTime(2000); }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1413UseUnixEpochFieldCodeFixProvider>(Source, "new System.DateTime(2000)");
    }

    /// <summary>Verifies an implicit object creation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ImplicitCreationIsIgnoredAsync()
    {
        const string Source = "class C { System.DateTime M() => new(1970, 1, 1); }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1413UseUnixEpochFieldCodeFixProvider>(Source, "new(1970, 1, 1)");
    }
}
