// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.RedundantModifierAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the field, partial and checked-context branches of <see cref="RedundantModifierAnalyzer"/> (SST1419 and SST1427).</summary>
public class RedundantModifierAnalyzerCoverageTests
{
    /// <summary>Verifies protected fields and events in a sealed class are reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ProtectedFieldAndEventInSealedClassAreReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public sealed class C
            {
                {|SST1427:protected|} int _field;

                {|SST1427:protected|} event System.EventHandler Changed;

                public int Read() => _field;
            }
            """);

    /// <summary>Verifies a protected member of an unsealed class is clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ProtectedFieldInUnsealedClassIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                protected int _field;
            }
            """);

    /// <summary>Verifies a sealed override in an unsealed class is not redundant.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SealedOverrideInUnsealedClassIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public sealed override string ToString() => "C";
            }
            """);

    /// <summary>Verifies a partial type declared in two parts is clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PartialTypeWithTwoPartsIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public partial class C
            {
            }

            public partial class C
            {
            }
            """);

    /// <summary>Verifies a sealed modifier on a class member that is not an override is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SealedOnNonOverrideClassMemberIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public {|SST1419:sealed|} void {|CS0238:M|}()
                {
                }
            }
            """);

    /// <summary>Verifies checked and unchecked contexts that guard each kind of overflow-capable operation are clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CheckedContextsGuardingArithmeticAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int x, long wide)
                {
                    checked
                    {
                        x++;
                    }

                    checked
                    {
                        ++x;
                    }

                    unchecked
                    {
                        x--;
                    }

                    unchecked
                    {
                        --x;
                    }

                    checked
                    {
                        x = -x;
                    }

                    checked
                    {
                        x += 1;
                        x -= 1;
                        x *= 2;
                        x /= 2;
                        x %= 2;
                    }

                    checked
                    {
                        x = (int)wide;
                    }

                    return checked(x * 2) + unchecked(x - 1) + checked(x / 2) + unchecked(x % 3);
                }
            }
            """);

    /// <summary>Verifies an orphan sealed override method outside any type declaration is ignored.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OrphanSealedOverrideOutsideTypeIsCleanAsync() =>
        new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                namespace Sample
                {
                    public sealed override void M()
                    {
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);

    /// <summary>Verifies a checked statement and expression that guard nothing are reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CheckedContextsGuardingNothingAreReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int x)
                {
                    {|SST1419:checked|}
                    {
                        x = 1;
                    }

                    return {|SST1419:unchecked|}(x);
                }
            }
            """);
}
