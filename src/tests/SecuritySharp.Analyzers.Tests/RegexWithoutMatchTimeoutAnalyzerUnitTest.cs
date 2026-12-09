// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynCommon.Analyzers.Tests;

using AnalyzeRegex = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.RegexMatchTimeoutAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Unit tests for SES1516 (a regular expression must not run on the backtracking engine with no match timeout).</summary>
public class RegexWithoutMatchTimeoutAnalyzerUnitTest
{
    /// <summary>Cached primitive references for framework-surface tests with minimal regex stubs.</summary>
    private static readonly ImmutableArray<MetadataReference> PrimitiveReferences = [RuntimeMetadataReferences.CoreLibrary];

    /// <summary>Verifies a target-typed <c>new(...)</c> with a built pattern and options but no timeout is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TargetTypedConstructionWithBuiltPatternReportedAsync() =>
        VerifyNet90Async(
            """
            using System;
            using System.Text.RegularExpressions;

            public static class C
            {
                public static Regex Glob(string glob) =>
                    {|SES1516:new|}($"^{Regex.Escape(glob).Replace("\\*", ".*", StringComparison.Ordinal)}$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            }
            """);

    /// <summary>Verifies explicit and qualified constructions with a constant pattern are reported on the constructed type.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExplicitConstructionsReportedAsync() =>
        VerifyNet90Async(
            """
            using System.Text.RegularExpressions;

            public class C
            {
                public Regex Simple() => {|SES1516:new Regex|}("^[a-z]+$");
                public Regex Qualified() => {|SES1516:new System.Text.RegularExpressions.Regex|}(@"\d{4}", RegexOptions.Compiled);
                public Regex Named() => {|SES1516:new Regex|}(options: RegexOptions.IgnoreCase, pattern: "abc");
                public Regex Dynamic(string pattern) => {|SES1516:new Regex|}(pattern);
            }
            """);

    /// <summary>Verifies every guarded static method reports its name when no timeout is passed.</summary>
    /// <param name="call">The static call, with the reported name marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("Regex.{|SES1516:IsMatch|}(input, \"a+\")")]
    [Arguments("Regex.{|SES1516:Match|}(input, \"a+\", RegexOptions.IgnoreCase)")]
    [Arguments("Regex.{|SES1516:Matches|}(input, \"a+\")")]
    [Arguments("Regex.{|SES1516:Replace|}(input, \"a+\", \"b\")")]
    [Arguments("Regex.{|SES1516:Replace|}(input, \"a+\", static m => m.Value)")]
    [Arguments("Regex.{|SES1516:Split|}(input, \"a+\")")]
    [Arguments("Regex.{|SES1516:Count|}(input, \"a+\")")]
    [Arguments("Regex.{|SES1516:EnumerateMatches|}(input, \"a+\").MoveNext()")]
    [Arguments("Regex.{|SES1516:EnumerateSplits|}(input, \"a+\").MoveNext()")]
    [Arguments("Regex.{|SES1516:IsMatch|}(pattern: \"a+\", input: input)")]
    public Task StaticMethodsWithoutTimeoutReportedAsync(string call) =>
        VerifyNet90Async(
            $$"""
              using System.Text.RegularExpressions;

              public class C
              {
                  public object M(string input) => {{call}};
              }
              """);

    /// <summary>Verifies a <c>[GeneratedRegex]</c> with no <c>matchTimeoutMilliseconds</c> is reported on the attribute name.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedRegexWithoutTimeoutReportedAsync() =>
        VerifyNet90Async(
            """
            using System.Text.RegularExpressions;

            public class C
            {
                [{|SES1516:GeneratedRegex|}("^[a-z]+$")]
                public Regex Letters() => null!;

                [{|SES1516:GeneratedRegexAttribute|}("^[a-z]+$", RegexOptions.IgnoreCase, "en-US")]
                public Regex Cultured() => null!;

                [GeneratedRegex("^[a-z]+$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
                public Regex Timed() => null!;

                [GeneratedRegex("^[a-z]+$", RegexOptions.NonBacktracking)]
                public Regex Linear() => null!;
            }
            """);

    /// <summary>Verifies a supplied timeout keeps constructors and static calls clean, whatever its value.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SuppliedTimeoutIsCleanAsync() =>
        VerifyNet90Async(
            """
            using System;
            using System.Text.RegularExpressions;

            public class C
            {
                public Regex Constructed() => new Regex("a+", RegexOptions.None, TimeSpan.FromSeconds(1));
                public Regex TargetTyped() => new("a+", RegexOptions.None, TimeSpan.FromSeconds(1));
                public bool Static(string input) => Regex.IsMatch(input, "a+", RegexOptions.None, TimeSpan.FromMilliseconds(250));
                public string Replace(string input) => Regex.Replace(input, "a+", "b", RegexOptions.None, Regex.InfiniteMatchTimeout);
            }
            """);

