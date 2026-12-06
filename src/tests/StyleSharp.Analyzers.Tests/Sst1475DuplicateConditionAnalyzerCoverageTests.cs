// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1475DuplicateConditionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the guarded arm and discard write branches of <see cref="Sst1475DuplicateConditionAnalyzer"/> (SST1475).</summary>
public class Sst1475DuplicateConditionAnalyzerCoverageTests
{
    /// <summary>Verifies a repeated switch-expression arm with a guard is reported over the pattern and the guard.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RepeatedGuardedArmIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int value, bool flag) => value switch
                {
                    1 when flag => 1,
                    {|SST1475:1 when flag|} => 2,
                    _ => 3,
                };
            }
            """);

    /// <summary>Verifies a write to a discard in the first branch does not hide a repeated sequential condition.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiscardWriteDoesNotHideRepeatedConditionAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public void M(bool flag, int value)
                {
                    if (flag)
                    {
                        _ = value;
                    }

                    if ({|SST1475:flag|})
                    {
                        value = 1;
                    }
                }
            }
            """);

    /// <summary>Verifies bare side-effect branches, unguarded repeated arms, and property writes are handled.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BareSideEffectUnguardedArmAndPropertyWriteAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public sealed class Box
            {
                public int Value { get; set; }
            }

            public class C
            {
                public int M(int value, bool flag, Box box)
                {
                    if (flag)
                        Touch();

                    if (flag)
                        Touch();

                    if (flag)
                    {
                        box.Value = 1;
                    }

                    if (flag)
                    {
                        box.Value = 2;
                    }

                    return value switch
                    {
                        1 => 10,
                        {|SST1475:{|CS8510:1|}|} => 20,
                        _ => 30,
                    };
                }

                private static void Touch()
                {
                }
            }
            """);
}
