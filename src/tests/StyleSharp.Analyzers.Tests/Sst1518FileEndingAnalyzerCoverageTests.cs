// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1518FileEndingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the file ending rule (SST1518) on files with no content.</summary>
public class Sst1518FileEndingAnalyzerCoverageTests
{
    /// <summary>Verifies an empty file is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EmptyFileIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(string.Empty);

    /// <summary>Verifies a file holding only whitespace is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task WhitespaceOnlyFileIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("   \n\n");
}
