// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the sibling matching in <see cref="AsyncSiblingResolver"/>.</summary>
public class AsyncSiblingResolverCoverageTests
{
    /// <summary>The type declaring each synchronous method beside the asynchronous candidate it is matched against.</summary>
    private const string Source = """
        using System.Threading.Tasks;

        public class S
        {
            public void FewerParams(int a, int b) { }

            public Task FewerParamsAsync(int a) => Task.CompletedTask;

            public void ViaValueTask() { }

            public ValueTask ViaValueTaskAsync() => default;

            public void ViaTask() { }

            public Task ViaTaskAsync() => Task.CompletedTask;

            public void NotTask() { }

            public int NotTaskAsync() => 0;

            public int Typed() => 0;

            public Task<int> TypedAsync() => Task.FromResult(0);

            public int Mismatch() => 0;

            public Task<string> MismatchAsync() => Task.FromResult("");

            public int PlainForValue() => 0;

            public Task PlainForValueAsync() => Task.CompletedTask;

            public int ValueTyped() => 0;

            public ValueTask<int> ValueTypedAsync() => default;

            public void WrongType(int a) { }

            public Task WrongTypeAsync(string a) => Task.CompletedTask;

            public void ExtraRequired(int a) { }

            public Task ExtraRequiredAsync(int a, int b) => Task.CompletedTask;
        }
        """;

    /// <summary>Verifies a sibling is resolved only when it awaits to what the synchronous call returned and accepts the same arguments.</summary>
    /// <param name="methodName">The synchronous method to resolve a sibling for.</param>
    /// <param name="expected">Whether a sibling should be found.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("FewerParams", false)]
    [Arguments("ViaValueTask", true)]
    [Arguments("ViaTask", true)]
    [Arguments("NotTask", false)]
    [Arguments("Typed", true)]
    [Arguments("Mismatch", false)]
    [Arguments("PlainForValue", false)]
    [Arguments("ValueTyped", true)]
    [Arguments("WrongType", false)]
    [Arguments("ExtraRequired", false)]
    public async Task SiblingIsResolvedOnlyWhenItIsADropInReplacementAsync(string methodName, bool expected)
    {
        var compilation = CSharpCompilation.Create(
            "Siblings",
            [CSharpSyntaxTree.ParseText(Source)],
            [RuntimeMetadataReferences.CoreLibrary]);
        var tasks = AsyncSiblingResolver.TaskTypes.Create(compilation);
        var type = compilation.GetTypeByMetadataName("S");

        await Assert.That(tasks.HasValue).IsTrue();
        await Assert.That(type).IsNotNull();

        var method = (IMethodSymbol)type!.GetMembers(methodName)[0];
        var sibling = AsyncSiblingResolver.TryResolveAsyncSibling(method, tasks!.Value);

        await Assert.That(sibling is not null).IsEqualTo(expected);
    }
}
