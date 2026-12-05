// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifySimplification = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.ExpressionSimplificationAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for static-call sequence casts in <see cref="ExpressionSimplificationAnalyzer"/> (SST1175).</summary>
public class ExpressionSimplificationAnalyzerCoverageTests
{
    /// <summary>Verifies a sequence cast written as an ordinary static call is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StaticCallSequenceCastIsReportedAsync() => VerifySimplification.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;
            using System.Linq;

            public class C
            {
                public IEnumerable<int> M(IEnumerable<int> values) => Enumerable.{|SST1175:Cast<int>|}(values);
            }
            """);
}
