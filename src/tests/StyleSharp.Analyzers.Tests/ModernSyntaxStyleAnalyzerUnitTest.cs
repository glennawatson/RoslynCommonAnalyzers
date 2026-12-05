// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;

using VerifyModernSyntaxStyle = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.ModernSyntaxStyleAnalyzer,
    StyleSharp.Analyzers.ModernSyntaxStyleCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Unit tests for conservative modern syntax style analysis (SST2202-SST2204).</summary>
public class ModernSyntaxStyleAnalyzerUnitTest
{
    /// <summary>Source passing a creation to a conditional-access call, both directly and through a chain, alongside a plain call.</summary>
    private const string ConditionalAccessSource = """
        public sealed class E
        {
            public E(int value)
            {
            }
        }

        public sealed class Sink
        {
            public void Log(E item)
            {
            }
        }

        public sealed class Inner
        {
            public void Log(E item)
            {
            }
        }

        public sealed class Box
        {
            public Inner Part = new();
        }

        public sealed class C
        {
            public void DirectConditional(Sink sink)
            {
                sink?.Log(new E(1));
            }

            public void ChainedConditional(Box box)
            {
                box?.Part.Log(new E(1));
            }

            public void PlainCall(Sink sink)
            {
                sink.Log(new {|SST2202:E|}(1));
            }
        }
        """;

    /// <summary>The same source once only the plain call's creation has been target-typed.</summary>
    private const string ConditionalAccessFixedSource = """
        public sealed class E
        {
            public E(int value)
            {
            }
        }

        public sealed class Sink
        {
            public void Log(E item)
            {
            }
        }

        public sealed class Inner
        {
            public void Log(E item)
            {
            }
        }

        public sealed class Box
        {
            public Inner Part = new();
        }

        public sealed class C
        {
            public void DirectConditional(Sink sink)
            {
                sink?.Log(new E(1));
            }

            public void ChainedConditional(Box box)
            {
                box?.Part.Log(new E(1));
            }

            public void PlainCall(Sink sink)
            {
                sink.Log(new(1));
            }
        }
        """;

    /// <summary>Verifies assignments retain their declared target and discards stay explicit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task AssignmentTargetsAreRecognizedAsync() =>
        VerifyModernSyntaxStyle.VerifyCodeFixAsync(
            "class C { C field; void M(C value) { value = new {|SST2202:C|}(); this.field = new {|SST2202:C|}(); _ = new C(); } }",
            "class C { C field; void M(C value) { value = new(); this.field = new(); _ = new C(); } }");

    /// <summary>Verifies named arguments before a params array retain their ordinary parameter target.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NamedAndPositionalArgumentsBeforeParamsAreReportedAsync() =>
        VerifyModernSyntaxStyle.VerifyAnalyzerAsync(
            "class C { void Take(int count, C item, params C[] rest) { } void M() { Take(count: 1, item: new {|SST2202:C|}()); Take(1, new {|SST2202:C|}(), new C()); } }");

