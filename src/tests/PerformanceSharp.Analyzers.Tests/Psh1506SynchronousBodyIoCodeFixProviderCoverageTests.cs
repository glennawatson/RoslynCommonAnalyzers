// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1506SynchronousBodyIoCodeFixProvider"/> targets.</summary>
public class Psh1506SynchronousBodyIoCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1506SynchronousBodyIoCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a synchronous call outside an async function registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InvocationOutsideAsyncFunctionIsIgnoredAsync()
    {
        const string Source = "using System.IO; class C { int M(Stream s, byte[] b) => s.Read(b, 0, 1); }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1506SynchronousBodyIoCodeFixProvider>(Source, "s.Read(b, 0, 1)");
    }

    /// <summary>Verifies a call whose named argument does not exist on the async sibling registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SiblingThatDoesNotBindIsIgnoredAsync()
    {
        const string Call = "s.Read(a: 1)";
        const string Source =
            "using System.Threading.Tasks; class S { public int Read(int a) => a; public Task<int> ReadAsync(int x) => Task.FromResult(x); } "
            + $"class C {{ async Task M(S s) {{ {Call}; await Task.CompletedTask; }} }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1506SynchronousBodyIoCodeFixProvider>(Source, Call);
    }

    /// <summary>Verifies an unqualified call inside an async function registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnqualifiedInvocationInAsyncFunctionIsIgnoredAsync()
    {
        const string Source = "using System.Threading.Tasks; class C { int Read() => 1; async Task M() { Read(); await Task.CompletedTask; } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1506SynchronousBodyIoCodeFixProvider>(Source, "Read()", new StaleDiagnosticSetup { Occurrence = 1 });
    }
}
