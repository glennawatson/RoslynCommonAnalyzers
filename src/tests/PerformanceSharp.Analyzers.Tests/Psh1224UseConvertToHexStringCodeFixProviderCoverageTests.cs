// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1224UseConvertToHexStringCodeFixProvider"/> targets and Convert spelling.</summary>
public class Psh1224UseConvertToHexStringCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1224UseConvertToHexStringCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation that is not a separated hex call registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonHexInvocationIsIgnoredAsync()
    {
        const string Source = "class C { void M() { Foo(1); } void Foo(int x) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1224UseConvertToHexStringCodeFixProvider>(Source, "Foo(1)");
    }

    /// <summary>Verifies the fix falls back to the qualified Convert type when the simple name is not in scope.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task QualifiedConvertIsUsedWhenSimpleNameIsHiddenAsync()
    {
        const string Call = "System.BitConverter.ToString(b).Replace(\"-\", \"\")";
        const string Source = $"class Convert {{ }} class C {{ string M(byte[] b) => {Call}; }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1224UseConvertToHexStringCodeFixProvider>(Source, Call);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class Convert { } class C { string M(byte[] b) => global::System.Convert.ToHexString(b); }");
    }

    /// <summary>Verifies no fix is offered when neither spelling of <c>Convert.ToHexString</c> binds because the project has no references.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ProjectWithoutReferencesIsIgnoredAsync()
    {
        const string Call = "System.BitConverter.ToString(b).Replace(\"-\", \"\")";
        const string Source = $"class C {{ string M(byte[] b) => {Call}; }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1224UseConvertToHexStringCodeFixProvider>(Source, Call, new() { References = [] });
    }
}
