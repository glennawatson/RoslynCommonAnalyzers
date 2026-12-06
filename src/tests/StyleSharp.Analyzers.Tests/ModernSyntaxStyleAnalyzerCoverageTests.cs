// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.ModernSyntaxStyleAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the index and range candidate checks of <see cref="ModernSyntaxStyleAnalyzer"/> (SST2203 and SST2204).</summary>
public class ModernSyntaxStyleAnalyzerCoverageTests
{
    /// <summary>Verifies index-from-end and range candidates with unstable or unsupported shapes are left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task UnstableOrUnsupportedShapesAreCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net80,
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                public static class StringExtensions
                {
                    public static string Substring(this string text, bool flag) => text;
                }

                public class Box
                {
                    public int Length => 1;

                    public int this[int index] => index;
                }

                public class C
                {
                    private int _start = 1;

                    public string FieldArgument(string text) => text.Substring(_start);

                    public string LocalArgument(string text)
                    {
                        int start = 1;
                        return {|SST2204:text.Substring|}(start);
                    }

                    public string ParameterArgument(string text, int start) => {|SST2204:text.Substring|}(start);

                    public string NonFrameworkSubstring(string text, bool flag) => text.Substring(flag);

                    public string UnboundSubstring(string text) => text.Substring("bad");

                    public string CallReceiver() => Get().Substring(1);

                    public int CustomIndexer(Box box) => box[box.Length - 1];

                    private string Get() => "text";
                }
                """,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
