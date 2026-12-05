// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1210Utf8SequenceEqualAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the receiver shapes and framework gate in <see cref="Psh1210Utf8SequenceEqualAnalyzer"/>.</summary>
public class Psh1210Utf8SequenceEqualAnalyzerCoverageTests
{
    /// <summary>Verifies a decode reached through a static using is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BareEncodingNameIsReportedAsync() =>
        VerifyAsync(
            """
            using static System.Text.Encoding;

            public class C
            {
                public bool M(byte[] bytes) => {|PSH1210:UTF8.GetString(bytes) == "abc"|};
            }
            """);

    /// <summary>Verifies decodes and comparisons that are not the UTF-8 shape are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonUtf8ShapesAreCleanAsync() =>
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

                public bool Call(byte[] bytes) => Get().GetString(bytes) == "abc";

                public bool OtherEncoding(byte[] bytes) => Encoding.ASCII.GetString(bytes) == "abc";

                public bool NotConstant(byte[] bytes, string text) => Encoding.UTF8.GetString(bytes) == text;

                public bool Replacement(byte[] bytes) => Encoding.UTF8.GetString(bytes) == "a�b";

                public bool Range(byte[] bytes) => Encoding.UTF8.GetString(bytes, 0, 1) == "a";

                public bool Shadowed(byte[] bytes) => Other.Encoding.UTF8.GetString(bytes) == "abc";

                public bool NoDecode(string left) => left == "abc";
            }
            """);

    /// <summary>Verifies a framework without a span sequence comparison is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FrameworkWithoutSequenceEqualIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net462,
            TestCode = """
                using System.Text;

                public class C
                {
                    public bool M(byte[] bytes) => Encoding.UTF8.GetString(bytes) == "abc";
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
