// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;

using Verify = PerformanceSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    PerformanceSharp.Analyzers.Psh1311RemovePassThroughStateMachineAnalyzer,
    PerformanceSharp.Analyzers.Psh1311RemovePassThroughStateMachineCodeFixProvider>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Tests for <see cref="Psh1311RemovePassThroughStateMachineAnalyzer"/> (PSH1311 pass-through async state machine).</summary>
public class RemovePassThroughStateMachineAnalyzerUnitTest
{
    /// <summary>Verifies block-bodied local functions return the forwarded task directly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task LocalFunctionBlockIsRewrittenAsync() =>
        VerifyAsync(
            "using System.Threading.Tasks; class C { Task M() { {|PSH1311:async|} Task Local() { await Task.CompletedTask; } return Local(); } }",
            "using System.Threading.Tasks; class C { Task M() { Task Local() { return Task.CompletedTask; } return Local(); } }");

    /// <summary>Verifies an expression-bodied pass-through await is flagged and unwrapped.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ExpressionBodiedPassThroughIsFlaggedAndFixedAsync()
    {
        const string Source = """
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public {|PSH1311:async|} Task M() => await Inner();

                                  public Task Inner() => Task.CompletedTask;
                              }
                              """;
        const string FixedSource = """
                                   using System.Threading.Tasks;

                                   public class C
                                   {
                                       public Task M() => Inner();

                                       public Task Inner() => Task.CompletedTask;
                                   }
                                   """;
        await VerifyAsync(Source, FixedSource);
    }

    /// <summary>Verifies a lone <c>return await</c> of a matching generic task is flagged and unwrapped.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task BlockReturnAwaitGenericTaskIsFlaggedAndFixedAsync()
    {
        const string Source = """
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public {|PSH1311:async|} Task<int> M()
                                  {
                                      return await Inner();
                                  }

                                  public Task<int> Inner() => Task.FromResult(0);
                              }
                              """;
        const string FixedSource = """
                                   using System.Threading.Tasks;

                                   public class C
                                   {
                                       public Task<int> M()
                                       {
                                           return Inner();
                                       }

                                       public Task<int> Inner() => Task.FromResult(0);
                                   }
                                   """;
        await VerifyAsync(Source, FixedSource);
    }

    /// <summary>Verifies a lone <c>await</c> statement in a Task-returning body is flagged and rewritten to a return.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StatementAwaitTaskIsFlaggedAndFixedAsync()
    {
        const string Source = """
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public {|PSH1311:async|} Task M()
                                  {
                                      await Inner();
                                  }

                                  public Task Inner() => Task.CompletedTask;
                              }
                              """;
        const string FixedSource = """
                                   using System.Threading.Tasks;

                                   public class C
                                   {
                                       public Task M()
                                       {
                                           return Inner();
                                       }

                                       public Task Inner() => Task.CompletedTask;
                                   }
                                   """;
        await VerifyAsync(Source, FixedSource);
    }

    /// <summary>Verifies the fix strips a trailing ConfigureAwait from the forwarded task.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConfigureAwaitIsStrippedAsync()
    {
        const string Source = """
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public {|PSH1311:async|} Task M()
                                  {
                                      await Inner().ConfigureAwait(false);
                                  }

                                  public Task Inner() => Task.CompletedTask;
                              }
                              """;
        const string FixedSource = """
                                   using System.Threading.Tasks;

                                   public class C
                                   {
                                       public Task M()
                                       {
                                           return Inner();
                                       }

                                       public Task Inner() => Task.CompletedTask;
                                   }
                                   """;
        await VerifyAsync(Source, FixedSource);
    }

