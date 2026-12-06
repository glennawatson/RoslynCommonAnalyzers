// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifySubtraction = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2448DelegateSubtractionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2448 combination scan and addition-chain handling.</summary>
public class Sst2448DelegateSubtractionAnalyzerCoverageTests
{
    /// <summary>Checks a delegate combined through a this-qualified field and then removed is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ThisQualifiedCombinationThenRemovalIsReportedAsync() =>
        VerifySubtraction.VerifyAnalyzerAsync("""
            using System;

            class C
            {
                Action _handler = delegate { };

                void M(Action first, Action target)
                {
                    this._handler ??= first;
                    this._handler += first;
                    target -= {|SST2448:_handler|};
                }
            }
            """);

    /// <summary>Checks a combination written to another object's member does not count as building the removed name.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CombinationOnAnotherObjectIsCleanAsync() =>
        VerifySubtraction.VerifyAnalyzerAsync("""
            using System;

            class C
            {
                public Action Handler = delegate { };

                void M(C other, Action first, Action target, Action handler)
                {
                    other.Handler += first;
                    target -= handler;
                }
            }
            """);

    /// <summary>Checks a removed addition chain with a delegate-typed left operand is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ChainedAdditionRemovalIsReportedAsync() =>
        VerifySubtraction.VerifyAnalyzerAsync("""
            using System;

            class C
            {
                void M(Action a, Action b, Action c, Action target)
                {
                    target -= {|SST2448:a + b + c|};
                }
            }
            """);

    /// <summary>Checks a removed addition chain with a literal in the chain is not reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ChainedAdditionWithLiteralIsCleanAsync() =>
        VerifySubtraction.VerifyAnalyzerAsync("""
            class C
            {
                int M(int a, int b, int total)
                {
                    total -= a + b + 1;
                    return total;
                }
            }
            """);

    /// <summary>Checks a typeless conditional expression on the right-hand side of <c>-=</c> is ignored under error recovery.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task TypelessConditionalRemovalIsCleanAsync()
    {
        const string Source = """
            using System;

            class C
            {
                void M(bool flag, Action target) => target -= flag ? null : null;
            }
            """;
        var test = new VerifySubtraction.Test { CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
