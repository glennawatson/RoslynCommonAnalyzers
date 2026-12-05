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

    /// <summary>Runs an analyzer verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
