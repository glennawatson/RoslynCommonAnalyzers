// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the disposal types helper when optional framework types are absent.</summary>
public class DisposableTypesCoverageTests
{
    /// <summary>The source declaring a disposable class.</summary>
    private const string Source = "class Owned : System.IDisposable { public void Dispose() { } }";

    /// <summary>Verifies the asynchronous interface check is false when the framework has no such interface.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AsyncDisposableAbsentIsNeverAsyncDisposableAsync()
    {
        var (types, owned) = Resolve();

        await Assert.That(types.ImplementsAsyncDisposable(owned)).IsFalse();
        await Assert.That(types.ImplementsDisposable(owned)).IsTrue();
    }

    /// <summary>Verifies a type is not a task when the task type is absent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TaskAbsentIsNeverATaskAsync()
    {
        var (types, owned) = Resolve();

        await Assert.That(types.IsTask(owned)).IsFalse();
        await Assert.That(types.IsOwnedDisposable(owned)).IsTrue();
    }

    /// <summary>Verifies a type that implements nothing disposable is not disposable even when the async interface is absent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlainTypeIsNotDisposableWithoutAsyncInterfaceAsync()
    {
        var (_, model) = SemanticModelFactory.Create("class Plain { }");
        var disposable = model.Compilation.GetTypeByMetadataName("System.IDisposable")!;
        var plain = model.Compilation.GetTypeByMetadataName("Plain")!;
        var types = new DisposableTypes(disposable, null, null);

        await Assert.That(types.ImplementsDisposable(plain)).IsFalse();
    }

    /// <summary>Resolves the disposable types without the async interface or the task type, plus a disposable class.</summary>
    /// <returns>The reduced types and the disposable class symbol.</returns>
    private static (DisposableTypes Types, INamedTypeSymbol Owned) Resolve()
    {
        var (_, model) = SemanticModelFactory.Create(Source);
        var disposable = model.Compilation.GetTypeByMetadataName("System.IDisposable")!;
        var owned = model.Compilation.GetTypeByMetadataName("Owned")!;
        return (new DisposableTypes(disposable, null, null), owned);
    }
}
