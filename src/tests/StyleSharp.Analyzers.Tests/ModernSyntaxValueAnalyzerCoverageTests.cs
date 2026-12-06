// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.ModernSyntaxValueAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the interpolation format handling of <see cref="ModernSyntaxValueAnalyzer"/> (SST2220).</summary>
public class ModernSyntaxValueAnalyzerCoverageTests
{
    /// <summary>Verifies a ToString call with a non-literal format is not folded into the interpolation.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonLiteralFormatArgumentIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public string M(int value, string format) => $"{value.ToString(format)}";
            }
            """);

    /// <summary>Verifies a cast over a null-forgiving expression whose operation is null does not throw.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CastOverNullForgivingExpressionIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            #nullable enable
            public class C
            {
                public object M(int value) => (object)value!;
            }
            """);
}
