// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyBlankLine = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1644DocumentationHeaderBlankLineAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1644 blank line that sits outside a code element in the same comment.</summary>
public class Sst1644DocumentationHeaderBlankLineAnalyzerCoverageTests
{
    /// <summary>Checks a blank prose line is reported even when a code element exists elsewhere in the comment.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BlankLineOutsideCodeElementIsReportedAsync() =>
        VerifyBlankLine.VerifyAnalyzerAsync(
            """
            internal class C
            {
                /// <summary>
                /// First line.
            {|SST1644:    ///|}
                /// Second line.
                /// </summary>
                /// <code>
                /// sample();
                /// </code>
                public void M()
                {
                }
            }
            """);
}
