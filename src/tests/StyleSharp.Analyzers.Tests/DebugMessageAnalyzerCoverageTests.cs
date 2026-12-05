// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.DebugMessageAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the debug assert and fail message rules (SST1405 and SST1406).</summary>
public class DebugMessageAnalyzerCoverageTests
{
    /// <summary>Verifies a same-named method on a type that is not the framework Debug class is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LookAlikeDebugTypeIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public static class Debug
            {
                public static void Assert(bool condition) { }

                public static void Fail() { }
            }

            public class C
            {
                public void M()
                {
                    Debug.Assert(true);
                    Debug.Fail();
                }
            }
            """);

    /// <summary>Verifies a message supplied by an expression, rather than a literal, counts as a message.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonLiteralMessageIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void M(bool flag, string message)
                {
                    System.Diagnostics.Debug.Assert(flag, message);
                }
            }
            """);
}
