// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyEnumNaming = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1319EnumNamingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for verbatim identifiers in <see cref="Sst1319EnumNamingAnalyzer"/>.</summary>
public class Sst1319EnumNamingAnalyzerCoverageTests
{
    /// <summary>Verifies a verbatim identifier is judged by its unescaped name.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task VerbatimEnumNameIsCleanAsync() => VerifyEnumNaming.VerifyAnalyzerAsync(
            """
            public enum @Color
            {
                Red,
            }
            """);
}
