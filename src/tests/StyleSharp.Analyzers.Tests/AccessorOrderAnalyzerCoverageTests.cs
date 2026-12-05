// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyAccessorOrder = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.AccessorOrderAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for accessor lists that lack a primary or secondary accessor in <see cref="AccessorOrderAnalyzer"/>.</summary>
public class AccessorOrderAnalyzerCoverageTests
{
    /// <summary>Verifies accessor lists with a single accessor are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SingleAccessorListsAreCleanAsync() => VerifyAccessorOrder.VerifyAnalyzerAsync(
            """
            public class C
            {
                public int ReadOnly { get; }

                public int WriteOnly
                {
                    set { }
                }

                public event System.EventHandler Changed
                {
                    add { }
                    remove { }
                }
            }
            """);
}
