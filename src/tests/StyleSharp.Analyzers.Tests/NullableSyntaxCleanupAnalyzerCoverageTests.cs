// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.NullableSyntaxCleanupAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the directive state keys of <see cref="NullableSyntaxCleanupAnalyzer"/> (SST2210).</summary>
public class NullableSyntaxCleanupAnalyzerCoverageTests
{
    /// <summary>Verifies a repeated nullable directive that names a target is reported, and a different target is not.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RepeatedDirectiveWithTargetIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            #nullable enable annotations
            {|SST2210:#nullable enable annotations|}
            #nullable enable warnings

            public class C
            {
            }
            """);
}
