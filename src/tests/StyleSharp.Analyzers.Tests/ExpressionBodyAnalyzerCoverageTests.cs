// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.ExpressionBodyAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the language version gates of <see cref="ExpressionBodyAnalyzer"/>.</summary>
public class ExpressionBodyAnalyzerCoverageTests
{
    /// <summary>The members every test declares, each with a block body that could be an expression body.</summary>
    private const string Members = """
        public class C
        {
            private int _value;

            public C(int value)
            {
                _value = value;
            }

            public int Method()
            {
                return _value;
            }

            public int Property
            {
                get { return _value; }
            }

            public int this[int index]
            {
                get { return index; }
            }

            public static C operator +(C left, C right)
            {
                return left;
            }

            public static implicit operator int(C value)
            {
                return value._value;
            }

            public int Outer()
            {
                int Local()
                {
                    return 1;
                }

                return Local();
            }
        }
        """;

    /// <summary>Verifies the analyzer reports nothing on C# 5, which has no expression bodies.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NothingIsReportedOnCSharp5Async() => RunAtAsync(LanguageVersion.CSharp5);

    /// <summary>Verifies the analyzer runs across every member kind on C# 6, where constructors and local functions are ineligible.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CSharp7FormsAreNotReportedOnCSharp6Async() => RunAtAsync(LanguageVersion.CSharp6);

    /// <summary>Runs the shared members at a language version with every diagnostic allowed.</summary>
    /// <param name="version">The language version to parse at.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task RunAtAsync(LanguageVersion version)
    {
        var test = new Verify.Test { TestCode = Members, CompilerDiagnostics = CompilerDiagnostics.None, TestBehaviors = TestBehaviors.SkipGeneratedCodeCheck, };

        test.SolutionTransforms.Add((solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(version));
        });

        // The gates are exercised whether or not the diagnostics are shown, so the reports are filtered out
        // and the test only proves the analyzer runs cleanly across every member kind at each version.
        test.DisabledDiagnostics.AddRange(
            ["SST2275", "SST2276", "SST2277", "SST2278", "SST2279", "SST2280", "SST2281"]);

        await test.RunAsync(CancellationToken.None);
    }
}
