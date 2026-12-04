// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;

using VerifyGuard = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.Sst2273PreferGuardClauseAnalyzer,
    StyleSharp.Analyzers.Sst2273PreferGuardClauseCodeFixProvider>;
using VerifyGuardAnalyzer = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2273PreferGuardClauseAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>
/// Unit tests for SST2273 (prefer a guard clause over a trailing wrapping <c>if</c>). The rule is disabled by
/// default, so every test enables it through an <c>.editorconfig</c> severity entry.
/// </summary>
public class PreferGuardClauseAnalyzerUnitTest
{
    /// <summary>The path the analyzer config file is added at in the test workspace.</summary>
    private const string EditorConfigPath = "/.editorconfig";

    /// <summary>Verifies declarations can be lifted when no sibling scope uses their names.</summary>
    /// <param name="body">The guarded statements declaring names.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("int.TryParse(\"1\", out var item); _ = item;")]
    [Arguments("void Local(int item) { } Local(1);")]
    [Arguments("foreach (var item in new[] { 1 }) { } Work();")]
    [Arguments("try { Work(); } catch (System.Exception item) { _ = item; } Work();")]
    [Arguments("System.Action<int> action = item => { }; action(1);")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DistinctGuardedDeclarationsAreReportedAsync(string body) =>
        VerifyReportedAsync($$"""
            class C
            {
                void M(bool ready)
                {
                    {|SST2273:if|} (ready) { {{body}} }
                }
                void Work() { }
            }
            """);

    /// <summary>Verifies lifting declarations cannot collide with a name in a sibling block.</summary>
    /// <param name="body">The guarded statements declaring the sibling name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("int.TryParse(\"1\", out var item); _ = item;")]
    [Arguments("void item() { } item();")]
    [Arguments("foreach (var item in new[] { 1 }) { } Work();")]
    [Arguments("try { Work(); } catch (System.Exception item) { _ = item; } Work();")]
    [Arguments("System.Action<int> action = item => { }; action(1);")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ConflictingGuardedDeclarationsAreCleanAsync(string body) =>
        VerifyCleanAsync($$"""
            class C
            {
                void M(bool ready)
                {
                    if (ready) { int item = 1; _ = item; }
                    if (ready) { {{body}} }
                }
                void Work() { }
            }
            """);

    /// <summary>Verifies every accessor that returns no value accepts an early return guard.</summary>
    /// <param name="member">The member containing the accessor.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("int P { init { {|SST2273:if|} (value > 0) { Work(); Work(); } } }")]
    [Arguments("event System.Action E { add { {|SST2273:if|} (value != null) { Work(); Work(); } } remove { } }")]
    [Arguments("event System.Action E { add { } remove { {|SST2273:if|} (value != null) { Work(); Work(); } } }")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ValueFreeAccessorsAreReportedAsync(string member) =>
        VerifyReportedAsync($"class C {{ {member} void Work() {{ }} }}");

    /// <summary>Verifies a getter's value requirement prevents a bare return guard.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task GetterGuardIsCleanAsync() =>
        VerifyCleanAsync("class C { int P { get { if (true) { return 1; } } } }");

    /// <summary>Verifies declarations in a top-level block do not imply a member exit boundary.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TopLevelBlockHasNoGuardExitAsync()
    {
        var root = SyntaxFactory.ParseCompilationUnit("{ if (true) { int item = 1; } }");
        var statement = root.DescendantNodes().OfType<IfStatementSyntax>().Single();
        await Assert.That(Sst2273PreferGuardClauseAnalyzer.TryGetGuard(statement, out var jump)).IsFalse();
        await Assert.That(jump).IsEqualTo(SyntaxKind.None);
    }

    /// <summary>Verifies a trailing wrapping <c>if</c> in a void method becomes a <c>return</c> guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task VoidMethodTrailingIfBecomesReturnGuardAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M(bool ready)
                                  {
                                      {|SST2273:if|} (ready)
                                      {
                                          System.Console.WriteLine("a");
                                          System.Console.WriteLine("b");
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M(bool ready)
                                       {
                                           if (!ready)
                                           {
                                               return;
                                           }

                                           System.Console.WriteLine("a");
                                           System.Console.WriteLine("b");
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies a wrapped body carrying a directive is reported but not lifted.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    /// <remarks>
    /// Lifting the work drops the body's braces, and the <c>#endif</c> that closes the region is the leading
    /// trivia of the brace that goes — so the close disappears while the open rides out on a lifted statement.
    /// </remarks>
    [Test]
    public async Task WrappedBodyCarryingADirectiveIsNotLiftedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M(bool ready)
                                  {
                                      {|SST2273:if|} (ready)
                                      {
                              #region Work
                                          System.Console.WriteLine("a");
                                          System.Console.WriteLine("b");
                              #endregion
                                      }
                                  }
                              }
                              """;
        await RunAsync(Source, Source);
    }

    /// <summary>Verifies a trailing wrapping <c>if</c> in a loop body becomes a <c>continue</c> guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LoopTrailingIfBecomesContinueGuardAsync()
    {
        const string Source = """
                              using System.Collections.Generic;

                              public sealed class C
                              {
                                  public void M(List<int> items)
                                  {
                                      foreach (var i in items)
                                      {
                                          {|SST2273:if|} (i > 0)
                                          {
                                              System.Console.WriteLine(i);
                                              System.Console.WriteLine(i + 1);
                                          }
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   using System.Collections.Generic;

                                   public sealed class C
                                   {
                                       public void M(List<int> items)
                                       {
                                           foreach (var i in items)
                                           {
                                               if (i <= 0)
                                               {
                                                   continue;
                                               }

                                               System.Console.WriteLine(i);
                                               System.Console.WriteLine(i + 1);
                                           }
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies an equality condition is flipped to its opposite operator, not wrapped.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task EqualityConditionIsFlippedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M(int x)
                                  {
                                      {|SST2273:if|} (x == 0)
                                      {
                                          System.Console.WriteLine("a");
                                          System.Console.WriteLine("b");
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M(int x)
                                       {
                                           if (x != 0)
                                           {
                                               return;
                                           }

                                           System.Console.WriteLine("a");
                                           System.Console.WriteLine("b");
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies a leading <c>!</c> is stripped rather than doubled.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NegatedConditionUnwrapsAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M(bool ready)
                                  {
                                      {|SST2273:if|} (!ready)
                                      {
                                          System.Console.WriteLine("a");
                                          System.Console.WriteLine("b");
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M(bool ready)
                                       {
                                           if (ready)
                                           {
                                               return;
                                           }

                                           System.Console.WriteLine("a");
                                           System.Console.WriteLine("b");
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies statements before the trailing <c>if</c> stay put ahead of the guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LeadingStatementsAreKeptAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M(int x)
                                  {
                                      var y = x + 1;
                                      {|SST2273:if|} (x > 0)
                                      {
                                          System.Console.WriteLine(y);
                                          System.Console.WriteLine(x);
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M(int x)
                                       {
                                           var y = x + 1;
                                           if (x <= 0)
                                           {
                                               return;
                                           }

                                           System.Console.WriteLine(y);
                                           System.Console.WriteLine(x);
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies an async <c>Task</c> method uses a <c>return</c> guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AsyncTaskMethodBecomesReturnGuardAsync()
    {
        const string Source = """
                              using System.Threading.Tasks;

                              public sealed class C
                              {
                                  public async Task M(bool ready)
                                  {
                                      {|SST2273:if|} (ready)
                                      {
                                          await Task.Yield();
                                          System.Console.WriteLine("a");
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   using System.Threading.Tasks;

                                   public sealed class C
                                   {
                                       public async Task M(bool ready)
                                       {
                                           if (!ready)
                                           {
                                               return;
                                           }

                                           await Task.Yield();
                                           System.Console.WriteLine("a");
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies a value-free accessor body uses a <c>return</c> guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SetAccessorTrailingIfBecomesReturnGuardAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  private bool _enabled;

                                  public bool Enabled
                                  {
                                      set
                                      {
                                          {|SST2273:if|} (value)
                                          {
                                              _enabled = value;
                                              System.Console.WriteLine("set");
                                          }
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       private bool _enabled;

                                       public bool Enabled
                                       {
                                           set
                                           {
                                               if (!value)
                                               {
                                                   return;
                                               }

                                               _enabled = value;
                                               System.Console.WriteLine("set");
                                           }
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies a constructor body uses a <c>return</c> guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConstructorTrailingIfBecomesReturnGuardAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public C(bool ready)
                                  {
                                      {|SST2273:if|} (ready)
                                      {
                                          System.Console.WriteLine("a");
                                          System.Console.WriteLine("b");
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public C(bool ready)
                                       {
                                           if (!ready)
                                           {
                                               return;
                                           }

                                           System.Console.WriteLine("a");
                                           System.Console.WriteLine("b");
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies a local function body uses a <c>return</c> guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LocalFunctionTrailingIfBecomesReturnGuardAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void Outer(bool ready)
                                  {
                                      Inner();

                                      void Inner()
                                      {
                                          {|SST2273:if|} (ready)
                                          {
                                              System.Console.WriteLine("a");
                                              System.Console.WriteLine("b");
                                          }
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void Outer(bool ready)
                                       {
                                           Inner();

                                           void Inner()
                                           {
                                               if (!ready)
                                               {
                                                   return;
                                               }

                                               System.Console.WriteLine("a");
                                               System.Console.WriteLine("b");
                                           }
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies a <c>for</c> loop body uses a <c>continue</c> guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ForLoopTrailingIfBecomesContinueGuardAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M(int n)
                                  {
                                      for (int i = 0; i < n; i++)
                                      {
                                          {|SST2273:if|} (i == 3)
                                          {
                                              System.Console.WriteLine("a");
                                              System.Console.WriteLine("b");
                                          }
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M(int n)
                                       {
                                           for (int i = 0; i < n; i++)
                                           {
                                               if (i != 3)
                                               {
                                                   continue;
                                               }

                                               System.Console.WriteLine("a");
                                               System.Console.WriteLine("b");
                                           }
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies an inequality condition is flipped to equality.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InequalityConditionIsFlippedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M(int x)
                                  {
                                      {|SST2273:if|} (x != 0)
                                      {
                                          System.Console.WriteLine("a");
                                          System.Console.WriteLine("b");
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M(int x)
                                       {
                                           if (x == 0)
                                           {
                                               return;
                                           }

                                           System.Console.WriteLine("a");
                                           System.Console.WriteLine("b");
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies an async iterator, where a bare <c>return;</c> is not valid, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AsyncIteratorMethodIsCleanAsync()
    {
        var test = CreateTest(
            """
            using System.Collections.Generic;
            using System.Threading.Tasks;

            public sealed class C
            {
                public async IAsyncEnumerable<int> M(bool ready)
                {
                    await Task.Yield();
                    if (ready)
                    {
                        yield return 1;
                        yield return 2;
                    }
                }
            }
            """,
            optionLine: null);
        test.ReferenceAssemblies = ReferenceAssemblies.Net.Net80;
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a <c>while</c> loop body uses a <c>continue</c> guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task WhileLoopTrailingIfBecomesContinueGuardAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M(int n)
                                  {
                                      while (n > 0)
                                      {
                                          n--;
                                          {|SST2273:if|} (n == 3)
                                          {
                                              System.Console.WriteLine("a");
                                              System.Console.WriteLine("b");
                                          }
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M(int n)
                                       {
                                           while (n > 0)
                                           {
                                               n--;
                                               if (n != 3)
                                               {
                                                   continue;
                                               }

                                               System.Console.WriteLine("a");
                                               System.Console.WriteLine("b");
                                           }
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies an async fully qualified <c>Task</c> return type uses a <c>return</c> guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FullyQualifiedAsyncTaskBecomesReturnGuardAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public async System.Threading.Tasks.Task M(bool ready)
                                  {
                                      {|SST2273:if|} (ready)
                                      {
                                          await System.Threading.Tasks.Task.Yield();
                                          System.Console.WriteLine("a");
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public async System.Threading.Tasks.Task M(bool ready)
                                       {
                                           if (!ready)
                                           {
                                               return;
                                           }

                                           await System.Threading.Tasks.Task.Yield();
                                           System.Console.WriteLine("a");
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies two trailing guards in one file are both reported and fixed.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TwoMethodsAreBothFixedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M1(bool a)
                                  {
                                      {|SST2273:if|} (a)
                                      {
                                          System.Console.WriteLine("1a");
                                          System.Console.WriteLine("1b");
                                      }
                                  }

                                  public void M2(bool b)
                                  {
                                      {|SST2273:if|} (b)
                                      {
                                          System.Console.WriteLine("2a");
                                          System.Console.WriteLine("2b");
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M1(bool a)
                                       {
                                           if (!a)
                                           {
                                               return;
                                           }

                                           System.Console.WriteLine("1a");
                                           System.Console.WriteLine("1b");
                                       }

                                       public void M2(bool b)
                                       {
                                           if (!b)
                                           {
                                               return;
                                           }

                                           System.Console.WriteLine("2a");
                                           System.Console.WriteLine("2b");
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource);
    }

    /// <summary>Verifies a brace-less single statement fires and fixes when the threshold is lowered.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task BracelessThenBranchFiresWithLoweredThresholdAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M(bool ready)
                                  {
                                      {|SST2273:if|} (ready)
                                          System.Console.WriteLine("a");
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M(bool ready)
                                       {
                                           if (!ready)
                                           {
                                               return;
                                           }

                                           System.Console.WriteLine("a");
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource, "stylesharp.SST2273.min_wrapped_statements = 1");
    }

    /// <summary>Verifies a trailing <c>if</c> nested inside another is flattened once the outer one is.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    /// <remarks>
    /// Only the outer <c>if</c> is a trailing statement of a body to begin with; the inner one becomes a
    /// trailing statement only after the outer is lifted. A single pass therefore reports one site and leaves
    /// the other, and re-running the fix converges — which is why a one-pass tool still shows sites afterwards.
    /// </remarks>
    [Test]
    public async Task NestedTrailingIfsFlattenOverSuccessivePassesAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M(bool a, bool b)
                                  {
                                      {|SST2273:if|} (a)
                                      {
                                          System.Console.WriteLine("1");
                                          if (b)
                                          {
                                              System.Console.WriteLine("2");
                                              System.Console.WriteLine("3");
                                          }
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M(bool a, bool b)
                                       {
                                           if (!a)
                                           {
                                               return;
                                           }

                                           System.Console.WriteLine("1");
                                           if (!b)
                                           {
                                               return;
                                           }

                                           System.Console.WriteLine("2");
                                           System.Console.WriteLine("3");
                                       }
                                   }
                                   """;
        var test = CreateTest(Source, optionLine: null);
        test.FixedCode = FixedSource;

        // Two passes: the inner 'if' only becomes a trailing statement once the outer one is lifted.
        const int NestedIfFlattenPassCount = 2;

        test.NumberOfIncrementalIterations = NestedIfFlattenPassCount;
        test.NumberOfFixAllIterations = NestedIfFlattenPassCount;
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a nested embedded <c>if</c> — whose parent is another <c>if</c>, not a block — is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NestedEmbeddedIfIsCleanAsync() =>
        VerifyCleanAsync(
            """
            public sealed class C
            {
                public void M(bool a, bool b)
                {
                    if (a)
                        if (b)
                        {
                            System.Console.WriteLine("a");
                            System.Console.WriteLine("b");
                        }
                }
            }
            """);

    /// <summary>Verifies a lowered <c>min_wrapped_statements</c> lets a single-statement body fire.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LoweredThresholdFiresOnSingleStatementAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M(bool ready)
                                  {
                                      {|SST2273:if|} (ready)
                                      {
                                          System.Console.WriteLine("a");
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M(bool ready)
                                       {
                                           if (!ready)
                                           {
                                               return;
                                           }

                                           System.Console.WriteLine("a");
                                       }
                                   }
                                   """;
        await RunAsync(Source, FixedSource, "stylesharp.SST2273.min_wrapped_statements = 1");
    }

    /// <summary>Verifies an <c>if</c> with an <c>else</c> branch is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ElseBranchIsCleanAsync() =>
        VerifyCleanAsync(
            """
            public sealed class C
            {
                public void M(bool ready)
                {
                    if (ready)
                    {
                        System.Console.WriteLine("a");
                        System.Console.WriteLine("b");
                    }
                    else
                    {
                        System.Console.WriteLine("c");
                    }
                }
            }
            """);

    /// <summary>Verifies a trailing <c>if</c> wrapping a single statement is left alone by default.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SingleWrappedStatementIsCleanAsync() =>
        VerifyCleanAsync(
            """
            public sealed class C
            {
                public void M(bool ready)
                {
                    if (ready)
                    {
                        System.Console.WriteLine("a");
                    }
                }
            }
            """);

    /// <summary>Verifies an <c>if</c> that is not the last statement is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StatementsAfterIfAreCleanAsync() =>
        VerifyCleanAsync(
            """
            public sealed class C
            {
                public void M(bool ready)
                {
                    if (ready)
                    {
                        System.Console.WriteLine("a");
                        System.Console.WriteLine("b");
                    }

                    System.Console.WriteLine("c");
                }
            }
            """);

    /// <summary>Verifies a block nested inside a <c>try</c> is not an exit boundary and is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonBodyBlockIsCleanAsync() =>
        VerifyCleanAsync(
            """
            public sealed class C
            {
                public void M(bool ready)
                {
                    try
                    {
                        if (ready)
                        {
                            System.Console.WriteLine("a");
                            System.Console.WriteLine("b");
                        }
                    }
                    finally
                    {
                        System.Console.WriteLine("done");
                    }
                }
            }
            """);

    /// <summary>Verifies an iterator method, where a bare <c>return;</c> is not valid, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task IteratorMethodIsCleanAsync() =>
        VerifyCleanAsync(
            """
            using System.Collections.Generic;

            public sealed class C
            {
                public IEnumerable<int> M(bool ready)
                {
                    if (ready)
                    {
                        yield return 1;
                        yield return 2;
                    }
                }
            }
            """);

    /// <summary>Verifies a raised <c>min_wrapped_statements</c> keeps a two-statement body silent.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RaisedThresholdKeepsTwoStatementBodyCleanAsync() =>
        VerifyCleanAsync(
            """
            public sealed class C
            {
                public void M(bool ready)
                {
                    if (ready)
                    {
                        System.Console.WriteLine("a");
                        System.Console.WriteLine("b");
                    }
                }
            }
            """,
            "stylesharp.SST2273.min_wrapped_statements = 3");

    /// <summary>Verifies a trailing <c>if</c> is left alone when another block already declares one of its names.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    /// <remarks>
    /// Unwrapping moves the body's declarations into the enclosing scope, and a name a sibling block declares
    /// stops compiling once one of the two encloses the other.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TrailingIfIsCleanWhenAnotherBlockDeclaresTheSameNameAsync() =>
        VerifyCleanAsync(
            """
            public sealed class C
            {
                public void M(bool first, bool second)
                {
                    if (first)
                    {
                        var value = 1;
                        System.Console.WriteLine(value);
                    }

                    if (second)
                    {
                        var value = 2;
                        System.Console.WriteLine(value);
                    }
                }
            }
            """);

    /// <summary>Verifies an earlier field read keeps its binding when a nested local has the same name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EarlierFieldReferencePreventsGuardAsync() =>
        VerifyCleanAsync("""
            public sealed class C
            {
                private int value = 123;

                public void Run(bool ready)
                {
                    System.Console.WriteLine(value);
                    if (ready)
                    {
                        int value = 456;
                        System.Console.WriteLine(value);
                    }
                }
            }
            """);

    /// <summary>Verifies a three-valued comparison cannot be safely inverted into a guard.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ThreeValuedConditionPreventsGuardAsync() =>
        VerifyCleanAsync("""
            using System.Data.SqlTypes;

            public sealed class C
            {
                public void Run(SqlInt32 left, SqlInt32 right)
                {
                    if (left == right)
                    {
                        System.Console.WriteLine(left);
                        System.Console.WriteLine(right);
                    }
                }
            }
            """);

    /// <summary>Runs a code-fix verification with the disabled rule enabled.</summary>
    /// <param name="source">The markup source.</param>
    /// <param name="fixedSource">The expected fixed source.</param>
    /// <param name="optionLine">An optional extra <c>.editorconfig</c> option line.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, string fixedSource, string? optionLine = null)
    {
        var test = CreateTest(source, optionLine);
        test.FixedCode = fixedSource;
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs a verification that expects no diagnostics.</summary>
    /// <param name="source">The source with no markup.</param>
    /// <param name="optionLine">An optional extra <c>.editorconfig</c> option line.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyCleanAsync(string source, string? optionLine = null)
    {
        var test = CreateTest(source, optionLine);
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs an analyzer-only verification with the disabled rule enabled.</summary>
    /// <param name="source">The markup source.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyReportedAsync(string source)
    {
        var test = new VerifyGuardAnalyzer.Test { TestCode = source };
        test.TestState.AnalyzerConfigFiles.Add((EditorConfigPath, CreateConfig(null)));
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Creates a verifier test with SST2273 enabled and any extra option applied.</summary>
    /// <param name="source">The markup source.</param>
    /// <param name="optionLine">An optional extra <c>.editorconfig</c> option line.</param>
    /// <returns>The configured test.</returns>
    private static VerifyGuard.Test CreateTest(string source, string? optionLine)
    {
        var test = new VerifyGuard.Test { TestCode = source, };
        var config = CreateConfig(optionLine);
        test.TestState.AnalyzerConfigFiles.Add((EditorConfigPath, config));
        test.FixedState.AnalyzerConfigFiles.Add((EditorConfigPath, config));
        return test;
    }

    /// <summary>Creates the <c>.editorconfig</c> text that enables SST2273 with any extra option applied.</summary>
    /// <param name="optionLine">An optional extra <c>.editorconfig</c> option line.</param>
    /// <returns>The configuration text.</returns>
    private static string CreateConfig(string? optionLine)
    {
        const string Config = """
                              root = true

                              [*.cs]
                              dotnet_diagnostic.SST2273.severity = warning

                              """;
        return optionLine is null ? Config : $"{Config}{optionLine}\n";
    }
}
