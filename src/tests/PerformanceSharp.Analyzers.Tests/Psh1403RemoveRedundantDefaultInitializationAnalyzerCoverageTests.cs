// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1403RemoveRedundantDefaultInitializationAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the struct and special-type checks in <see cref="Psh1403RemoveRedundantDefaultInitializationAnalyzer"/>.</summary>
public class Psh1403RemoveRedundantDefaultInitializationAnalyzerCoverageTests
{
    /// <summary>Verifies a field declared in a record struct is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RecordStructFieldIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public record struct R
            {
                public int Count = 0;

                public R()
                {
                }
            }
            """);

    /// <summary>Verifies boolean and character fields are reported only when they hold the default value.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BooleanAndCharacterDefaultsAreReportedOnlyWhenDefaultAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public bool Off {|PSH1403:= false|};
                public bool On = true;
                public char Nul {|PSH1403:= '\0'|};
                public char Letter = 'a';
            }
            """);

    /// <summary>Verifies a floating-point field is reported for positive zero and kept for other values.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FloatingPointDefaultsAreReportedOnlyForPositiveZeroAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public float Single {|PSH1403:= 0f|};
                public double Double = 1.5;
                public decimal Zero {|PSH1403:= 0m|};
                public decimal One = 1m;
                public string Text = "";
            }
            """);

    /// <summary>Verifies an explicit <c>default(T)</c> that restates the field type is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DefaultExpressionOfTheFieldTypeIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public int Count {|PSH1403:= default(int)|};
                public int Other = default(int) + 1;
            }
            """);
}
