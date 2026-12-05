// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1213UseSearchValuesAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the inline set shapes in <see cref="Psh1213UseSearchValuesAnalyzer"/>.</summary>
public class Psh1213UseSearchValuesAnalyzerCoverageTests
{
    /// <summary>Verifies every inline constant char set shape is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InlineConstantSetsAreReportedAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public int Explicit(string text) => {|PSH1213:text.IndexOfAny(new char[] { 'a', 'b' })|};

                public int Implicit(string text) => {|PSH1213:text.IndexOfAny(new[] { 'a', 'b' })|};

                public int Collection(string text) => {|PSH1213:text.IndexOfAny(['a', 'b'])|};
            }
            """);

    /// <summary>Verifies sets that are empty, sized, or not wholly constant are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonConstantSetsAreCleanAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public int EmptyArray(string text) => text.IndexOfAny(new char[] { });

                public int Sized(string text) => text.IndexOfAny(new char[2]);

                public int EmptyCollection(string text) => text.IndexOfAny([]);

                public int NonLiteralArray(string text, char c) => text.IndexOfAny(new char[] { 'a', c });

                public int NonLiteralImplicit(string text, char c) => text.IndexOfAny(new[] { c });

                public int NonLiteralCollection(string text, char c) => text.IndexOfAny(['a', c]);

                public int Spread(string text, char[] others) => text.IndexOfAny([..others]);

                public int Variable(string text, char[] set) => text.IndexOfAny(set);

                public int TwoArguments(string text) => text.IndexOfAny(new[] { 'a' }, 0);

                public int OtherName(string text) => text.IndexOf('a');
            }
            """);

    /// <summary>Verifies a same-named method on a user type is not treated as a runtime search.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserDefinedSearchIsCleanAsync() =>
        VerifyAsync(
            """
            public class Finder
            {
                public int IndexOfAny(char[] set) => set.Length;
            }

            public class C
            {
                public int M(Finder finder) => finder.IndexOfAny(new[] { 'a', 'b' });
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
