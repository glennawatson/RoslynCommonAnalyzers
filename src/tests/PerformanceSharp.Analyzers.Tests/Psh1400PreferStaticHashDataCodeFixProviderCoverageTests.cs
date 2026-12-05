// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1400PreferStaticHashDataCodeFixProvider"/> targets.</summary>
public class Psh1400PreferStaticHashDataCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1400PreferStaticHashDataCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation that is not a chained hash computation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnchainedInvocationIsIgnoredAsync()
    {
        const string Source = "class C { void M() { Foo(); } void Foo() { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1400PreferStaticHashDataCodeFixProvider>(Source, "Foo()");
    }

    /// <summary>Verifies a chained Create and ComputeHash call becomes the static HashData call.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ChainedComputeHashBecomesHashDataAsync()
    {
        const string Call = "System.Security.Cryptography.SHA256.Create().ComputeHash(data)";
        const string Source = $"class C {{ byte[] M(byte[] data) => {Call}; }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1400PreferStaticHashDataCodeFixProvider>(Source, Call);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { byte[] M(byte[] data) => System.Security.Cryptography.SHA256.HashData(data); }");
    }
}