    /// <summary>Verifies the non-backtracking engine and options that cannot be proven are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonBacktrackingAndUnknownOptionsAreCleanAsync() =>
        VerifyNet90Async(
            """
            using System.Text.RegularExpressions;

            public class C
            {
                public Regex Linear() => new Regex("a+", RegexOptions.NonBacktracking);
                public Regex Combined() => new("a+", RegexOptions.IgnoreCase | RegexOptions.NonBacktracking);
                public bool Static(string input) => Regex.IsMatch(input, "a+", RegexOptions.NonBacktracking);
                public Regex Unknown(RegexOptions options) => new Regex("a+", options);
            }
            """);

    /// <summary>Verifies a backtracking-prone constant pattern gets SES1509 alone, never SES1516 as well.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BacktrackingPronePatternReportsOnlySes1509Async() =>
        VerifyNet90Async(
            """
            using System.Text.RegularExpressions;

            public class C
            {
                public Regex Constructed() => new Regex({|SES1509:"(a+)+"|});
                public Regex TargetTyped() => new({|SES1509:"(a|aa)+"|});
                public bool Static(string input) => Regex.IsMatch(input, {|SES1509:"(.*)*"|});
                public int Enumerated(string input) => Regex.EnumerateMatches(input, {|SES1509:"(a+)+"|}).MoveNext() ? 1 : 0;

                [GeneratedRegex({|SES1509:"([a-z]+)*"|})]
                public Regex Generated() => null!;
            }
            """);

    /// <summary>Verifies instance calls, unrelated types, and other target-typed constructions are clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnrelatedShapesAreCleanAsync() =>
        VerifyNet90Async(
            """
            using System;
            using System.Collections.Generic;
            using System.Text;
            using System.Text.RegularExpressions;

            public class C
            {
                private static readonly Regex Cached = new("a+", RegexOptions.None, TimeSpan.FromSeconds(1));

                public bool Instance(string input) => Cached.IsMatch(input);
                public string Escaped(string input) => Regex.Escape(input);
                public StringBuilder Builder() => new("text");
                public List<int> Numbers() => new(4);
                public KeyValuePair<string, string> Pair() => new("a", "b");
                public static bool IsMatch(string input, string pattern) => input == pattern;
                public bool Local(string input) => C.IsMatch(input, "a+");
            }
            """);

    /// <summary>Verifies target-typed creations are still reported through aliases, nullable, qualified, and arrow targets.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TargetTypedRegexThroughWrittenTypesReportedAsync() =>
        VerifyNet90Async(
            """
            #nullable enable
            using System.Text.RegularExpressions;
            using Pattern = System.Text.RegularExpressions.Regex;
            using Rx = System.Text.RegularExpressions;

            public class C
            {
                private readonly Pattern _aliased = {|SES1516:new|}("a+");
                private readonly Regex? _nullable = {|SES1516:new|}("a+");
                private readonly System.Text.RegularExpressions.Regex _qualified = {|SES1516:new|}("a+");
                private readonly global::System.Text.RegularExpressions.Regex _global = {|SES1516:new|}("a+");
                private readonly Rx::Regex _aliasQualified = {|SES1516:new|}("a+");

                public Regex Property { get; } = {|SES1516:new|}("a+");
                public Regex Arrow => {|SES1516:new|}("a+", RegexOptions.IgnoreCase);
                public Regex Method() => {|SES1516:new|}("a+");
                public object Argument() => Use({|SES1516:new|}("a+"));
                public Regex this[int index] => {|SES1516:new|}("a+");

                private static object Use(Regex regex) => regex;
            }
            """);

    /// <summary>Verifies target-typed creations whose written type or first argument rules out a regex are clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TargetTypedNonRegexShapesAreCleanAsync() =>
        VerifyNet90Async(
            """
            using System.Collections.Generic;
            using System.Text;

            public class C
            {
                private readonly List<string> _generic = new(4);
                private readonly System.Collections.Generic.List<int> _qualified = new(4);
                private readonly global::System.Text.StringBuilder _global = new("text");
                private readonly string _repeated = new('a', 3);
                private readonly int[] _array = new int[2];
                private readonly global::Box _aliasQualified = new("text");
                private readonly global::Wrapper<string> _aliasQualifiedGeneric = new("text");
                private readonly System.Collections.Generic.List<string> _qualifiedGeneric = new(System.Array.Empty<string>());

                public (int, int) Tuple() => new();
                public StringBuilder Builder() => new("text");
                public object Literal() => Use(new(true));

                private static object Use(Box box) => box;
            }

            public sealed class Box
            {
                public Box(bool value) => Value = value.ToString();

                public Box(string value) => Value = value;

                public string Value { get; }
            }

            public sealed class Wrapper<T>(T value)
            {
                public T Value { get; } = value;
            }
            """);

