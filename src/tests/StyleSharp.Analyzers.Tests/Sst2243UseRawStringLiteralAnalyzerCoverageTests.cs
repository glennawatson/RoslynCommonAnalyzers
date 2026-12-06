// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2243UseRawStringLiteralAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the whitespace-only line check of <see cref="Sst2243UseRawStringLiteralAnalyzer"/> (SST2243).</summary>
public class Sst2243UseRawStringLiteralAnalyzerCoverageTests
{
    /// <summary>Verifies a multi-line verbatim literal whose last line holds only spaces is left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TrailingWhitespaceOnlyLineIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public string Text = @"first
               ";
            }
            """);

    /// <summary>Verifies an empty trailing line is reported and an unterminated verbatim literal is ignored.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task EmptyTrailingLineAndUnterminatedLiteralAreHandledAsync()
    {
        await Verify.VerifyAnalyzerAsync(
            "public class C\n{\n    public string Text = {|SST2243:@\"first\n\"|};\n}\n");

        await new Verify.Test { CompilerDiagnostics = CompilerDiagnostics.None, TestCode = "public class C { public string Text = @\"unterminated" }
            .RunAsync(CancellationToken.None);
    }
}
