// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1022PreferEventArgsEmptyCodeFixProvider"/> targets.</summary>
public class Psh1022PreferEventArgsEmptyCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an object creation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonCreationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1022PreferEventArgsEmptyCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a creation with arguments registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CreationWithArgumentsIsIgnoredAsync()
    {
        const string Source = "class C { object M() => new C(1); C(int x) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1022PreferEventArgsEmptyCodeFixProvider>(Source, "new C(1)");
    }

    /// <summary>Verifies a parameterless creation is replaced by EventArgs.Empty.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ParameterlessCreationBecomesEmptyFieldAsync()
    {
        const string Source = "class C { object M() => new System.EventArgs(); }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1022PreferEventArgsEmptyCodeFixProvider>(Source, "new System.EventArgs()");
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: whether StaticMemberAccessRewrite keeps the System. qualifier; the expected text assumes it does.
        await Assert.That(results[0]).IsEqualTo("class C { object M() => System.EventArgs.Empty; }");
    }
}
