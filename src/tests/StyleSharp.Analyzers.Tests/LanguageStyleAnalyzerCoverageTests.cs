// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyLanguageStyle = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.LanguageStyleAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the return-candidate checks of <see cref="LanguageStyleAnalyzer"/>.</summary>
public class LanguageStyleAnalyzerCoverageTests
{
    /// <summary>Verifies an <c>if</c> that already has an <c>else</c> is not a conditional-return candidate.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task IfWithElseReturnIsCleanAsync() => VerifyLanguageStyle.VerifyAnalyzerAsync(
            """
            public class C
            {
                public int M(bool flag)
                {
                    if (flag)
                    {
                        return 1;
                    }
                    else
                    {
                        return 2;
                    }
                }
            }
            """);
}
