// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;

using VerifyModernSyntaxReadability = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.ModernSyntaxReadabilityAnalyzer,
    StyleSharp.Analyzers.ModernSyntaxReadabilityCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Unit tests for modern readability rules that mirror selected IDE language rules (SST2212-SST2217).</summary>
public class ModernSyntaxReadabilityAnalyzerUnitTest
{
    /// <summary>Checks unshadowed type names and escaped discard identifiers can omit the designation.</summary>
    /// <param name="type">The type pattern spelling.</param>
    /// <param name="designation">The discarded identifier spelling.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("A", "_")]
    [Arguments("global::A", "_")]
    [Arguments("int", "@_")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task UnshadowedDiscardPatternsAreFixedAsync(string type, string designation) =>
        CreateNet80Test(
            $"class A {{ }} class C {{ bool M(object value) => value is {{|SST2213:{type} {designation}|}}; }}",
            $"class A {{ }} class C {{ bool M(object value) => value is {type}; }}").RunAsync(CancellationToken.None);

    /// <summary>Checks early syntax and semantic exits leave unrelated readability shapes alone.</summary>
    /// <param name="member">The member containing the near miss.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("void M() { return; }")]
    [Arguments("bool M(object value) => value is int number;")]
    [Arguments("bool M(object value) => value is @var _;")]
    [Arguments("object M() => System.Text.Encoding.UTF8.GetBytes(\"x\");")]
    [Arguments("byte[] M(string value) => System.Text.Encoding.UTF8.GetBytes(value);")]
    [Arguments("byte[] M() => System.Text.Encoding.Unicode.GetBytes(\"x\");")]
    [Arguments("string M() => System.Convert.ToString(42);")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task UnsupportedReadabilityShapesAreSilentAsync(string member) =>
        CreateNet80Test($"class @var {{ }} class C {{ {member} }}").RunAsync(CancellationToken.None);

    /// <summary>Checks a <c>var</c> pattern keeps its discard, because <c>value is var</c> is not valid C#.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task VarPatternDiscardIsSilentAsync() =>
        CreateNet80Test("class C { bool M(object value) => value is var _; }").RunAsync(CancellationToken.None);

    /// <summary>Checks syntax parsed below each feature's introducing version is left alone.</summary>
    /// <param name="version">The language version selected for analysis.</param>
    /// <param name="member">The candidate member body.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(LanguageVersion.CSharp6, "bool M(object value) => value is int _;")]
    [Arguments(LanguageVersion.CSharp7, "int M(object value) { switch (value) { case int _: return 1; default: return 0; } }")]
    [Arguments(LanguageVersion.CSharp8, "int M(object value) => value switch { int _ => 1, _ => 0 };")]
    [Arguments(LanguageVersion.CSharp6, "void M() { var left = 1; var right = 2; var temp = left; left = right; right = temp; }")]
    [Arguments(LanguageVersion.CSharp10, "byte[] M() => System.Text.Encoding.UTF8.GetBytes(\"x\");")]
    public Task ReadabilityRequiresTheIntroducingLanguageVersionAsync(LanguageVersion version, string member)
    {
        var test = new VerifyModernSyntaxReadability.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, CompilerDiagnostics = CompilerDiagnostics.None, TestCode = $"class C {{ {member} }}" };
        test.SolutionTransforms.Add((solution, projectId) => solution.WithProjectParseOptions(projectId, new CSharpParseOptions(version)));
        return test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies the UTF-8 literal needs span support even when its result is an array.</summary>
    /// <param name="cancellationToken">The test cancellation token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Utf8ArrayReplacementRequiresASpanReferenceAsync(CancellationToken cancellationToken)
    {
        var test = new VerifyModernSyntaxReadability.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.NetStandard20,
            TestCode = """class C { byte[] Encode() => System.Text.Encoding.UTF8.GetBytes("GET"); }""",
        };
        test.SolutionTransforms.Add(static (solution, projectId) =>
            solution.WithProjectParseOptions(projectId, new CSharpParseOptions(LanguageVersion.CSharp11)));
        await test.RunAsync(cancellationToken);
    }

    /// <summary>Checks ReadOnlySpan lookalikes without an accessible parameterless instance ToArray method block array UTF-8 replacements.</summary>
    /// <param name="members">The source-defined ReadOnlySpan members.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("public int ToArray;")]
    [Arguments("public static T[] ToArray() => null;")]
    [Arguments("public U[] ToArray<U>() => null;")]
    [Arguments("public T[] ToArray(int count) => null;")]
    [Arguments("public int ToArray() => 0;")]
    [Arguments("public int[] ToArray() => null;")]
    [Arguments("private T[] ToArray() => null;")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task Utf8ArrayReplacementRequiresMatchingSpanToArrayMethodAsync(string members)
    {
        var test = new VerifyModernSyntaxReadability.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.NetStandard20,
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = $$"""
                namespace System
                {
                    public readonly ref struct ReadOnlySpan<T>
                    {
                        {{members}}
                    }
                }

                class C
                {
                    byte[] Encode() => System.Text.Encoding.UTF8.GetBytes("GET");
                }
                """,
        };
        test.SolutionTransforms.Add(static (solution, projectId) =>
            solution.WithProjectParseOptions(projectId, new CSharpParseOptions(LanguageVersion.CSharp11)));
        return test.RunAsync(CancellationToken.None);
    }

    /// <summary>Checks a return statement inside GetHashCode is rewritten like an expression body.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task HashReturnStatementIsFixedAsync() =>
        CreateNet80Test(
            "class C { int a, b; public override int GetHashCode() { return {|SST2217:(a.GetHashCode() * 31) ^ b.GetHashCode()|}; } }",
            "class C { int a, b; public override int GetHashCode() { return System.HashCode.Combine(a, b); } }").RunAsync(CancellationToken.None);

    /// <summary>Checks HashCode lookalikes must expose a static Combine method with a supported arity.</summary>
    /// <param name="members">The source-defined HashCode members.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("public static int Combine;")]
    [Arguments("public int Combine(int a, int b) => 0;")]
    [Arguments("public static int Combine(int a) => 0;")]
    [Arguments("public static int Combine(int a, int b, int c, int d, int e, int f, int g, int h, int i) => 0;")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task HashCombineRequiresAStaticSupportedOverloadAsync(string members) =>
        new VerifyModernSyntaxReadability.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.NetStandard20,
            TestCode = $$"""
                namespace System { public class HashCode { {{members}} } }
                class C { int a, b; public override int GetHashCode() => (a.GetHashCode() * 31) ^ b.GetHashCode(); }
                """,
        }.RunAsync(CancellationToken.None);

    /// <summary>Verifies UTF-8 encoding calls over literals are replaced with UTF-8 string literals.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Utf8EncodingLiteralCandidatesAreFixedAsync()
    {
        const string Source = """
                              using System;

                              public sealed class C
                              {
                                  public ReadOnlySpan<byte> Header() => {|SST2212:System.Text.Encoding.UTF8.GetBytes("GET")|};

                                  public byte[] Copy() => {|SST2212:System.Text.Encoding.UTF8.GetBytes("POST")|};
                              }
                              """;
        const string FixedSource = """
                                   using System;

                                   public sealed class C
                                   {
                                       public ReadOnlySpan<byte> Header() => "GET"u8;

                                       public byte[] Copy() => "POST"u8.ToArray();
                                   }
                                   """;
        var test = CreateNet80Test(Source, FixedSource);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies byte array literals are not treated as explicit UTF-8 text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ByteArrayTextIsNotUtf8LiteralCandidateAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public byte[] Header() => new byte[] { 71, 69, 84 };
                              }
                              """;
        var test = CreateNet80Test(Source);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies arbitrary control-byte arrays are not treated as readable UTF-8 text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ControlByteArrayIsNotUtf8TextAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public byte[] Data() => new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
                              }
                              """;
        var test = CreateNet80Test(Source);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a discard designation on a type pattern is removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnnecessaryDiscardPatternIsFixedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public bool M(object value) => value is {|SST2213:int _|};
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public bool M(object value) => value is int;
                                   }
                                   """;
        var test = CreateNet80Test(Source, FixedSource);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a discard is kept when a member shadows the pattern's type name (issue 58).</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DiscardIsKeptWhenAMemberShadowsTheTypeNameAsync()
    {
        const string Source = """
                              public sealed class A
                              {
                              }

