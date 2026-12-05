// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyPatternMatching = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.PatternMatchingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the comparison and operand checks of <see cref="PatternMatchingAnalyzer"/> (SST2005 and SST2007).</summary>
public class PatternMatchingAnalyzerCoverageTests
{
    /// <summary>Verifies a nullable value-type <c>as</c> compared with null is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ValueTypeAsComparisonIsCleanAsync() => VerifyPatternMatching.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public bool M(object o) => (o as int?) != null;
            }
            """);

    /// <summary>Verifies a comparison between two ordinary values is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ComparisonWithoutNullIsCleanAsync() => VerifyPatternMatching.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public bool M(object a, object b) => a == b;
            }
            """);

    /// <summary>Verifies a null on the left of the comparison is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NullOnTheLeftIsReportedAsync() => VerifyPatternMatching.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public bool M(object o) => {|SST2005:null != (o as string)|};
            }
            """);

    /// <summary>Verifies a type check on a field is left alone because a field read is not a stable operand.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FieldOperandIsCleanAsync() => VerifyPatternMatching.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public object Field;

                public void M()
                {
                    if (Field is string)
                    {
                        var text = (string)Field;
                        System.Console.WriteLine(text);
                    }
                }
            }
            """);
}
