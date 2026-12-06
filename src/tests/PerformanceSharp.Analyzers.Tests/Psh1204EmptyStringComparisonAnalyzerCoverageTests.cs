// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1204EmptyStringComparisonAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the expression-tree check in <see cref="Psh1204EmptyStringComparisonAnalyzer"/>.</summary>
public class Psh1204EmptyStringComparisonAnalyzerCoverageTests
{
    /// <summary>Verifies a comparison inside an ordinary delegate lambda is reported, and one inside an expression tree is not.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OnlyExpressionTreeLambdasAreSkippedAsync() =>
        VerifyAsync(
            """
            using System;
            using System.Linq.Expressions;

            public class C
            {
                public Func<string, bool> Delegate = s => s {|PSH1204:==|} "";

                public Expression<Func<string, bool>> Tree = s => s == "";

                public Func<Func<string, bool>> Nested() => () => t => t {|PSH1204:!=|} "";

                public bool Plain(string s) => s {|PSH1204:==|} "";
            }
            """);

    /// <summary>Verifies a comparison in an assembly attribute, which has no enclosing member, is still reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ComparisonInAssemblyAttributeIsReportedAsync()
    {
        const string Source = """[assembly: System.Reflection.AssemblyDescription(typeof(object).Name {|PSH1204:==|} "" ? "a" : "b")]""";
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies only a comparison bound to string's own operator counts as string equality.</summary>
    /// <param name="comparison">The comparison expression.</param>
    /// <param name="expected">Whether it binds to string's operator.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("text == other", true)]
    [Arguments("box == box", false)]
    [Arguments("missing == text", false)]
    public async Task OnlyStringOperatorCountsAsStringEqualityAsync(string comparison, bool expected)
    {
        var source = $$"""
                       public class Box
                       {
                           public static bool operator ==(Box left, Box right) => true;

                           public static bool operator !=(Box left, Box right) => false;

                           public override bool Equals(object obj) => true;

                           public override int GetHashCode() => 0;
                       }

                       public class C
                       {
                           public bool M(string text, string other, Box box) => {{comparison}};
                       }
                       """;
        var tree = Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText(source);
        var compilation = Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create("Operators", [tree], RuntimeMetadataReferences.Platform);
        var root = await tree.GetRootAsync(CancellationToken.None);
        var binary = root.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.BinaryExpressionSyntax>().Last();

        var result = Psh1204EmptyStringComparisonAnalyzer.IsStringEqualityOperator(compilation.GetSemanticModel(tree), binary, CancellationToken.None);

        await Assert.That(result).IsEqualTo(expected);
    }

    /// <summary>Runs an analyzer verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
