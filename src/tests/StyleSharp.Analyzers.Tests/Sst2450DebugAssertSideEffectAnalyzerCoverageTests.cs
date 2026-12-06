// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyAssert = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2450DebugAssertSideEffectAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2450 side-effect classification.</summary>
public class Sst2450DebugAssertSideEffectAnalyzerCoverageTests
{
    /// <summary>Checks a name one character away from a Try-mutating name, or of the same length, is not matched.</summary>
    /// <param name="name">A Try-mutating member name.</param>
    /// <returns>The verification task.</returns>
    [Test]
    [Arguments("TryAdd")]
    [Arguments("TryRemove")]
    [Arguments("TryTake")]
    [Arguments("TryPop")]
    [Arguments("TryPush")]
    [Arguments("TryDequeue")]
    [Arguments("TryUpdate")]
    public async Task NearMissTryNameIsNotMatchedAsync(string name)
    {
        using (Assert.Multiple())
        {
            await Assert.That(Sst2450DebugAssertSideEffectAnalyzer.IsTryMutatingMemberName(name)).IsTrue();
            await Assert.That(Sst2450DebugAssertSideEffectAnalyzer.IsTryMutatingMemberName($"{name[..^1]}#")).IsFalse();
            await Assert.That(Sst2450DebugAssertSideEffectAnalyzer.IsTryMutatingMemberName($"#{name[1..]}")).IsFalse();
            await Assert.That(Sst2450DebugAssertSideEffectAnalyzer.IsTryMutatingMemberName(new('#', name.Length))).IsFalse();
        }
    }

    /// <summary>Checks every well-known mutating member name is reported inside an assertion.</summary>
    /// <param name="call">The mutating call text.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("probe.Add(1)")]
    [Arguments("probe.Remove(1)")]
    [Arguments("probe.Pop(1)")]
    [Arguments("probe.Dequeue(1)")]
    [Arguments("probe.MoveNext(1)")]
    [Arguments("probe.TryAdd(1)")]
    [Arguments("probe.TryRemove(1)")]
    [Arguments("probe.TryTake(1)")]
    [Arguments("probe.TryPop(1)")]
    [Arguments("probe.TryPush(1)")]
    [Arguments("probe.TryDequeue(1)")]
    [Arguments("probe.TryUpdate(1)")]
    public Task MutatingMemberNamesAreReportedAsync(string call) =>
        VerifyAssert.VerifyAnalyzerAsync($$"""
            using System.Diagnostics;

            class Probe
            {
                public bool Add(int value) => true;
                public bool Remove(int value) => true;
                public bool Pop(int value) => true;
                public bool Dequeue(int value) => true;
                public bool MoveNext(int value) => true;
                public bool TryAdd(int value) => true;
                public bool TryRemove(int value) => true;
                public bool TryTake(int value) => true;
                public bool TryPop(int value) => true;
                public bool TryPush(int value) => true;
                public bool TryDequeue(int value) => true;
                public bool TryUpdate(int value) => true;
                public bool Peek(int value) => true;
            }

            class C
            {
                void M(Probe probe)
                {
                    Debug.Assert({|SST2450:{{call}}|});
                }
            }
            """);

    /// <summary>Checks each increment and decrement form is reported when nested in a larger condition.</summary>
    /// <param name="operand">The increment or decrement text.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("++i")]
    [Arguments("--i")]
    [Arguments("i++")]
    [Arguments("i--")]
    public Task IncrementFormsAreReportedAsync(string operand) =>
        VerifyAssert.VerifyAnalyzerAsync($$"""
            using System.Diagnostics;

            class C
            {
                void M(int i)
                {
                    Debug.Assert({|SST2450:{{operand}}|} > 0);
                }
            }
            """);

    /// <summary>Checks non-mutating calls and negation in an assertion are clean.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonMutatingConditionsAreCleanAsync() =>
        VerifyAssert.VerifyAnalyzerAsync("""
            using System.Diagnostics;

            class Probe
            {
                public bool Peek(int value) => true;
            }

            class C
            {
                void M(Probe probe, int i)
                {
                    Debug.Assert(!probe.Peek(i) || -i < 0);
                    Debug.Assert(Helper(i));
                }

                static bool Helper(int value) => value > 0;
            }
            """);

    /// <summary>Checks an argument-less call to a user-defined Assert method is ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ArgumentlessAssertIsCleanAsync() =>
        VerifyAssert.VerifyAnalyzerAsync("""
            class C
            {
                void M()
                {
                    Assert();
                }

                static void Assert()
                {
                }
            }
            """);
}