    /// <summary>Verifies a pass-through async local function is flagged and unwrapped.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LocalFunctionPassThroughIsFlaggedAndFixedAsync()
    {
        const string Source = """
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public Task M()
                                  {
                                      return Local();

                                      {|PSH1311:async|} Task Local() => await Inner();
                                  }

                                  public Task Inner() => Task.CompletedTask;
                              }
                              """;
        const string FixedSource = """
                                   using System.Threading.Tasks;

                                   public class C
                                   {
                                       public Task M()
                                       {
                                           return Local();

                                           Task Local() => Inner();
                                       }

                                       public Task Inner() => Task.CompletedTask;
                                   }
                                   """;
        await VerifyAsync(Source, FixedSource);
    }

    /// <summary>Verifies a body with a statement before the tail await stays clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TwoStatementBodyIsCleanAsync() =>
        VerifyAsync(
            """
            using System.Threading.Tasks;

            public class C
            {
                public async Task M()
                {
                    System.Console.WriteLine("start");
                    await Inner();
                }

                public Task Inner() => Task.CompletedTask;
            }
            """);

    /// <summary>Verifies an await inside a using statement stays clean; the task must not outlive the resource.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AwaitInsideUsingIsCleanAsync() =>
        VerifyAsync(
            """
            using System.Threading.Tasks;

            public class C
            {
                public async Task M()
                {
                    using (var stream = new System.IO.MemoryStream())
                    {
                        await Inner();
                    }
                }

                public Task Inner() => Task.CompletedTask;
            }
            """);

    /// <summary>Verifies an async void method stays clean; there is no task to forward.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AsyncVoidIsCleanAsync() =>
        VerifyAsync(
            """
            using System.Threading.Tasks;

            public class C
            {
                public async void M() => await Inner();

                public Task Inner() => Task.CompletedTask;
            }
            """);

    /// <summary>Verifies awaiting a ValueTask in a Task-returning method stays clean; the types do not match.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ValueTaskAwaitInTaskMethodIsCleanAsync() =>
        VerifyAsync(
            """
            using System.Threading.Tasks;

            public class C
            {
                public async Task M()
                {
                    await Inner();
                }

                public ValueTask Inner() => default;
            }
            """);

    /// <summary>Verifies a covariant generic forward stays clean; Task&lt;string&gt; is not Task&lt;object&gt;.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CovariantGenericTaskIsCleanAsync() =>
        VerifyAsync(
            """
            using System.Threading.Tasks;

            public class C
            {
                public async Task<object> M()
                {
                    return await Inner();
                }

                public Task<string> Inner() => Task.FromResult("x");
            }
            """);

    /// <summary>Verifies an async lambda stays clean; only methods and local functions are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AsyncLambdaIsCleanAsync() =>
        VerifyAsync(
            """
            using System;
            using System.Threading.Tasks;

            public class C
            {
                public Func<Task> M() => async () => await Inner();

                public Task Inner() => Task.CompletedTask;
            }
            """);

    /// <summary>Verifies nested awaits in invocation arguments keep the enclosing method or local function async across expression and block bodies.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NestedAwaitInArgumentIsCleanAsync() =>
        VerifyAsync(
            """
            using System.Threading.Tasks;

            public class C
            {
                public async Task<string> ExpressionBodiedAsync() =>
                    await GetTextAsync(await GetIdAsync());

                public async Task<string> BlockReturnAsync()
                {
                    return await GetTextAsync(await GetIdAsync());
                }

                public async Task BlockStatementAsync()
                {
                    await RunStepAsync(await GetIdAsync());
                }

                public Task<int> EnclosingLocalFunctions()
                {
                    async Task<int> LocalArrowAsync() => await OuterAsync(await InnerAsync());

                    async Task<int> LocalBlockAsync()
                    {
                        return await OuterAsync(await InnerAsync());
                    }

                    _ = LocalArrowAsync();
                    return LocalBlockAsync();
                }

                private static Task<int> GetIdAsync() => Task.FromResult(1);

                private static Task<string> GetTextAsync(int id) => Task.FromResult(id.ToString());

                private static Task RunStepAsync(int id) => Task.CompletedTask;

                private static Task<int> InnerAsync() => Task.FromResult(2);

                private static Task<int> OuterAsync(int value) => Task.FromResult(value);
            }
            """);

