// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyFieldNaming = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.FieldNamingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for underscore-only and verbatim names in <see cref="FieldNamingAnalyzer"/>.</summary>
public class FieldNamingAnalyzerCoverageTests
{
    /// <summary>Verifies a field named only with underscores is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnderscoreOnlyNameIsCleanAsync() => VerifyFieldNaming.VerifyAnalyzerAsync(
            """
            public class C
            {
                public int _;

                public int __;
            }
            """);

    /// <summary>Verifies a verbatim identifier is judged by its unescaped name.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task VerbatimIdentifierIsCleanAsync() => VerifyFieldNaming.VerifyAnalyzerAsync(
            """
            public class C
            {
                private int @_value = 1;

                public int Read() => @_value;
            }
            """);
}
