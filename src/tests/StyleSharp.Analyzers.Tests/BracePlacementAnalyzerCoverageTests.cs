// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.BracePlacementAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the brace placement rules (SST1500, SST1509 to SST1514).</summary>
public class BracePlacementAnalyzerCoverageTests
{
    /// <summary>Verifies a closing brace sharing a line with the code before it is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CloseBraceSharingLineWithPreviousTokenIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public int X; {|SST1500:}|}
            """);

    /// <summary>Verifies a type declared without a brace pair is not inspected.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RecordWithoutBodyIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("public record R(int X);");
}