    /// <summary>Verifies awaits in receivers, index targets, index arguments, and chained tasks keep the enclosing method async.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NestedAwaitInReceiverOrIndexIsCleanAsync() =>
        VerifyAsync(
            """
            using System.Threading.Tasks;

            public class Item
            {
                public Task<string> ReadTextAsync() => Task.FromResult("ok");
            }

            public class C
            {
                public async Task<string> AwaitedIndexedReceiverAsync() =>
                    await (await GetItemsAsync())[0].ReadTextAsync();

                public async Task<string> AwaitedIndexArgumentAsync(Item[] items) =>
                    await items[await GetIndexAsync()].ReadTextAsync();

                public async Task<string> AwaitedDirectReceiverAsync() =>
                    await (await GetItemAsync()).ReadTextAsync();

                public async Task<string> BlockAwaitedReceiverAsync()
                {
                    return await (await GetItemsAsync())[0].ReadTextAsync();
                }

                public async Task DoubleAwaitAsync() =>
                    await await GetNestedTaskAsync();

                public async Task ConfiguredDoubleAwaitAsync() =>
                    await (await GetNestedTaskAsync()).ConfigureAwait(false);

                private static Task<Item[]> GetItemsAsync() => Task.FromResult(new[] { new Item() });

                private static Task<Item> GetItemAsync() => Task.FromResult(new Item());

                private static Task<int> GetIndexAsync() => Task.FromResult(0);

                private static Task<Task> GetNestedTaskAsync() => Task.FromResult(Task.CompletedTask);
            }
            """);

    /// <summary>Verifies an earlier await in the same method before a trailing <c>return await</c> stays clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EarlierAwaitBeforeReturnAwaitIsCleanAsync() =>
        VerifyAsync(
            """
            using System.Threading.Tasks;

            public class C
            {
                public async Task<string> PrepareThenReturnAsync()
                {
                    await PrepareAsync();
                    return await GetTextAsync(1);
                }

                public async Task<string> LocalAwaitThenReturnAsync()
                {
                    var id = await GetIdAsync();
                    return await GetTextAsync(id);
                }

                private static Task PrepareAsync() => Task.CompletedTask;

                private static Task<int> GetIdAsync() => Task.FromResult(1);

                private static Task<string> GetTextAsync(int id) => Task.FromResult(id.ToString());
            }
            """);

    /// <summary>Verifies an await inside an independently async lambda or anonymous method does not block unwrapping the outer pass-through method.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NestedAsyncAnonymousFunctionsAllowOuterPassThroughAsync()
    {
        const string Source = """
                              using System;
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public {|PSH1311:async|} Task<int> WithAsyncLambdaAsync() =>
                                      await RunAsync(async () => await InnerAsync());

                                  public {|PSH1311:async|} Task WithAsyncDelegateAsync()
                                  {
                                      await RunWorkAsync(async delegate { await StepAsync(); });
                                  }

                                  private static Task<int> RunAsync(Func<Task<int>> work) => work();

                                  private static Task RunWorkAsync(Func<Task> work) => work();

                                  private static Task<int> InnerAsync() => Task.FromResult(1);

                                  private static Task StepAsync() => Task.CompletedTask;
                              }
                              """;
        const string FixedSource = """
                                   using System;
                                   using System.Threading.Tasks;

                                   public class C
                                   {
                                       public Task<int> WithAsyncLambdaAsync() =>
                                           RunAsync(async () => await InnerAsync());

                                       public Task WithAsyncDelegateAsync()
                                       {
                                           return RunWorkAsync(async delegate { await StepAsync(); });
                                       }

                                       private static Task<int> RunAsync(Func<Task<int>> work) => work();

                                       private static Task RunWorkAsync(Func<Task> work) => work();

                                       private static Task<int> InnerAsync() => Task.FromResult(1);

                                       private static Task StepAsync() => Task.CompletedTask;
                                   }
                                   """;
        await VerifyAsync(Source, FixedSource);
    }

