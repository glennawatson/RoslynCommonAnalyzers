// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1507MultipleBlankLinesAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the multiple blank lines rule (SST1507).</summary>
public class Sst1507MultipleBlankLinesAnalyzerCoverageTests
{
    /// <summary>Verifies consecutive empty lines inside a multi-line string literal are not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BlankLinesInsideVerbatimStringAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("public class C\n{\n    public string S = @\"first\n\n\nsecond\";\n}\n");
}
