// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1225UseEncodingGetStringAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the rejection paths of <see cref="Psh1225UseEncodingGetStringAnalyzer"/>.</summary>
public class Psh1225UseEncodingGetStringAnalyzerCoverageTests
{
    /// <summary>Verifies a static GetChars helper is not mistaken for an encoding decode.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StaticGetCharsHelperIsSilentAsync() =>
        VerifyAsync(
            """
            public static class Helper
            {
                public static char[] GetChars(byte[] bytes) => new char[0];
            }

            public class C
            {
                public string M(byte[] bytes) => new string(Helper.GetChars(bytes));
            }
            """);

    /// <summary>Verifies an encoding whose GetString overload takes different parameter types is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MismatchedGetStringParametersAreSilentAsync() =>
        VerifyAsync(
            """
            using System.Text;

            public class MyEncoding : UTF8Encoding
            {
                public char[] GetChars(byte[] bytes, int count) => new char[0];

                public string GetString(byte[] bytes, long count) => "";

                public string GetString<T>(T value) => "";
            }

            public class C
            {
                public string M(MyEncoding encoding, byte[] bytes) => new string(encoding.GetChars(bytes, 1));
            }
            """);

    /// <summary>Verifies a GetChars on an unrelated type is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnrelatedGetCharsIsSilentAsync() =>
        VerifyAsync(
            """
            public class Decoder2
            {
                public char[] GetChars(byte[] bytes) => new char[0];

                public string GetString(byte[] bytes) => "";
            }

            public class C
            {
                public string M(Decoder2 decoder, byte[] bytes) => new string(decoder.GetChars(bytes));
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
