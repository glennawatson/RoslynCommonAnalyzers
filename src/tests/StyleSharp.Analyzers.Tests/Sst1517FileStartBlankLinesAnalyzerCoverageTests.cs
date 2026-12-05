// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1517FileStartBlankLinesAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the blank lines at the start of a file rule (SST1517).</summary>
public class Sst1517FileStartBlankLinesAnalyzerCoverageTests
{
    /// <summary>Verifies several leading blank lines are reported as one span.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SeveralLeadingBlankLinesAreReportedAsOneSpanAsync() =>
        Verify.VerifyAnalyzerAsync("{|SST1517:\n\n|}public class C { }\n");

    /// <summary>Verifies a file with no leading blank line is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FileStartingWithCodeIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("public class C { }\n");
}
