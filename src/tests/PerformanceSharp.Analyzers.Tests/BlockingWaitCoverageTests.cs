// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1315NoBlockingWaitAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the node and receiver checks in <see cref="BlockingWait"/>.</summary>
public class BlockingWaitCoverageTests
{
    /// <summary>Source holding awaiters, awaitables and methods that only look like waits.</summary>
    private const string LookalikeWaitsSource = """
                       using System;
                       using System.Runtime.CompilerServices;

                       namespace Other
                       {
                           public struct TaskAwaiter
                           {
                               public void GetResult()
                               {
                               }
                           }
                       }

                       namespace Foo.CompilerServices
                       {
                           public struct TaskAwaiter
                           {
                               public void GetResult()
                               {
                               }
                           }
                       }

                       namespace Foo.Runtime.CompilerServices
                       {
                           public struct TaskAwaiter
                           {
                               public void GetResult()
                               {
                               }
                           }
                       }

                       namespace Outer.System.Runtime.CompilerServices
                       {
                           public struct TaskAwaiter
                           {
                               public void GetResult()
                               {
                               }
                           }
                       }

                       public class Custom
                       {
                           public void RunSynchronously()
                           {
                           }

                           public int GetResult(int value) => value;
                       }

                       public class Awaiter : INotifyCompletion
                       {
                           public bool IsCompleted => true;

                           public void OnCompleted(Action continuation)
                           {
                           }

                           public void GetResult()
                           {
                           }
                       }

                       public class Awaitable
                       {
                           public Awaiter GetAwaiter() => new Awaiter();
                       }

                       public class C
                       {
                           public void M(
                               Other.TaskAwaiter first,
                               Foo.CompilerServices.TaskAwaiter second,
                               Foo.Runtime.CompilerServices.TaskAwaiter third,
                               Outer.System.Runtime.CompilerServices.TaskAwaiter fourth,
                               Custom custom,
                               Awaitable awaitable)
                           {
                               first.GetResult();
                               second.GetResult();
                               third.GetResult();
                               fourth.GetResult();
                               custom.RunSynchronously();
                               _ = custom.GetResult(1);
                               awaitable.GetAwaiter().GetResult();
                           }
                       }
                       """;

    /// <summary>Verifies a node that is neither a member access nor an invocation never matches a wait.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnrelatedNodeKindDoesNotMatchAsync()
    {
        var tree = CSharpSyntaxTree.ParseText("class C { int M(int x) => x; }");
        var compilation = CSharpCompilation.Create("BlockingWaitNodes", [tree], [RuntimeMetadataReferences.CoreLibrary]);
        var model = compilation.GetSemanticModel(tree);
        var tasks = AsyncSiblingResolver.TaskTypes.Create(compilation);
        IdentifierNameSyntax? identifier = null;
        foreach (var node in (await tree.GetRootAsync()).DescendantNodes())
        {
            if (node is not IdentifierNameSyntax found)
            {
                continue;
            }

            identifier = found;
            break;
        }

        await Assert.That(tasks.HasValue).IsTrue();
        await Assert.That(identifier).IsNotNull();

        var site = BlockingWait.TryMatch(identifier!, model, tasks!.Value, CancellationToken.None);

        await Assert.That(site.HasValue).IsFalse();
    }

    /// <summary>Verifies a <c>GetResult</c> call that passes arguments is not an awaiter wait.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task GetResultWithArgumentsDoesNotMatchAsync()
    {
        var tree = CSharpSyntaxTree.ParseText("class C { int M(Custom custom) => custom.GetResult(1); } class Custom { public int GetResult(int value) => value; }");
        var compilation = CSharpCompilation.Create("BlockingWaitArguments", [tree], [RuntimeMetadataReferences.CoreLibrary]);
        var tasks = AsyncSiblingResolver.TaskTypes.Create(compilation);
        InvocationExpressionSyntax? invocation = null;
        foreach (var node in (await tree.GetRootAsync()).DescendantNodes())
        {
            if (node is not InvocationExpressionSyntax found)
            {
                continue;
            }

            invocation = found;
            break;
        }

        await Assert.That(tasks.HasValue).IsTrue();
        await Assert.That(invocation).IsNotNull();

        var site = BlockingWait.TryMatch(invocation!, compilation.GetSemanticModel(tree), tasks!.Value, CancellationToken.None);

        await Assert.That(site.HasValue).IsFalse();
    }

    /// <summary>Verifies awaiters, awaitables and methods that only look like waits are not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LookalikeWaitsAreCleanAsync()
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = LookalikeWaitsSource, };

        await test.RunAsync(CancellationToken.None);
    }
}
