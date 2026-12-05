// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1463NameofLiteralAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the local-declaration check of <see cref="Sst1463NameofLiteralAnalyzer"/> (SST1463).</summary>
public class Sst1463NameofLiteralAnalyzerCoverageTests
{
    /// <summary>Verifies a local declared before the literal makes the literal a candidate for <c>nameof</c>.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LocalDeclaredBeforeLiteralIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public void M()
                {
                    var value = 1;
                    throw new System.ArgumentException("bad", {|SST1463:"value"|});
                }
            }
            """);

    /// <summary>Verifies a local that is declared by the statement holding the literal is not named.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LocalDeclaredAroundLiteralIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public void M()
                {
                    var value = new System.ArgumentException("bad", "value");
                }
            }
            """);
}