                              public sealed class B
                              {
                              }

                              public static class C
                              {
                                  public const A A = null;

                                  public static B B { get; set; }

                                  public static (bool, bool) M(object o) => (o is not A _, o is not B _);
                              }
                              """;
        var test = CreateNet80Test(Source, Source);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies tuple element locals can be declared directly with deconstruction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TupleElementLocalDeclarationsAreFixedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public string M()
                                  {
                                      {|SST2214:var pair = GetPair();|}
                                      var name = pair.Name;
                                      var age = pair.Age;
                                      return name + age;
                                  }

                                  private static (string Name, int Age) GetPair() => ("Ada", 36);
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public string M()
                                       {
                                           var (name, age) = GetPair();
                                           return name + age;
                                       }

                                       private static (string Name, int Age) GetPair() => ("Ada", 36);
                                   }
                                   """;
        var test = CreateNet80Test(Source, FixedSource);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a three-statement local swap is rewritten as tuple assignment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemporaryLocalSwapIsFixedAsync()
    {
        const string Source = """
                              public sealed class C
                              {
                                  public void M()
                                  {
                                      var left = 1;
                                      var right = 2;
                                      {|SST2215:var temp = left;|}
                                      left = right;
                                      right = temp;
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public sealed class C
                                   {
                                       public void M()
                                       {
                                           var left = 1;
                                           var right = 2;
                                           (left, right) = (right, left);
                                       }
                                   }
                                   """;
        var test = CreateNet80Test(Source, FixedSource);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies ref-like values are not valid tuple swap elements.</summary>
    /// <param name="type">A built-in or custom ref-like type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("System.Span<int>")]
    [Arguments("Buffer")]
    public async Task RefLikeSwapDoesNotUseTupleAsync(string type)
    {
        var test = CreateNet80Test($$"""
            public ref struct Buffer { }

            public static class C
            {
                public static void Swap({{type}} left, {{type}} right)
                {
                    var temp = left;
                    left = right;
                    right = temp;
                }
            }
            """);
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies tuple assignment is not suggested without a matching runtime tuple type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SwapWithoutValueTupleIsCleanAsync()
    {
        const string Source = "class C { void Swap(int left, int right) { var temp = left; left = right; right = temp; } }";
        var test = new VerifyModernSyntaxReadability.Test { ReferenceAssemblies = AnalyzerFrameworks.Net462, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies repeated tuple element names are omitted when the compiler can infer them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InferredTupleElementNamesAreFixedAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                                  public int Age { get; set; }
                              }

                              public sealed class C
                              {
                                  public (string name, int Age) M(Person person, string name) => ({|SST2216:name: name|}, {|SST2216:Age: person.Age|});
                              }
                              """;
        const string FixedSource = """
                                   public sealed class Person
                                   {
                                       public int Age { get; set; }
                                   }

                                   public sealed class C
                                   {
                                       public (string name, int Age) M(Person person, string name) => (name, person.Age);
                                   }
                                   """;
        var test = CreateNet80Test(Source, FixedSource);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a simple multiplier hash expression is replaced with <see cref="HashCode.Combine{T1, T2}(T1, T2)"/>.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HashCodeCombineCandidateIsFixedAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                                  public int Id { get; set; }
                                  public int Age { get; set; }

                                  public override int GetHashCode() => {|SST2217:(Id.GetHashCode() * 397) ^ Age.GetHashCode()|};
                              }
                              """;
        const string FixedSource = """
                                   public sealed class Person
                                   {
                                       public int Id { get; set; }
                                       public int Age { get; set; }

                                       public override int GetHashCode() => System.HashCode.Combine(Id, Age);
                                   }
                                   """;
        var test = CreateNet80Test(Source, FixedSource);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies guarded semantic and version-specific shapes stay clean.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RiskyShapesAreCleanAsync()
    {
        const string Source = """
                              using System;

                              public sealed class Person
                              {
                                  public int Age { get; set; }
                              }

                              public sealed class C
                              {
                                  private int _left;
                                  private int _right;

                                  public byte[] RuntimeEncoding(string value) => System.Text.Encoding.UTF8.GetBytes(value);

                                  public bool VarDiscard(object value) => value is var _;

                                  public string TupleUsedLater()
                                  {
                                      var pair = ("Ada", 36);
                                      var name = pair.Item1;
                                      var age = pair.Item2;
                                      return pair.Item1 + name + age;
                                  }

                                  public void PropertySwap()
                                  {
                                      var temp = _left;
                                      _left = _right;
                                      _right = temp;
                                  }

                                  public (int Years, int other) ExplicitTupleName(Person person) => (Years: person.Age, other: 1);

                                  public int NotHashCode() => (_left.GetHashCode() * 397) ^ _right.GetHashCode();
                              }

                              public sealed class ReferenceHash
                              {
                                  public string Name { get; set; } = "";

                                  public int Age { get; set; }

                                  public override int GetHashCode() => (Name.GetHashCode() * 397) ^ Age.GetHashCode();
                              }
                              """;
        var test = CreateNet80Test(Source);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies hash-code suggestions are not reported when <see cref="HashCode"/> is unavailable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HashCodeCombineRequiresRuntimeTypeAsync()
    {
        const string Source = """
                              public sealed class Person
                              {
                                  public int Id { get; set; }
                                  public int Age { get; set; }

                                  public override int GetHashCode() => (Id.GetHashCode() * 397) ^ Age.GetHashCode();
                              }
                              """;
        var test = new VerifyModernSyntaxReadability.Test { ReferenceAssemblies = ReferenceAssemblies.NetStandard.NetStandard20, TestCode = Source };
        AddModernParseOptions(test);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies inferred tuple element names are not suggested on C# 7.0, before the C# 7.1 inference feature.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InferredTupleElementNamesAreSilentOnCSharp7Async()
    {
        const string Source = """
                              public sealed class Person
                              {
                                  public int Age { get; set; }
                              }

                              public sealed class C
                              {
                                  public (string name, int Age) M(Person person, string name) => (name: name, Age: person.Age);
                              }
                              """;
        var test = new VerifyModernSyntaxReadability.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source };
        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.CSharp7));
        });

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Creates a modern C# verification test using the .NET 8 reference pack.</summary>
    /// <param name="source">The source to analyze.</param>
    /// <param name="fixedSource">The optional fixed source.</param>
    /// <returns>The configured test.</returns>
    private static VerifyModernSyntaxReadability.Test CreateNet80Test(string source, string? fixedSource = null)
    {
        var test = new VerifyModernSyntaxReadability.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = source };

        if (fixedSource is not null)
        {
            test.FixedCode = fixedSource;
        }

        AddModernParseOptions(test);
        return test;
    }

    /// <summary>Ensures feature-gated syntax rules run against a modern C# parse option.</summary>
    /// <param name="test">The test to configure.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void AddModernParseOptions(VerifyModernSyntaxReadability.Test test) =>
        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var projectParseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, projectParseOptions.WithLanguageVersion(LanguageVersion.CSharp12));
        });
}
