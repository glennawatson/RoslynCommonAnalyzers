// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2241PrimaryConstructorStorageAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the accessibility check of <see cref="Sst2241PrimaryConstructorStorageAnalyzer"/> (SST2241).</summary>
public class Sst2241PrimaryConstructorStorageAnalyzerCoverageTests
{
    /// <summary>Verifies a protected constructor is reported on an abstract class and a private one on a concrete class is not.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AccessibilityMustMatchWhatAPrimaryConstructorWouldHaveAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public abstract class Shape
            {
                private readonly int _sides;

                protected {|SST2241:Shape|}(int sides)
                {
                    _sides = sides;
                }
            }

            public class Hidden
            {
                private readonly int _size;

                private Hidden(int size)
                {
                    _size = size;
                }
            }
            """);
}
