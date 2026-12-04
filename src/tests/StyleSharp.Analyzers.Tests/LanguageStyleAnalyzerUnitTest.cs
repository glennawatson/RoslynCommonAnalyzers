// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using VerifyLanguageStyle = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.LanguageStyleAnalyzer,
    StyleSharp.Analyzers.LanguageStyleCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Unit tests for the grouped language-style readability analyzer (SST1193-SST1199).</summary>
public class LanguageStyleAnalyzerUnitTest
{
    /// <summary>The path the analyzer config file is added at in the test workspace.</summary>
    private const string EditorConfigPath = "/.editorconfig";

    /// <summary>Verifies expression trees retain their original null checks because they cannot use conditional access.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NullConditionalInsideExpressionTreeIsCleanAsync() =>
        VerifyLanguageStyle.VerifyAnalyzerAsync(
            """
            using System;
            using System.Linq.Expressions;

            public class C
            {
                public C Value;

                public Expression<Func<C, C>> Choose() => entry => entry == null ? null : entry.Value;
            }
            """);

    /// <summary>Verifies older projects are not offered unrecognized initializer or coalescing syntax.</summary>
    /// <param name="languageVersion">The language version used to compile the source.</param>
    /// <param name="body">The original statements that should stay unchanged.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(LanguageVersion.CSharp1, "return primary != null ? primary : fallback;")]
    [Arguments(LanguageVersion.CSharp2, "C entry = new C(); entry.Name = \"item\"; return entry;")]
    [Arguments(LanguageVersion.CSharp2, "System.Collections.ArrayList entries = new System.Collections.ArrayList(); entries.Add(1); return primary;")]
    public async Task OlderReplacementsAreSilentBeforeTheirLanguageVersionAsync(LanguageVersion languageVersion, string body)
    {
        var source = $"public class C {{ public string Name; public C Choose(C primary, C fallback) {{ {body} }} }}";
        var test = new VerifyLanguageStyle.Test { TestCode = source };
        test.SolutionTransforms.Add((solution, projectId) =>
        {
            var options = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, options.WithLanguageVersion(languageVersion));
        });
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies unavailable C# 6 replacements are not suggested in C# 5.</summary>
    /// <param name="expression">The expression that cannot use the recommended syntax yet.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("person == null ? null : person.Name")]
    [Arguments("typeof(C).Name")]
    public async Task CSharp6ReplacementsAreSilentInCSharp5Async(string expression)
    {
        var source = $"public class C {{ public string Name; public string GetName(C person) {{ return {expression}; }} }}";
        var test = new VerifyLanguageStyle.Test { TestCode = source };
        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var options = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, options.WithLanguageVersion(LanguageVersion.CSharp5));
        });
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Checks an incomplete interface construction is still classified from its bound enumerable type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IncompleteEnumerableConstructionUsesItsBoundTypeAsync()
    {
        var test = new VerifyLanguageStyle.Test
        {
            CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None,
            TestCode = """
                using System.Collections;
                class C
                {
                    void M() { var values = {|SST1194:new IEnumerable()|}; values.Add(1); }
                }
                static class Extensions
                {
                    public static void Add(this IEnumerable values, int item) { }
                }
                """,
        };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Checks reversed null checks, inequality, and mismatched conditional branches.</summary>
    /// <param name="expression">The conditional expression with expected markup.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("{|SST1195:null != x ? x : y|}")]
    [Arguments("{|SST1196:null == x ? null : x.P|}")]
    [Arguments("x == null ? y : x.P")]
    [Arguments("x == null ? null : y.P")]
    [Arguments("x == null ? null : F(x)")]
    [Arguments("1 < 2 ? x : y")]
    public Task NullConditionalShapesRespectTheirOperandsAsync(string expression) =>
        VerifyLanguageStyle.VerifyAnalyzerAsync($"class C {{ public C P; C F(C x) => x; C M(C x, C y) => {expression}; }}");

    /// <summary>Checks near-miss initializer and conditional statements remain unchanged.</summary>
    /// <param name="body">The method body to analyze.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("var x = new C();")]
    [Arguments("var x = new C(); x.Add(1);")]
    [Arguments("var x = new C(); x.P = x;")]
    [Arguments("var x = new C(); x.Add(x);")]
    [Arguments("var x = new C(); y.Add(1);")]
    [Arguments("var x = new C(); y.P = null;")]
    [Arguments("var x = new C(); (x).P = null;")]
    [Arguments("if (flag) { return; } else { return; }")]
    [Arguments("if (flag) y = null; else { }")]
    [Arguments("if (flag) { } else y = null;")]
    [Arguments("if (flag) { y = null; } else { this.P = null; }")]
    [Arguments("if (flag) { this.P = null; } else { this.P = null; }")]
    [Arguments("if (flag) { y = null; } else { C z = null; }")]
    public Task InitializerAndAssignmentNearMissesAreCleanAsync(string body) =>
        VerifyLanguageStyle.VerifyAnalyzerAsync($"class C {{ public C P; public void Add(object value) {{ }} void M(bool flag, C y) {{ {body} }} }}");

    /// <summary>Checks embedded return and assignment shapes report when their values and targets are suitable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EmbeddedStatementsAreReportedAsync() => VerifyLanguageStyle.VerifyAnalyzerAsync("""
        class C
        {
            int M(bool flag) { int x = 0; {|SST1197:if|} (flag) return 1; return x; }
            void N(bool flag, int x) { {|SST1198:if|} (flag) x = 1; else x = 2; }
            string P() => {|SST1199:typeof(global::System.String).Name|};
        }
        """);

    /// <summary>Checks a nested conditional anywhere in a return branch prevents a conditional-return suggestion.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NestedConditionalInReturnedInvocationIsCleanAsync() => VerifyLanguageStyle.VerifyAnalyzerAsync("""
        class C
        {
            int M(bool flag, bool other) { if (flag) return F(other ? 1 : 2); return 3; }
            int F(int value) => value;
        }
        """);

    /// <summary>Checks unresolved initializer members and invocation overloads are ignored.</summary>
    /// <param name="statement">The incomplete statement following the construction.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("x.Missing = 1;")]
    [Arguments("x.Add = 1;")]
    [Arguments("x.Add();")]
    [Arguments("x.Add(1, 2);")]
    public async Task UnresolvedInitializerMembersAreCleanAsync(string statement)
    {
        var test = new VerifyLanguageStyle.Test
        {
            CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None,
            TestCode = $"class C {{ public void Add(int value) {{ }} void M() {{ var x = new C(); {statement} }} }}",
        };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Checks boolean-literal returns, nested statements, and generic containing types stay unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConditionalAndTypeNameNearMissesAreCleanAsync() => VerifyLanguageStyle.VerifyAnalyzerAsync("""
        class C
        {
            bool M(bool flag, bool value) { if (flag) return true; return value; }
            bool N(bool flag, bool value) { if (flag) return false; return value; }
            int P(bool flag) { while (flag) if (flag) return 1; return 2; }
            string Name() => typeof(Outer<int>.Inner).Name;
        }
        class Outer<T> { public class Inner { } }
        """);

    /// <summary>Verifies object initializer opportunities are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ObjectInitializerCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                                  public string Name { get; set; } = "";
                              }

                              public sealed class C
                              {
                                  public Person M()
                                  {
                                      var person = {|SST1193:new Person()|};
                                      person.Name = "Ada";
                                      return person;
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class Person
                                   {
                                       public string Name { get; set; } = "";
                                   }

                                   public sealed class C
                                   {
                                       public Person M()
                                       {
                                           var person = new Person() { Name = "Ada" };
                                           return person;
                                       }
                                   }
                                   """;
        await VerifyLanguageStyle.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies collection initializer opportunities are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CollectionInitializerCandidateIsFixedAsync()
    {
        const string Source = """
                              using System.Collections.Generic;

                              public sealed class C
                              {
                                  public List<int> M()
                                  {
                                      var values = {|SST1194:new List<int>()|};
                                      values.Add(1);
                                      return values;
                                  }
                              }
                              """;
        const string FixedSource = """
                                   using System.Collections.Generic;

                                   public sealed class C
                                   {
                                       public List<int> M()
                                       {
                                           var values = new List<int>() { 1 };
                                           return values;
                                       }
                                   }
                                   """;
        await VerifyLanguageStyle.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies an assignment whose value reads the new local is left alone, because an initializer cannot name it.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MemberAssignmentReadingTheNewLocalIsCleanAsync()
    {
        const string Source = """
                              using System;

                              public sealed class SerialHandle
                              {
                                  public IDisposable Current { get; set; }

                                  public object Owner { get; set; }
                              }

                              public sealed class Watcher : IDisposable
                              {
                                  private readonly SerialHandle _handle;

                                  public Watcher(SerialHandle handle) => _handle = handle;

                                  public void Dispose() => _handle.Current = null;
                              }

                              public sealed class C
                              {
                                  public SerialHandle Watch()
                                  {
                                      var handle = new SerialHandle();
                                      handle.Current = new Watcher(handle);
                                      return handle;
                                  }

                                  public SerialHandle OwnItself()
                                  {
                                      var handle = new SerialHandle();
                                      handle.Owner = handle;
                                      return handle;
                                  }
                              }
                              """;
        await VerifyLanguageStyle.VerifyAnalyzerAsync(Source);
    }

    /// <summary>Verifies an assignment whose lambda captures the new local is left alone, because an initializer cannot name it.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MemberAssignmentCapturingTheNewLocalIsCleanAsync()
    {
        const string Source = """
                              using System;

                              public sealed class Timer
                              {
                                  public Action Elapsed { get; set; }

                                  public void Stop()
                                  {
                                  }
                              }

                              public sealed class C
                              {
                                  public Timer StartOneShot()
                                  {
                                      var timer = new Timer();
                                      timer.Elapsed = () => timer.Stop();
                                      return timer;
                                  }
                              }
                              """;
        await VerifyLanguageStyle.VerifyAnalyzerAsync(Source);
    }

    /// <summary>Verifies an added item that reads the new local is left alone, because an initializer cannot name it.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AddedItemReadingTheNewLocalIsCleanAsync()
    {
        const string Source = """
                              using System.Collections.Generic;

                              public sealed class Node
                              {
                                  public Node(List<Node> siblings) => Siblings = siblings;

                                  public List<Node> Siblings { get; }
                              }

                              public sealed class C
                              {
                                  public List<Node> BuildRing()
                                  {
                                      var nodes = new List<Node>();
                                      nodes.Add(new Node(nodes));
                                      return nodes;
                                  }
                              }
                              """;
        await VerifyLanguageStyle.VerifyAnalyzerAsync(Source);
    }

    /// <summary>Verifies null-coalescing conditional expressions are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NullCoalescingCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public string M(string value, string fallback) => {|SST1195:value == null ? fallback : value|};
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public string M(string value, string fallback) => value ?? fallback;
                                   }
                                   """;
        await VerifyLanguageStyle.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies null-propagation conditional expressions are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NullPropagationCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                                  public string Name { get; set; } = "";
                              }

                              public sealed class C
                              {
                                  public string M(Person person) => {|SST1196:person == null ? null : person.Name|};
                              }
                              """;
        const string FixedSource = """
                                   public sealed class Person
                                   {
                                       public string Name { get; set; } = "";
                                   }

                                   public sealed class C
                                   {
                                       public string M(Person person) => person?.Name;
                                   }
                                   """;
        await VerifyLanguageStyle.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies adjacent return statements are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConditionalReturnCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public int M(bool flag)
                                  {
                                      {|SST1197:if|} (flag)
                                      {
                                          return 1;
                                      }

                                      return 2;
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public int M(bool flag)
                                       {
                                           return flag ? 1 : 2;
                                       }
                                   }
                                   """;
        await VerifyLanguageStyle.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies a collapsed return too wide for one line wraps at its branch operators.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConditionalReturnTooWideForOneLineIsWrappedAsync()
    {
        const string Config = """
            root = true
            [*.cs]
            stylesharp.max_line_length = 60

            """;
        var test = new VerifyLanguageStyle.Test
        {
            TestCode = """
                       public sealed class C
                       {
                           private const int FirstAlternative = 1;
                           private const int SecondAlternative = 2;

                           public int M(bool conditionThatIsRatherLong)
                           {
                               {|SST1197:if|} (conditionThatIsRatherLong)
                               {
                                   return FirstAlternative;
                               }

                               return SecondAlternative;
                           }
                       }
                       """,
            FixedCode = """
                        public sealed class C
                        {
                            private const int FirstAlternative = 1;
                            private const int SecondAlternative = 2;

                            public int M(bool conditionThatIsRatherLong)
                            {
                                return conditionThatIsRatherLong
                                    ? FirstAlternative
                                    : SecondAlternative;
                            }
                        }
                        """,
        };
        test.TestState.AnalyzerConfigFiles.Add((EditorConfigPath, Config));
        test.FixedState.AnalyzerConfigFiles.Add((EditorConfigPath, Config));
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies adjacent returns separated by a directive are reported but not collapsed.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    /// <remarks>
    /// The second return carries the <c>#endif</c> as its leading trivia. Folding it into the first takes
    /// the close and leaves the <c>#if</c> open — CS1027 — and the surviving return is one the condition
    /// no longer covers.
    /// </remarks>
    [Test]
    public async Task ConditionalReturnAcrossADirectiveIsNotCollapsedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public int M(bool flag)
                                  {
                                      {|SST1197:if|} (flag)
                                      {
                                          return 1;
                                      }
                              #if LEGACY
                                      return 3;
                              #endif
                                      return 2;
                                  }
                              }
                              """;
        await VerifyLanguageStyle.VerifyCodeFixAsync(Source, Source);
    }

    /// <summary>Verifies adjacent returns are not collapsed when the result would nest conditional expressions.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConditionalReturnWithFollowingConditionalExpressionIsCleanAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public int M(bool first, bool second)
                                  {
                                      if (first)
                                      {
                                          return 1;
                                      }

                                      return second ? 2 : 3;
                                  }
                              }
                              """;
        await VerifyLanguageStyle.VerifyAnalyzerAsync(Source);
    }

    /// <summary>Verifies adjacent returns in extension blocks are not collapsed when a StartWith-style fallback already uses a conditional expression.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConditionalReturnWithFollowingStartWithConditionalExpressionIsCleanAsync()
    {
        const string Source = """
                              using System;

                              public static partial class LinqExtensions
                              {
                                  extension<T>(IObservable<T> source)
                                  {
                                      public IObservable<T> StartWith(params T[] values)
                                      {
                                          ArgumentExceptionHelper.ThrowIfNull(source);
                                          ArgumentExceptionHelper.ThrowIfNull(values);

                                          if (values.Length == 0)
                                          {
                                              return source;
                                          }

                                          return values.Length == 1 ? new PrependSignal<T>(source, values[0]) : new StartWithEnumerableSignal<T>(source, values);
                                      }
                                  }
                              }

                              internal static class ArgumentExceptionHelper
                              {
                                  public static void ThrowIfNull(object value)
                                  {
                                  }
                              }

                              internal sealed class PrependSignal<T> : IObservable<T>
                              {
                                  public PrependSignal(IObservable<T> source, T value)
                                  {
                                  }

                                  public IDisposable Subscribe(IObserver<T> observer) => throw new NotImplementedException();
                              }

                              internal sealed class StartWithEnumerableSignal<T> : IObservable<T>
                              {
                                  public StartWithEnumerableSignal(IObservable<T> source, T[] values)
                                  {
                                  }

                                  public IDisposable Subscribe(IObserver<T> observer) => throw new NotImplementedException();
                              }
                              """;
        await VerifyLanguageStyle.VerifyAnalyzerAsync(Source);
    }

    /// <summary>Verifies adjacent returns are not collapsed when the branch return already uses a conditional expression.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConditionalReturnWithBranchConditionalExpressionIsCleanAsync()
    {
        const string Source = """
                              #nullable enable

                              using System.Collections.Generic;
                              using System.Threading.Tasks;

                              public sealed class C<T>
                              {
                                  private readonly Queue<IObservableAsync<T>> _buffer = new();
                                  private bool _outerCompleted;

                                  public ValueTask AcceptInnerCompletionAsync(Result result)
                                  {
                                      if (result.IsFailure)
                                      {
                                          return FinishAsync(result);
                                      }

                                      IObservableAsync<T>? nextInner;
                                      bool outerCompleted;
                                      lock (_buffer)
                                      {
                                          _ = _buffer.TryDequeue(out _);
                                          _ = _buffer.TryPeek(out nextInner);
                                          outerCompleted = _outerCompleted;
                                      }

                                      if (nextInner is null)
                                      {
                                          return outerCompleted ? FinishAsync(Result.Success) : default;
                                      }

                                      return SubscribeCurrentInnerAsync(nextInner);
                                  }

                                  private ValueTask FinishAsync(Result result) => default;

                                  private ValueTask SubscribeCurrentInnerAsync(IObservableAsync<T> nextInner) => default;
                              }

                              public readonly struct Result
                              {
                                  public bool IsFailure => false;

                                  public static Result Success => default;
                              }

                              public interface IObservableAsync<T>
                              {
                              }
                              """;
        await VerifyLanguageStyle.VerifyAnalyzerAsync(Source);
    }

    /// <summary>Verifies matching if/else assignments are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConditionalAssignmentCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M(bool flag)
                                  {
                                      var value = 0;
                                      {|SST1198:if|} (flag)
                                      {
                                          value = 1;
                                      }
                                      else
                                      {
                                          value = 2;
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M(bool flag)
                                       {
                                           var value = 0;
                                           value = flag ? 1 : 2;
                                       }
                                   }
                                   """;
        await VerifyLanguageStyle.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies a collapsed assignment too wide for one line wraps at its branch operators.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConditionalAssignmentTooWideForOneLineIsWrappedAsync()
    {
        const string Config = """
            root = true
            [*.cs]
            stylesharp.max_line_length = 60

            """;
        var test = new VerifyLanguageStyle.Test
        {
            TestCode = """
                       public sealed class C
                       {
                           private const int FirstAlternative = 1;
                           private const int SecondAlternative = 2;

                           public void M(bool conditionThatIsRatherLong)
                           {
                               var chosenValue = 0;
                               {|SST1198:if|} (conditionThatIsRatherLong)
                               {
                                   chosenValue = FirstAlternative;
                               }
                               else
                               {
                                   chosenValue = SecondAlternative;
                               }
                           }
                       }
                       """,
            FixedCode = """
                        public sealed class C
                        {
                            private const int FirstAlternative = 1;
                            private const int SecondAlternative = 2;

                            public void M(bool conditionThatIsRatherLong)
                            {
                                var chosenValue = 0;
                                chosenValue = conditionThatIsRatherLong
                                    ? FirstAlternative
                                    : SecondAlternative;
                            }
                        }
                        """,
        };
        test.TestState.AnalyzerConfigFiles.Add((EditorConfigPath, Config));
        test.FixedState.AnalyzerConfigFiles.Add((EditorConfigPath, Config));
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies <c>typeof(T).Name</c> is reported when <c>nameof(T)</c> is equivalent.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TypeofNameCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                              }

                              public sealed class C
                              {
                                  public string M() => {|SST1199:typeof(Person).Name|};
                              }
                              """;
        const string FixedSource = """
                                   public sealed class Person
                                   {
                                   }

                                   public sealed class C
                                   {
                                       public string M() => nameof(Person);
                                   }
                                   """;
        await VerifyLanguageStyle.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies types that cannot be a <c>nameof</c> operand are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TypeofNameOnATypeNameofCannotTakeIsCleanAsync()
    {
        const string Source = """
                              using System.Collections.Generic;

                              public sealed class C
                              {
                                  public string Keyword() => typeof(string).Name;

                                  public string Numeric() => typeof(int).Name;

                                  public string Nullable() => typeof(int?).Name;

                                  public string Array() => typeof(int[]).Name;

                                  public string Tuple() => typeof((int First, int Second)).Name;

                                  public string Generic() => typeof(List<int>).Name;
                              }
                              """;
        await VerifyLanguageStyle.VerifyAnalyzerAsync(Source);
    }

    /// <summary>Verifies a qualified type name is still reported, since <c>nameof</c> accepts it.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TypeofNameOnAQualifiedNameIsReportedAsync()
    {
        const string Source = """
                              public sealed class Widget
                              {
                              }

                              public sealed class C
                              {
                                  public string Qualified() => {|SST1199:typeof(global::Widget).Name|};

                                  public string Plain() => {|SST1199:typeof(Widget).Name|};
                              }
                              """;
        await VerifyLanguageStyle.VerifyAnalyzerAsync(Source);
    }

    /// <summary>Verifies <c>typeof(T).Name</c> on a type parameter is left alone, since <c>nameof(T)</c> says something else.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TypeofNameOnTypeParameterIsCleanAsync()
    {
        const string Source = """
                              public sealed class C<T>
                              {
                                  public string TypeName() => typeof(T).Name;

                                  public string MethodTypeName<TValue>() => typeof(TValue).Name;
                              }
                              """;
        await VerifyLanguageStyle.VerifyAnalyzerAsync(Source);
    }

    /// <summary>Verifies risky or already-modern shapes are clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonCandidatesAreCleanAsync()
    {
        const string Source = """
                              using System.Collections.Generic;

                              public sealed class Person
                              {
                                  public Person(string name)
                                  {
                                      Name = name;
                                  }

                                  public string Name { get; set; }
                              }

                              public sealed class C
                              {
                                  private readonly string _text = "";
                                  private readonly Person _field = new Person("Ada");

                                  public Person Property { get; } = new Person("Ada");

                                  public void ObjectWithConstructorArgument()
                                  {
                                      var person = new Person("Ada");
                                  }

                                  public string PropertyReceiver(Person fallback) => Property == null ? fallback.Name : Property.Name;

                                  public string FieldCoalesce(string fallback) => _text == null ? fallback : _text;

                                  public string FieldReceiver(Person fallback) => _field == null ? fallback.Name : _field.Name;

                                  public string GenericName() => typeof(List<int>).Name;
                              }
                              """;
        await VerifyLanguageStyle.VerifyAnalyzerAsync(Source);
    }

    /// <summary>Verifies a guard returning a boolean literal is left as two statements.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    /// <remarks>
    /// The conditional it would collapse to is a logical operator written the long way, which is the shape
    /// SST2288 reports.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GuardReturningABooleanLiteralIsCleanAsync() =>
        VerifyLanguageStyle.VerifyAnalyzerAsync(
            """
            public sealed class C
            {
                public bool M(bool first, bool second)
                {
                    if (!first)
                    {
                        return false;
                    }

                    return second;
                }
            }
            """);
}
