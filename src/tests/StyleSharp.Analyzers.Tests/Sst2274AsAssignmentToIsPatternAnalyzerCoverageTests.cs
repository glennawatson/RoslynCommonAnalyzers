// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using VerifyAsPattern = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2274AsAssignmentToIsPatternAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the null-check shapes and language-version gate of <see cref="Sst2274AsAssignmentToIsPatternAnalyzer"/>.</summary>
public class Sst2274AsAssignmentToIsPatternAnalyzerCoverageTests
{
    /// <summary>Verifies every null-check spelling that keeps the converted value in use is reported.</summary>
    /// <param name="condition">The condition that checks the converted local for a value.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("s != null")]
    [Arguments("null != s")]
    [Arguments("s is object")]
    [Arguments("s is not null")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task GuardedUseSpellingsAreReportedAsync(string condition) =>
        RunAsync(
            $$"""
            internal class C
            {
                public void M(object o)
                {
                    var {|SST2274:s|} = o as string;
                    if ({{condition}})
                    {
                        System.Console.WriteLine(s);
                    }
                }
            }
            """,
            LanguageVersion.Preview);

    /// <summary>Verifies every null spelling that exits early is reported.</summary>
    /// <param name="condition">The condition that checks the converted local for null.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("s == null")]
    [Arguments("null == s")]
    [Arguments("s is null")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EarlyExitSpellingsAreReportedAsync(string condition) =>
        RunAsync(
            $$"""
            internal class C
            {
                public void M(object o)
                {
                    var {|SST2274:s|} = o as string;
                    if ({{condition}})
                    {
                        return;
                    }

                    System.Console.WriteLine(s);
                }
            }
            """,
            LanguageVersion.Preview);

    /// <summary>Verifies conditions that are not a null check on the converted local are left alone.</summary>
    /// <param name="condition">The condition that does not check the local for null.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("s is string")]
    [Arguments("s is C")]
    [Arguments("s is {}")]
    [Arguments("s != t")]
    [Arguments("null != t")]
    [Arguments("(s) != null")]
    [Arguments("t is object")]
    [Arguments("s != null && ready")]
    [Arguments("s is not string")]
    [Arguments("t is null")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NonNullChecksAreCleanAsync(string condition) =>
        RunAsync(
            $$"""
            internal class C
            {
                public void M(object o, string t, bool ready)
                {
                    var s = o as string;
                    if ({{condition}})
                    {
                        System.Console.WriteLine(s);
                    }
                }
            }
            """,
            LanguageVersion.Preview);

    /// <summary>Verifies an early-exit guard with an empty body is left alone because it does not exit.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EmptyGuardBodyIsCleanAsync() => RunAsync(
            """
            internal class C
            {
                public void M(object o)
                {
                    var s = o as string;
                    if (s == null)
                    {
                    }

                    System.Console.WriteLine(s);
                }
            }
            """,
            LanguageVersion.Preview);

    /// <summary>Verifies the early-exit shape is not reported before C# 9 can spell the negated pattern.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EarlyExitIsCleanBeforeCSharp9Async() => RunAsync(
            """
            internal class C
            {
                public void M(object o)
                {
                    var s = o as string;
                    if (s == null)
                    {
                        return;
                    }

                    System.Console.WriteLine(s);
                }
            }
            """,
            LanguageVersion.CSharp8);

    /// <summary>Runs the analyzer at the requested language version.</summary>
    /// <param name="source">The markup source.</param>
    /// <param name="languageVersion">The language version to parse with.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, LanguageVersion languageVersion)
    {
        var test = new VerifyAsPattern.Test { TestCode = source };

        test.SolutionTransforms.Add((solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(languageVersion));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