    /// <summary>Verifies a named argument that fills a params collection retains its explicit creation type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NamedParamsCollectionRemainsExplicitAsync()
    {
        var test = new VerifyModernSyntaxStyle.Test
        {
            ReferenceAssemblies = RoslynCommon.Analyzers.Tests.AnalyzerFrameworks.Net90,
            TestCode = "using System.Collections.Generic; class C { void Take(params List<int> items) { } void M() { Take(items: new List<int>()); } }",
        };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies literal substring bounds and local string receivers support modern indexing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LiteralRangesAndLocalStringIndexesAreReportedAsync()
    {
        var test = new VerifyModernSyntaxStyle.Test
        {
            ReferenceAssemblies = RoslynCommon.Analyzers.Tests.AnalyzerFrameworks.Net80,
            TestCode = "class C { void M(string input) { var text = input; _ = text[{|SST2203:text.Length - 1|}]; _ = {|SST2204:text.Substring|}(1); _ = {|SST2204:text.Substring|}(1, 2); } }",
        };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies that C# 8 alone does not make the target's index and range types available.</summary>
    /// <param name="member">A member using ordinary indexing or slicing.</param>
    /// <param name="cancellationToken">The test cancellation token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("int Last(int[] values) => values[values.Length - 1];")]
    [Arguments("char Last(string value) => value[value.Length - 1];")]
    [Arguments("string Tail(string value, int start) => value.Substring(start);")]
    public async Task IndexAndRangeRequireFrameworkTypesAsync(string member, CancellationToken cancellationToken)
    {
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = AnalyzerFrameworks.NetStandard20, TestCode = $"class C {{ {member} }}" };
        test.SolutionTransforms.Add(static (solution, projectId) =>
            solution.WithProjectParseOptions(projectId, new CSharpParseOptions(LanguageVersion.CSharp8)));
        await test.RunAsync(cancellationToken);
    }

    /// <summary>Verifies repeated object creation types are removed when the target type is explicit.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task TargetTypedNewCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                              }

                              public sealed class C
                              {
                                  public Person M()
                                  {
                                      Person person = new {|SST2202:Person|}();
                                      return person;
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class Person
                                   {
                                   }

                                   public sealed class C
                                   {
                                       public Person M()
                                       {
                                           Person person = new();
                                           return person;
                                       }
                                   }
                                   """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies repeated creation types in property initializers are removed.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task PropertyInitializerCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                              }

                              public sealed class C
                              {
                                  public Person Owner { get; set; } = new {|SST2202:Person|}();

                                  public Person Creator { get; } = new {|SST2202:Person|}();
                              }
                              """;
        const string FixedSource = """
                                   public sealed class Person
                                   {
                                   }

                                   public sealed class C
                                   {
                                       public Person Owner { get; set; } = new();

                                       public Person Creator { get; } = new();
                                   }
                                   """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies property initializers with a wider declared type stay explicit.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task PropertyInitializerWithDifferentTypeIsCleanAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                              }

                              public sealed class C
                              {
                                  public object Owner { get; set; } = new Person();
                              }
                              """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies creating a nullable value type stays explicit, because target-typed new on <c>T?</c> creates <c>T</c>.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task NullableValueTypeCreationIsCleanAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public int? Count() => new int?(5);

                                  public T? Wrap<T>(T value)
                                      where T : struct => new System.Nullable<T>(value);
                              }
                              """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies property initializers stay explicit below C# 9, where target-typed new does not exist.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task PropertyInitializerIsSilentBelowCSharp9Async()
    {
        const string Source = """
                              public sealed class Person
                              {
                              }

                              public sealed class C
                              {
                                  public Person Owner { get; set; } = new Person();
                              }
                              """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source };
        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.CSharp8));
        });

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies length subtraction on an array can use a from-end index.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task IndexFromEndCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public int M(int[] values) => values[{|SST2203:values.Length - 1|}];
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public int M(int[] values) => values[^1];
                                   }
                                   """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies string substring calls can use a range expression.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task SubstringCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public string Tail(string text, int start) => {|SST2204:text.Substring|}(start);

                                  public string Slice(string text, int start, int length) => {|SST2204:text.Substring|}(start, length);
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public string Tail(string text, int start) => text[start..];

                                       public string Slice(string text, int start, int length) => text[start..(start + length)];
                                   }
                                   """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies ambiguous target types and non-local receivers stay clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task NonCandidatesAreCleanAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                              }

                              public sealed class C
                              {
                                  private readonly int[] _values = [1, 2, 3];

                                  public Person Create()
                                  {
                                      var person = new Person();
                                      return person;
                                  }

                                  public int Last() => _values[_values.Length - 1];

                                  public string Slice(string text, int start) => text.Substring(start + 1);
                              }
                              """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies object creations assigned to a discard inside assertion delegates stay explicit.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task DiscardAssignmentAssertionDelegatesAreCleanAsync()
    {
        const string Source = """
                              using System;
                              using System.Threading.Tasks;

                              public static class Assert
                              {
                                  public static Assertion That(Action action) => null!;
                              }

                              public sealed class Assertion
                              {
                                  public Task ThrowsExactly<TException>()
                                      where TException : Exception
                                      => Task.CompletedTask;
                              }

                              public sealed class ByteArrayPart
                              {
                                  public ByteArrayPart(byte[] data, string fileName, string contentType)
                                  {
                                  }
                              }

                              public sealed class C
                              {
                                  public async Task M()
                                  {
                                      await Assert
                                          .That(() => _ = new ByteArrayPart([], null!, "application/pdf"))
                                          .ThrowsExactly<ArgumentNullException>();
                                  }
                              }
                              """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies generated files are not analyzed even when diagnostic reporting is optimized.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task GeneratedFilesStayCleanAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                              }

                              public sealed class C
                              {
                                  public Person M()
                                  {
                                      Person person = new Person();
                                      return person;
                                  }
                              }
                              """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80 };
        test.TestState.Sources.Add(("ModernSyntaxStyleBench.g.cs", Source));

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies repeated creation types in explicitly typed field initializers are removed.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task FieldInitializerCandidateIsFixedAsync()
    {
        const string Source = """
                              using System.Collections.Generic;

                              public sealed class C
                              {
                                  private List<int> _values = new {|SST2202:List<int>|}();
                              }
                              """;
        const string FixedSource = """
                                   using System.Collections.Generic;

                                   public sealed class C
                                   {
                                       private List<int> _values = new();
                                   }
                                   """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies returned creations whose type matches an explicit return type are removed.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task ReturnStatementCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                              }

                              public sealed class C
                              {
                                  public Person FromReturn()
                                  {
                                      return new {|SST2202:Person|}();
                                  }

                                  public Person FromGetter
                                  {
                                      get
                                      {
                                          return new {|SST2202:Person|}();
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class Person
                                   {
                                   }

                                   public sealed class C
                                   {
                                       public Person FromReturn()
                                       {
                                           return new();
                                       }

                                       public Person FromGetter
                                       {
                                           get
                                           {
                                               return new();
                                           }
                                       }
                                   }
                                   """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies expression-bodied members whose type matches the return type are removed.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task ExpressionBodiedReturnCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                              }

                              public sealed class C
                              {
                                  public Person ArrowMethod() => new {|SST2202:Person|}();

                                  public Person ArrowProperty => new {|SST2202:Person|}();

                                  public Person AccessorArrow
                                  {
                                      get => new {|SST2202:Person|}();
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class Person
                                   {
                                   }

                                   public sealed class C
                                   {
                                       public Person ArrowMethod() => new();

                                       public Person ArrowProperty => new();

                                       public Person AccessorArrow
                                       {
                                           get => new();
                                       }
                                   }
                                   """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies creations returned from a local function match the same explicit-target rule.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task LocalFunctionReturnCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                              }

                              public sealed class C
                              {
                                  public Person FromBlock()
                                  {
                                      Person Local()
                                      {
                                          return new {|SST2202:Person|}();
                                      }

                                      return Local();
                                  }

                                  public Person FromArrow()
                                  {
                                      Person Local() => new {|SST2202:Person|}();
                                      return Local();
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class Person
                                   {
                                   }

                                   public sealed class C
                                   {
                                       public Person FromBlock()
                                       {
                                           Person Local()
                                           {
                                               return new();
                                           }

                                           return Local();
                                       }

                                       public Person FromArrow()
                                       {
                                           Person Local() => new();
                                           return Local();
                                       }
                                   }
                                   """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies creations passed to a parameter of the same type use target-typed new.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task ArgumentCandidateIsFixedAsync()
    {
        const string Source = """
                              using System.Collections.Generic;

                              public sealed class C
                              {
                                  public void Consume(List<int> items)
                                  {
                                  }

                                  public void CallSimple()
                                  {
                                      Consume(new {|SST2202:List<int>|}());
                                  }

                                  public void CallWithInitializer()
                                  {
                                      Consume(new {|SST2202:List<int>|}() { 1, 2 });
                                  }
                              }
                              """;
        const string FixedSource = """
                                   using System.Collections.Generic;

                                   public sealed class C
                                   {
                                       public void Consume(List<int> items)
                                       {
                                       }

                                       public void CallSimple()
                                       {
                                           Consume(new());
                                       }

                                       public void CallWithInitializer()
                                       {
                                           Consume(new() { 1, 2 });
                                       }
                                   }
                                   """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a creation argument to a conditional-access call stays explicit and never crashes the speculative rebind.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task ConditionalAccessArgumentStaysExplicitAsync()
    {
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = ConditionalAccessSource, FixedCode = ConditionalAccessFixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies the outer creation is fixed while a constructor-argument creation stays explicit.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorArgumentStaysExplicitWhileOuterIsFixedAsync()
    {
        const string Source = """
                              using System.Collections.Generic;

                              public sealed class Box
                              {
                                  public Box(List<int> items)
                                  {
                                  }
                              }

                              public sealed class C
                              {
                                  public Box Make() => new {|SST2202:Box|}(new List<int>());
                              }
                              """;
        const string FixedSource = """
                                   using System.Collections.Generic;

                                   public sealed class Box
                                   {
                                       public Box(List<int> items)
                                       {
                                       }
                                   }

                                   public sealed class C
                                   {
                                       public Box Make() => new(new List<int>());
                                   }
                                   """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a creation passed to a wider parameter type stays explicit.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task ArgumentToDifferentParameterTypeIsCleanAsync()
    {
        const string Source = """
                              using System.Collections.Generic;

                              public sealed class C
                              {
                                  public void Consume(IEnumerable<int> items)
                                  {
                                  }

                                  public void Call()
                                  {
                                      Consume(new List<int>());
                                  }
                              }
                              """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a creation whose target-typed form would be ambiguous across overloads stays explicit.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task ArgumentToOverloadedMethodIsCleanAsync()
    {
        const string Source = """
                              using System.Collections.Generic;

                              public sealed class C
                              {
                                  public void Overloaded(List<int> items)
                                  {
                                  }

                                  public void Overloaded(HashSet<int> items)
                                  {
                                  }

                                  public void Call()
                                  {
                                      Overloaded(new List<int>());
                                  }
                              }
                              """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies inferred and statement-shaped targets, which carry no explicit type, stay explicit.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task InferredAndStatementTargetsAreCleanAsync()
    {
        const string Source = """
                              using System;

                              public sealed class Person
                              {
                              }

                              public sealed class C
                              {
                                  public Person VarTarget()
                                  {
                                      var person = new Person();
                                      return person;
                                  }

                                  public Func<Person> ExpressionLambda() => () => new Person();

                                  public Func<Person> BlockLambda() => () =>
                                  {
                                      return new Person();
                                  };

                                  public void VoidArrow() => new Person();

                                  public Person WriteOnly
                                  {
                                      set => new Person();
                                  }

                                  public void VoidLocalFunctionHost()
                                  {
                                      void Local() => new Person();
                                      Local();
                                  }
                              }
                              """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies an argument that fills a parameter array keeps its explicit creation type.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// The parameter's declared type is the array, so target-typed <c>new</c> there asks for an element the
    /// target cannot supply. Overload resolution still lands on the same method, so the parameter position is
    /// what tells the two apart.
    /// </remarks>
    [Test]
    public async Task ArgumentFillingAParameterArrayIsCleanAsync()
    {
        const string Source = """
                              public sealed class Item
                              {
                                  public Item(int value)
                                  {
                                  }
                              }

                              public static class Sink
                              {
                                  public static void Take(params Item[] items)
                                  {
                                  }
                              }

                              public sealed class C
                              {
                                  public void M() => Sink.Take(new Item(1));
                              }
                              """;
        var test = new VerifyModernSyntaxStyle.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source };

        await test.RunAsync(CancellationToken.None);
    }
}
