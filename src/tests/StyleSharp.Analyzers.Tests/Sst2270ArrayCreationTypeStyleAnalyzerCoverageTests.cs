// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyArrayStyle = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2270ArrayCreationTypeStyleAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the bail-out paths of <see cref="Sst2270ArrayCreationTypeStyleAnalyzer"/>.</summary>
public class Sst2270ArrayCreationTypeStyleAnalyzerCoverageTests
{
    /// <summary>Verifies a multi-dimensional explicit array is never converted to the implicit form.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MultiDimensionalArrayIsCleanAsync() => RunAsync(
            """
            public sealed class C
            {
                public int[,] Make() => new int[,] { { 1, 2 }, { 3, 4 } };
            }
            """,
            "implicit");

    /// <summary>Verifies an implicit array of an anonymous type cannot be written explicitly and is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AnonymousElementTypeIsCleanAsync() => RunAsync(
            """
            public sealed class C
            {
                public int Make()
                {
                    var values = new[] { new { X = 1 }, new { X = 2 } };
                    return values.Length;
                }
            }
            """,
            "explicit");

    /// <summary>Verifies an explicit array whose implicit form would infer a different type is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ImplicitFormWithDifferentTypeIsCleanAsync() => RunAsync(
            """
            public sealed class C
            {
                public object[] Make() => new object[] { 1, 2 };
            }
            """,
            "implicit");

    /// <summary>Runs the analyzer with SST2270 enabled and the style option set.</summary>
    /// <param name="source">The source with no diagnostics expected.</param>
    /// <param name="style">The <c>array_creation_type_style</c> value.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, string style)
    {
        var test = new VerifyArrayStyle.Test { TestCode = source };
        var config = $"root = true\n\n[*.cs]\ndotnet_diagnostic.SST2270.severity = warning\nstylesharp.array_creation_type_style = {style}\n";
        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", config));
        await test.RunAsync(CancellationToken.None);
    }
}
