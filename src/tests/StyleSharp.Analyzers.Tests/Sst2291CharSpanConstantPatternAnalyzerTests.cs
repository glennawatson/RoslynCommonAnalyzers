// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2291CharSpanConstantPatternAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests SST2291.</summary>
public class Sst2291CharSpanConstantPatternAnalyzerTests
{
    /// <summary>Verifies the analyzer reports the targeted case without flagging its nearby alternatives.</summary>
    /// <param name="source">Code with diagnostic markup on the expected locations.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("""
        using System;
        class C
        {
            bool IsEnd(ReadOnlySpan<char> text) => {|SST2291:text.SequenceEqual("end")|};
        }
        """)]
    [Arguments("""
        using System;
        using System.Linq;
        class C
        {
            bool Same(ReadOnlySpan<char> text, string other) => text.SequenceEqual(other);
        bool SameString(string text) => text.SequenceEqual("end");
        }
        """)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReportsOnlyTheTargetedCaseAsync(string source, CancellationToken cancellationToken) =>
        new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(cancellationToken);
}
