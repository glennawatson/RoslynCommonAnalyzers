// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyEmptyStatement = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1106EmptyStatementAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for labeled empty statements in <see cref="Sst1106EmptyStatementAnalyzer"/>.</summary>
public class Sst1106EmptyStatementAnalyzerCoverageTests
{
    /// <summary>Verifies the semicolon that ends a label is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LabeledEmptyStatementIsCleanAsync() => VerifyEmptyStatement.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void M()
                {
                    goto Done;
                Done:
                    ;
                }
            }
            """);
}
