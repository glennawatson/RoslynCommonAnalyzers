// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyRedundantAs = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2260RemoveRedundantAsCastAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the unresolved-type paths of <see cref="Sst2260RemoveRedundantAsCastAnalyzer"/>.</summary>
public class Sst2260RemoveRedundantAsCastAnalyzerCoverageTests
{
    /// <summary>Verifies an operand that does not bind is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnresolvedOperandIsCleanAsync() => VerifyRedundantAs.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public object M()
                {
                    return {|CS0103:missing|} as string;
                }
            }
            """);

    /// <summary>Verifies a target type that does not bind is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnresolvedTargetTypeIsCleanAsync() => VerifyRedundantAs.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public object M(string s)
                {
                    return s as {|CS0246:Missing|};
                }
            }
            """);
}
