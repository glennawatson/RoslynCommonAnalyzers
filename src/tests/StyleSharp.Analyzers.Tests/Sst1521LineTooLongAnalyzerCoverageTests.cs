// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1521LineTooLongAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the line too long rule (SST1521) where whitespace falls on the limit.</summary>
public class Sst1521LineTooLongAnalyzerCoverageTests
{
    /// <summary>The width of the padding that puts whitespace on both sides of the default limit.</summary>
    private const int PaddingWidth = 112;

    /// <summary>Verifies a long line with a break opportunity exactly at the limit is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LongLineWithWhitespaceAtTheLimitIsReportedAsync()
    {
        var line = $"public class C {{ }}{new string(' ', PaddingWidth)}// tail";

        return Verify.VerifyAnalyzerAsync($"{{|SST1521:{line}|}}\n");
    }
}