    /// <summary>Verifies a multi-await local function inside a lambda keeps its async modifier while the outer pass-through method unwraps.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MultiAwaitLocalFunctionInsideLambdaAllowsOuterPassThroughAsync()
    {
        const string Source = """
                              using System;
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public {|PSH1311:async|} Task<int> OuterAsync() =>
                                      await RunAsync(() =>
                                      {
                                          async Task<int> LocalMultiAwaitAsync() => await OuterStepAsync(await InnerAsync());
                                          return LocalMultiAwaitAsync();
                                      });

                                  private static Task<int> RunAsync(Func<Task<int>> work) => work();

                                  private static Task<int> InnerAsync() => Task.FromResult(1);

                                  private static Task<int> OuterStepAsync(int value) => Task.FromResult(value);
                              }
                              """;
        const string FixedSource = """
                                   using System;
                                   using System.Threading.Tasks;

                                   public class C
                                   {
                                       public Task<int> OuterAsync() =>
                                           RunAsync(() =>
                                           {
                                               async Task<int> LocalMultiAwaitAsync() => await OuterStepAsync(await InnerAsync());
                                               return LocalMultiAwaitAsync();
                                           });

                                       private static Task<int> RunAsync(Func<Task<int>> work) => work();

                                       private static Task<int> InnerAsync() => Task.FromResult(1);

                                       private static Task<int> OuterStepAsync(int value) => Task.FromResult(value);
                                   }
                                   """;
        await VerifyAsync(Source, FixedSource);
    }

    /// <summary>Verifies an outer pass-through method and a nested pass-through local function inside a lambda both unwrap cleanly.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NestedPassThroughLocalFunctionInsideLambdaComposesAsync()
    {
        const string Source = """
                              using System;
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public {|PSH1311:async|} Task<int> OuterAsync() =>
                                      await RunAsync(() =>
                                      {
                                          {|PSH1311:async|} Task<int> LocalAsync() => await InnerAsync();
                                          return LocalAsync();
                                      });

                                  private static Task<int> RunAsync(Func<Task<int>> work) => work();

                                  private static Task<int> InnerAsync() => Task.FromResult(1);
                              }
                              """;
        const string FixedSource = """
                                   using System;
                                   using System.Threading.Tasks;

                                   public class C
                                   {
                                       public Task<int> OuterAsync() =>
                                           RunAsync(() =>
                                           {
                                               Task<int> LocalAsync() => InnerAsync();
                                               return LocalAsync();
                                           });

                                       private static Task<int> RunAsync(Func<Task<int>> work) => work();

                                       private static Task<int> InnerAsync() => Task.FromResult(1);
                                   }
                                   """;
        await VerifyAsync(Source, FixedSource);
    }

    /// <summary>Verifies an async lambda before a sibling await in the enclosing method does not hide the enclosing await.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SiblingAsyncLambdaWithEnclosingAwaitIsCleanAsync() =>
        VerifyAsync(
            """
            using System;
            using System.Threading.Tasks;

            public class C
            {
                public async Task<int> MAsync() =>
                    await CombineAsync(async () => await InnerAsync(), await InnerAsync());

                private static Task<int> CombineAsync(Func<Task<int>> first, int second) => first();

                private static Task<int> InnerAsync() => Task.FromResult(1);
            }
            """);

    /// <summary>Runs a verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The test source.</param>
    /// <param name="fixedSource">The expected fixed source, when a fix should apply.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source, string? fixedSource = null)
    {
        var test = new Verify.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = source, };
        if (fixedSource is not null)
        {
            test.FixedCode = fixedSource;
        }

        await test.RunAsync(CancellationToken.None);
    }
}
