// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.TypeDesignAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the partial type handling of <see cref="TypeDesignAnalyzer"/> (SST1428).</summary>
public class TypeDesignAnalyzerCoverageTests
{
    /// <summary>Verifies the abstract keyword on another partial part makes a public constructor reportable, and its absence does not.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PartialPartWithoutAbstractKeywordIsJudgedByTheWholeTypeAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public abstract partial class Shape
            {
            }

            public partial class Shape
            {
                {|SST1428:public|} Shape()
                {
                }
            }

            public partial class Concrete
            {
                public Concrete()
                {
                }
            }
            """);
}
