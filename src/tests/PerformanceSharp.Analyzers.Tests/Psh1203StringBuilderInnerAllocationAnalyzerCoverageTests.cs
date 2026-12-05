// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1203StringBuilderInnerAllocationAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the inner-call binding checks in <see cref="Psh1203StringBuilderInnerAllocationAnalyzer"/>.</summary>
public class Psh1203StringBuilderInnerAllocationAnalyzerCoverageTests
{
    /// <summary>Verifies the three inner call shapes are reported when they bind to the framework members.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FrameworkInnerCallsAreReportedAsync() =>
        VerifyAsync(
            """
            using System.Text;

            public class C
            {
                public void M(StringBuilder sb, string text, int number)
                {
                    sb.{|PSH1203:Append|}(string.Format("{0}", number));
                    sb.{|PSH1203:Append|}(number.ToString());
                    sb.{|PSH1203:Append|}(text.Substring(1));
                }
            }
            """);

    /// <summary>Verifies inner calls that only look like the framework members are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LookalikeInnerCallsAreCleanAsync() =>
        VerifyAsync(
            """
            using System.Text;

            public class Formatter
            {
                public static string Format(string pattern) => pattern;

                public static string ToString() => string.Empty;
            }

            public class Custom
            {
                public string Substring(int start) => string.Empty;

                public override string ToString() => string.Empty;
            }

            public class C
            {
                public void M(StringBuilder sb, Custom custom)
                {
                    sb.Append(Formatter.Format("{0}"));
                    sb.Append(Formatter.ToString());
                    sb.Append(custom.Substring(1));
                    sb.Append(custom.ToString());
                }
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
