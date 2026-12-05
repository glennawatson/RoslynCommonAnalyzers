// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyLogical = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2288UseLogicalOperatorAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the negated-condition rendering in <see cref="Sst2288UseLogicalOperatorAnalyzer"/>.</summary>
public class Sst2288UseLogicalOperatorAnalyzerCoverageTests
{
    /// <summary>Verifies a negated <c>is not</c> pattern, a negated <c>is</c> pattern and a negated type test are all reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NegatedPatternConditionsAreReportedAsync() => VerifyLogical.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public bool NotNull(object value, bool other) => {|SST2288:value is not null ? other : true|};

                public bool IsNull(object value, bool other) => {|SST2288:value is null ? other : true|};

                public bool TypeTest(object value, bool other) => {|SST2288:value is string ? other : true|};

                public bool Plain(bool flag, bool other) => {|SST2288:flag ? other : true|};
            }
            """);

    /// <summary>Verifies a bare <c>default</c> branch is left alone, because <c>flag &amp;&amp; default</c> has no type for the literal.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DefaultLiteralBranchIsCleanAsync() => VerifyLogical.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public bool M(bool flag) => flag ? default : false;

                public bool N(bool flag) => flag ? (default) : true;
            }
            """);
}
