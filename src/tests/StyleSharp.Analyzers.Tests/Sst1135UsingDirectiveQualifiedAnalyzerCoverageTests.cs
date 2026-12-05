// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyUsingQualified = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1135UsingDirectiveQualifiedAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for alias and unresolved directives in <see cref="Sst1135UsingDirectiveQualifiedAnalyzer"/>.</summary>
public class Sst1135UsingDirectiveQualifiedAnalyzerCoverageTests
{
    /// <summary>Verifies a using alias is not asked to be qualified.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UsingAliasIsCleanAsync() => VerifyUsingQualified.VerifyAnalyzerAsync(
            """
            using Text = System.Text;

            public class C
            {
                public Text.StringBuilder Make() => new Text.StringBuilder();
            }
            """);

    /// <summary>Verifies a directive that does not resolve to a namespace or type is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnresolvedUsingIsCleanAsync() => VerifyUsingQualified.VerifyAnalyzerAsync(
            """
            using {|CS0246:Missing|};

            public class C
            {
            }
            """);
}
