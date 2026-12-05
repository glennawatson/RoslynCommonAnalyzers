// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyTupleSyntax = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1141UseTupleSyntaxAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for lookalike generic names in <see cref="Sst1141UseTupleSyntaxAnalyzer"/>.</summary>
public class Sst1141UseTupleSyntaxAnalyzerCoverageTests
{
    /// <summary>Verifies a user-defined generic type named ValueTuple is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserDefinedValueTupleIsCleanAsync() => VerifyTupleSyntax.VerifyAnalyzerAsync(
            """
            public class ValueTuple<T1, T2>
            {
            }

            public class C
            {
                public ValueTuple<int, int> Value;
            }
            """);
}
