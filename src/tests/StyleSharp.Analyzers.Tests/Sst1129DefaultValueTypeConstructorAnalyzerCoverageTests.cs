// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyDefaultStruct = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1129DefaultValueTypeConstructorAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for user-declared parameterless constructors in <see cref="Sst1129DefaultValueTypeConstructorAnalyzer"/>.</summary>
public class Sst1129DefaultValueTypeConstructorAnalyzerCoverageTests
{
    /// <summary>Verifies constructing a struct that declares its own parameterless constructor is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserDeclaredParameterlessConstructorIsCleanAsync() => VerifyDefaultStruct.VerifyAnalyzerAsync(
            """
            public struct Point
            {
                public int X;

                public Point()
                {
                    X = 1;
                }
            }

            public class C
            {
                public Point Make() => new Point();
            }
            """);
}