    /// <summary>Verifies timeouts and the non-backtracking engine written in the arguments are recognised without binding.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task VisiblyBoundedArgumentsAreCleanAsync() =>
        VerifyNet90Async(
            """
            using System.Text.RegularExpressions;

            public class C
            {
                [GeneratedRegex("a+", RegexOptions.None, 1000)]
                public Regex Positional() => null!;

                [GeneratedRegex("a+", RegexOptions.None, 1000, "en-US")]
                public Regex Cultured() => null!;

                [GeneratedRegex("a+", RegexOptions.IgnoreCase | (RegexOptions.NonBacktracking))]
                public Regex Linear() => null!;

                public bool Static(string input) => Regex.IsMatch(input, "a+", RegexOptions.IgnoreCase | RegexOptions.NonBacktracking);
                public bool LeftFlag(string input) => Regex.IsMatch(input, "a+", RegexOptions.NonBacktracking | RegexOptions.IgnoreCase);
                public Regex Constructed() => new Regex("a+", (RegexOptions.NonBacktracking));
            }
            """);

    /// <summary>Verifies the rule works on the .NET Framework, which has the timed overloads too.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NetFrameworkConstructionReportedAsync()
    {
        var test = new AnalyzeRegex.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net472,
            TestCode = """
                       using System.Text.RegularExpressions;

                       public class C
                       {
                           public Regex M() => {|SES1516:new Regex|}("^[a-z]+$");
                           public bool N(string input) => Regex.{|SES1516:IsMatch|}(input, "a+");
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies the rule stays silent when the framework surface has no overload that takes a timeout.</summary>
    /// <param name="declarations">The available regex framework surface.</param>
    /// <param name="use">The candidate expression or attribute.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", "class C { object M() => new Regex(\"a\"); }")]
    [Arguments("", "class C { Regex M() => new(\"a\"); }")]
    [Arguments("public enum RegexOptions { None } public class Regex { public Regex(string pattern) { } }", "class C { object M() => new Regex(\"a\"); }")]
    [Arguments(
        "public enum RegexOptions { None } public class Regex { public Regex(string pattern) { } internal Regex(string pattern, RegexOptions options, System.TimeSpan matchTimeout) { } }",
        "class C { object M() => new Regex(\"a\"); }")]
    [Arguments(
        "public enum RegexOptions { None } public class Regex { public static bool IsMatch(string input, string pattern) => false; "
        + "public bool IsMatch(string input, string pattern, System.TimeSpan matchTimeout) => false; }",
        "class C { bool M() => Regex.IsMatch(\"text\", \"a\"); }")]
    public async Task MissingTimedOverloadIsCleanAsync(string declarations, string use)
    {
        var diagnostics = await GetStubDiagnosticsAsync(declarations, use);
        await TUnit.Assertions.Assert.That(diagnostics).IsEmpty();
    }

    /// <summary>Verifies a stub surface that offers a public timed overload is reported, as a control for the silent cases.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PublicTimedOverloadOnStubReportedAsync()
    {
        var diagnostics = await GetStubDiagnosticsAsync(
            "public enum RegexOptions { None } public class Regex { public Regex(string pattern) { } public Regex(string pattern, RegexOptions options, System.TimeSpan matchTimeout) { } }",
            "class C { object M() => new Regex(\"a\"); }");
        await TUnit.Assertions.Assert.That(diagnostics.Length).IsEqualTo(1);
        await TUnit.Assertions.Assert.That(diagnostics[0].Id).IsEqualTo("SES1516");
    }

    /// <summary>Runs the analyzer over a compilation whose regex surface is the given stub declarations.</summary>
    /// <param name="declarations">The stub declarations placed in <c>System.Text.RegularExpressions</c>.</param>
    /// <param name="use">The code that uses them.</param>
    /// <returns>The analyzer diagnostics.</returns>
    private static async Task<ImmutableArray<Diagnostic>> GetStubDiagnosticsAsync(string declarations, string use)
    {
        var tree = CSharpSyntaxTree.ParseText($"using System.Text.RegularExpressions; namespace System.Text.RegularExpressions {{ {declarations} }} {use}");
        var compilation = CSharpCompilation.Create("RegexSurface", [tree], PrimitiveReferences, new(OutputKind.DynamicallyLinkedLibrary));
        return await compilation.WithAnalyzers([new RegexMatchTimeoutAnalyzer()]).GetAnalyzerDiagnosticsAsync();
    }

    /// <summary>Runs an analyzer-only verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyNet90Async(string source)
    {
        var test = new AnalyzeRegex.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
