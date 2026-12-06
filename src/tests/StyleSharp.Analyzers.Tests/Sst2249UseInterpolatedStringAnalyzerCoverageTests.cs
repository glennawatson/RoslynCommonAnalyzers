// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2249UseInterpolatedStringAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the parenthesis and numeric literal handling of <see cref="Sst2249UseInterpolatedStringAnalyzer"/> (SST2249).</summary>
public class Sst2249UseInterpolatedStringAnalyzerCoverageTests
{
    /// <summary>Verifies a parenthesized concatenation passed as an argument is still reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ParenthesizedConcatenationArgumentIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public void M(int count)
                {
                    System.Console.WriteLine(({|SST2249:"count: " + count|}));
                }
            }
            """);

    /// <summary>Verifies arithmetic on numeric and character literals ahead of a string is not rewritten.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LiteralArithmeticBeforeStringIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public string M()
                {
                    var a = 1 + 2 + "x";
                    var b = 'a' + 'b' + "x";
                    var c = 1 + 'b' + "x";
                    var d = {|SST2249:"a" + 1 + "x"|};
                    var e = {|SST2249:1 + "a" + "x"|};
                    return string.Concat(a, b, c, d, e);
                }
            }
            """);

    /// <summary>Verifies LoggerExtensions parameter shapes distinguish template strings from non-string or params arguments.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LoggerExtensionsArgumentShapesAreDistinguishedAsync() =>
        new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                namespace Microsoft.Extensions.Logging
                {
                    public interface ILogger
                    {
                    }

                    public static class LoggerExtensions
                    {
                        public static void LogInformation(this ILogger logger, string message, params object[] args)
                        {
                        }

                        public static void LogCustom(this ILogger logger, object payload)
                        {
                        }
                    }
                }

                public class C
                {
                    public void M(Microsoft.Extensions.Logging.ILogger logger, int value)
                    {
                        Microsoft.Extensions.Logging.LoggerExtensions.LogInformation(logger, "msg" + value, {|SST2249:"arg" + value|});
                        Microsoft.Extensions.Logging.LoggerExtensions.LogCustom(logger, {|SST2249:"payload" + value|});
                        Microsoft.Extensions.Logging.LoggerExtensions.LogInformation(logger, extra: {|SST2249:"bad" + value|});
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
