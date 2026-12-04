// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2290NullableHasValuePatternAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests SST2290.</summary>
public class Sst2290NullableHasValuePatternAnalyzerTests
{
    /// <summary>Verifies the analyzer reports the targeted case without flagging its nearby alternatives.</summary>
    /// <param name="source">Code with diagnostic markup on the expected locations.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("class C { bool Present(int? value) => {|SST2290:value.HasValue|}; }")]
    [Arguments("""
        using System;
        using System.Linq.Expressions;
        class C
        {
            bool NotNullable(Other value) => value.HasValue;
        string Name(int? value) => nameof(value.HasValue);
        Expression<Func<int?, bool>> Test => value => value.HasValue;
        } class Other
        {
            public bool HasValue => true;
        }
        """)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReportsOnlyTheTargetedCaseAsync(string source, CancellationToken cancellationToken) =>
        new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(cancellationToken);
}
