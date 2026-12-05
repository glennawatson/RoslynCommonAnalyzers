// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1303NoThreadSleepInAsyncCodeFixProvider"/> targets and Task spelling.</summary>
public class Psh1303NoThreadSleepInAsyncCodeFixProviderCoverageTests
{
    /// <summary>The Sleep call text the diagnostic span covers.</summary>
    private const string SleepTarget = "Thread.Sleep(1)";

    /// <summary>Verifies a target that is not an invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1303NoThreadSleepInAsyncCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation that is not Thread.Sleep registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonSleepInvocationIsIgnoredAsync()
    {
        const string Source = "class C { void M() { Foo(1); } void Foo(int x) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1303NoThreadSleepInAsyncCodeFixProvider>(Source, "Foo(1)");
    }

    /// <summary>Verifies a Sleep call whose value is used registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SleepWithUsedValueIsIgnoredAsync()
    {
        const string Source = "using System.Threading; class C { void M() { var x = Thread.Sleep(1); } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1303NoThreadSleepInAsyncCodeFixProvider>(Source, SleepTarget);
    }

    /// <summary>Verifies the Task type is fully qualified when the tasks namespace is not imported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnimportedTasksNamespaceUsesQualifiedTaskAsync()
    {
        const string Source = "using System.Threading; class C { async System.Threading.Tasks.Task M() { Thread.Sleep(1); } }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1303NoThreadSleepInAsyncCodeFixProvider>(Source, SleepTarget);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).Contains("await global::System.Threading.Tasks.Task.Delay(1)");
    }

    /// <summary>Verifies an expression-bodied lambda that sleeps is rewritten with the imported Task name.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LambdaBodySleepUsesImportedTaskAsync()
    {
        const string Source = "using System; using System.Threading; using System.Threading.Tasks; class C { Action A = () => Thread.Sleep(1); }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1303NoThreadSleepInAsyncCodeFixProvider>(Source, SleepTarget);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).Contains("await Task.Delay(1)");
    }
}
