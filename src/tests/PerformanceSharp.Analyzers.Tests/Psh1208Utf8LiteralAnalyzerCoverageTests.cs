// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1208Utf8LiteralAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the receiver shapes and character checks in <see cref="Psh1208Utf8LiteralAnalyzer"/>.</summary>
public class Psh1208Utf8LiteralAnalyzerCoverageTests
{
    /// <summary>Verifies an encoding reached through a static using, and a valid surrogate pair, are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BareEncodingNameAndSurrogatePairAreReportedAsync() =>
        VerifyAsync(
            """
            using static System.Text.Encoding;

            public class C
            {
                public byte[] Bare() => {|PSH1208:UTF8.GetBytes("abc")|};

                public byte[] Pair() => {|PSH1208:UTF8.GetBytes("a😀b")|};

                public byte[] Ascii() => {|PSH1208:ASCII.GetBytes("abc")|};
            }
            """);

    /// <summary>Verifies receivers, strings and encodings that cannot become a literal are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonLiteralCandidatesAreCleanAsync() =>
        VerifyAsync(
            """
            using System.Text;

            namespace Other
            {
                public static class Encoding
                {
                    public static System.Text.Encoding UTF8 => System.Text.Encoding.UTF8;
                }
            }

            public class C
            {
                public Encoding Get() => Encoding.UTF8;

                public byte[] Call() => Get().GetBytes("abc");

                public byte[] OtherName() => Encoding.Unicode.GetBytes("abc");

                public byte[] NotConstant(string text) => Encoding.UTF8.GetBytes(text);

                public byte[] NonAscii() => Encoding.ASCII.GetBytes("café");

                public byte[] LoneHigh() => Encoding.UTF8.GetBytes("\uD83D");

                public byte[] HighThenPlain() => Encoding.UTF8.GetBytes("\uD83Dx");

                public byte[] LoneLow() => Encoding.UTF8.GetBytes("\uDE00");

                public byte[] Shadowed() => Other.Encoding.UTF8.GetBytes("abc");
            }
            """);

    /// <summary>Verifies a framework without the span type a UTF-8 literal produces is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FrameworkWithoutSpanIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net462,
            TestCode = """
                using System.Text;

                public class C
                {
                    public byte[] M() => Encoding.UTF8.GetBytes("abc");
                }
                """,
        };

        await test.RunAsync(CancellationToken.None);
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
