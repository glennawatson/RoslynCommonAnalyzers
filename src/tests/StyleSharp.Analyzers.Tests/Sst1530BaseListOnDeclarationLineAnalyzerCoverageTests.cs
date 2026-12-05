// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1530BaseListOnDeclarationLineAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the base list on declaration line rule (SST1530).</summary>
public class Sst1530BaseListOnDeclarationLineAnalyzerCoverageTests
{
    /// <summary>Verifies a base list that itself spans several lines is not offered for joining.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MultiLineBaseListIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public interface A { }

            public interface B { }

            public class C
                : A,
                  B
            {
            }
            """);
}
