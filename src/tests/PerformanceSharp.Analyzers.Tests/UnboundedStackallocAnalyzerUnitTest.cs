// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;

using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1009UnboundedStackallocAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Tests for <see cref="Psh1009UnboundedStackallocAnalyzer"/> (PSH1009 unbounded stackalloc).</summary>
public class UnboundedStackallocAnalyzerUnitTest
{
    /// <summary>Verifies every supported constant guard and near-miss guard shape.</summary>
    /// <param name="condition">The enclosing condition.</param>
    /// <param name="bounded">Whether the current rule considers the condition a bound.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("length < 32", true)]
    [Arguments("length >= 32", true)]
    [Arguments("length > 32", true)]
    [Arguments("length == 32", true)]
    [Arguments("32 > length", true)]
    [Arguments("length != 32", false)]
    [Arguments("length < limit", false)]
    [Arguments("enabled", false)]
    [Arguments("enabled && length <= 32", true)]
    [Arguments("length <= 32 && enabled", true)]
    [Arguments("enabled || length <= 32", true)]
    [Arguments("enabled && length < limit", false)]
    [Arguments("(length <= 32)", true)]
    [Arguments("!(length > 32)", true)]
    [Arguments("!enabled", false)]
    [Arguments("length is 32", true)]
    [Arguments("length is not > 32", true)]
    [Arguments("length is (<= 32)", true)]
    [Arguments("length is int and <= 32", true)]
    [Arguments("length is int or <= 32", true)]
    [Arguments("length is int and var count", false)]
    [Arguments("length is var count", false)]
    public Task GuardShapesUseTheirCurrentBoundHeuristicAsync(string condition, bool bounded)
    {
        var allocation = bounded ? "stackalloc byte[length]" : "{|PSH1009:stackalloc byte[length]|}";
        return VerifyNet90Async($$"""
            using System;
            class C
            {
                int M(int length, int limit, bool enabled)
                {
                    if ({{condition}}) { Span<byte> buffer = {{allocation}}; return buffer.Length; }
                    return 0;
                }
            }
            """);
    }

    /// <summary>Verifies a preceding early exit bounds the allocation only when it rejects the same length above a constant.</summary>
    /// <param name="guard">The statement before the allocation.</param>
    /// <param name="bounded">Whether the guard bounds the allocation.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("if (value.Length is < Minimum or > Maximum) { return 0; }", true)]
    [Arguments("if (value.Length > Maximum) { return 0; }", true)]
    [Arguments("if (value.Length >= 21) return 0;", true)]
    [Arguments("if (Maximum < value.Length) throw new ArgumentException();", true)]
    [Arguments("if (enabled || value.Length > Maximum) { Log(); return 0; }", true)]
    [Arguments("if (value.Length is not <= Maximum) return 0;", true)]
    [Arguments("if ((value.Length > Maximum)) { return 0; }", true)]
    [Arguments("if (value.Length > Maximum || enabled) { return 0; }", true)]
    [Arguments("if (value.Length is > Maximum or < Minimum) { return 0; }", true)]
    [Arguments("if (value.Length is (> Maximum)) { return 0; }", true)]
    [Arguments("if (value.Length > Maximum) { goto End; }", true)]
    [Arguments("if (value.Length is not < 21) { { return 0; } }", true)]
    [Arguments("if (value.Length > Maximum) { { } }", false)]
    [Arguments("if (other.Length is > Maximum) { return 0; }", false)]
    [Arguments("if (value.Length is not > Maximum) { return 0; }", false)]
    [Arguments("if (value.Length is not 5) { return 0; }", false)]
    [Arguments("if (value.Length is int) { return 0; }", false)]
    [Arguments("if (value.Length > Maximum == enabled) { return 0; }", false)]
    [Arguments("if (value.Length < Minimum) { return 0; }", false)]
    [Arguments("if (value.Length is < Minimum) { return 0; }", false)]
    [Arguments("if (value.Length > limit) { return 0; }", false)]
    [Arguments("if (other.Length > Maximum) { return 0; }", false)]
    [Arguments("if (enabled && value.Length > Maximum) { return 0; }", false)]
    [Arguments("if (value.Length > Maximum) { Log(); }", false)]
    [Arguments("if (value.Length > Maximum) { return 0; } else { Log(); }", false)]
    [Arguments("if (value.Length > Maximum) { }", false)]
    [Arguments("Log();", false)]
    public Task PrecedingEarlyExitGuardsUseTheirBoundHeuristicAsync(string guard, bool bounded)
    {
        var allocation = bounded ? "stackalloc byte[value.Length]" : "{|PSH1009:stackalloc byte[value.Length]|}";
        return VerifyNet90Async($$"""
            using System;
            class C
            {
                const int Minimum = 3;
                const int Maximum = 20;
                static void Log() { }
                int M(ReadOnlySpan<char> value, ReadOnlySpan<char> other, int limit, bool enabled)
                {
                    {{guard}}
                    Span<byte> buffer = {{allocation}};
                    return buffer.Length;
                End:
                    return -1;
                }
            }
            """);
    }

    /// <summary>Verifies that an unsigned comparison bounds a signed length only when oversized values cannot reach the allocation.</summary>
    /// <param name="guard">The statement before the allocation.</param>
    /// <param name="bounded">Whether the guard bounds the allocation.</param>
    /// <param name="cancellationToken">The token that cancels verification.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("if ((uint)length > MaxSize) { throw new ArgumentOutOfRangeException(nameof(length)); }", true)]
    [Arguments("if (128u < unchecked((uint)(length))) return 0;", true)]
    [Arguments("if ((UInt32)length >= 129L) return 0;", true)]
    [Arguments("if (129UL <= ((uint)length)) return 0;", true)]
    [Arguments("if (enabled || (uint)length > MaxSize) return 0;", true)]
    [Arguments("if ((uint)other > MaxSize) return 0;", false)]
    [Arguments("if ((uint)length > MaxSize) Console.WriteLine(length);", false)]
    [Arguments("if (enabled && (uint)length > MaxSize) return 0;", false)]
    [Arguments("if ((uint)length > other) return 0;", false)]
    [Arguments("if ((uint)length < MaxSize) return 0;", false)]
    [Arguments("if ((ushort)length > MaxSize) return 0;", false)]
    [Arguments("if ((uint)length > -1L) return 0;", false)]
    [Arguments("if ((uint)length > int.MaxValue) return 0;", false)]
    [Arguments("if ((uint)length >= 0x8000_0000u) return 0;", false)]
    public async Task PrecedingUnsignedRangeGuardBoundsSameLengthAsync(string guard, bool bounded, CancellationToken cancellationToken)
    {
        var allocation = bounded ? "stackalloc byte[length]" : "{|PSH1009:stackalloc byte[length]|}";
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = $$"""
                using System;
                class C
                {
                    static int M(int length, int other, bool enabled)
                    {
                        const int MaxSize = 128;
                        {{guard}}
                        Span<byte> buffer = {{allocation}};
                        return buffer.Length;
                    }
                }
                """,
        };
        await test.RunAsync(cancellationToken);
    }

    /// <summary>Verifies that an overloaded comparison cannot stand in for a numeric upper bound.</summary>
    /// <param name="cancellationToken">The token that cancels verification.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrecedingUnsignedGuardWithOverloadedComparisonIsReportedAsync(CancellationToken cancellationToken)
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                using System;

                class C
                {
                    readonly struct Limit
                    {
                        public static bool operator >(uint length, Limit limit) => false;
                        public static bool operator <(uint length, Limit limit) => false;
                    }

                    int M(int length, Limit limit)
                    {
                        if ((uint)length > limit) return 0;
                        Span<byte> buffer = {|PSH1009:stackalloc byte[length]|};
                        return buffer.Length;
                    }
                }
                """,
        };
        await test.RunAsync(cancellationToken);
    }

    /// <summary>Verifies a jump to a label before the allocation does not count as an early exit.</summary>
    /// <param name="statement">The statement following the label.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("Console.WriteLine(length);")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task JumpPastGuardDoesNotBoundAllocationAsync(string statement) =>
        VerifyNet90Async($$"""
            using System;
            class C
            {
                int M(int length)
                {
                    if (length > 20) { goto Allocate; }
                Allocate:
                    {{statement}}
                    return ({|PSH1009:stackalloc byte[length]|}).Length;
                }
            }
            """);

    /// <summary>Verifies an early exit bounds allocations in nested blocks and loops after it, but not allocations before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task PrecedingEarlyExitGuardCoversLaterNestedStatementsOnlyAsync() =>
        VerifyNet90Async(
            """
            using System;
            class C
            {
                int M(int length, int count)
                {
                    Span<byte> before = {|PSH1009:stackalloc byte[length]|};
                    var total = before.Length;
                    for (var i = 0; i < count; i++)
                    {
                        if (length > 64)
                        {
                            continue;
                        }

                        Span<byte> buffer = stackalloc byte[length];
                        total += buffer.Length;
                    }

                    if (length > 32) { return total; }
                    {
                        Span<byte> nested = stackalloc byte[length];
                        total += nested.Length;
                    }

                    return total;
                }
            }
            """);

    /// <summary>Verifies <c>break</c> and <c>yield break</c> early exits bound the allocations after them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task BreakAndYieldBreakEarlyExitsBoundLaterAllocationsAsync() =>
        VerifyNet90Async(
            """
            using System;
            using System.Collections.Generic;
            class C
            {
                int Loop(int length)
                {
                    var total = 0;
                    while (total < 10)
                    {
                        if (length > 64) { break; }
                        Span<byte> buffer = stackalloc byte[length];
                        total += buffer.Length;
                    }

                    return total;
                }

                IEnumerable<int> Iterate(int length)
                {
                    if (length > 64) { yield break; }
                    int size;
                    {
                        Span<byte> buffer = stackalloc byte[length];
                        size = buffer.Length;
                    }

                    yield return size;
                }

                static int Measure(int length)
                {
                    if (length > 64) throw new ArgumentOutOfRangeException(nameof(length));
                    Span<byte> buffer = stackalloc byte[length];
                    return buffer.Length;
                }
            }
            """);

    /// <summary>Verifies a stackalloc outside any member, in an assembly attribute argument, is still reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public Task AllocationInAssemblyAttributeIsReportedAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = "[assembly: System.Obsolete({|PSH1009:stackalloc byte[length]|})]",
        };
        return test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies size expressions distinguish constants and trusted calls from mutable lengths.</summary>
    /// <param name="size">The allocation size expression.</param>
    /// <param name="bounded">Whether the current rule treats the expression as bounded.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Math.Clamp(length, 0, 32)", true)]
    [Arguments("Math.Max(length, 32)", false)]
    [Arguments("Min(length)", false)]
    [Arguments("C.Min(length)", false)]
    [Arguments("C.Clamp(length, 0, 32)", false)]
    [Arguments("Mutable", false)]
    [Arguments("_readonly", false)]
    [Arguments("Limit", true)]
    public Task SizeExpressionsUseTheirCurrentBoundHeuristicAsync(string size, bool bounded)
    {
        var allocation = bounded ? $"stackalloc byte[{size}]" : $"{{|PSH1009:stackalloc byte[{size}]|}}";
        return VerifyNet90Async($$"""
            using System;
            class C
            {
                static int Mutable;
                readonly int _readonly;
                const int Limit = 32;
                static int Min(int value) => value;
                static int Clamp(int value, int min, int max) => value;
                int M(int length) { Span<byte> buffer = {{allocation}}; return buffer.Length; }
            }
            """);
    }

    /// <summary>Verifies a <c>Min</c> or <c>Clamp</c> length counts as bounded only when a bounded value caps it.</summary>
    /// <param name="size">The allocation size expression.</param>
    /// <param name="bounded">Whether the expression caps the length.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Math.Min(length, 256)", true)]
    [Arguments("Math.Min(256, length)", true)]
    [Arguments("Math.Min(length, budget)", false)]
    [Arguments("Math.Min(budget, length)", false)]
    [Arguments("Math.Min(length, Limit)", true)]
    [Arguments("Math.Min(length, Shared)", true)]
    [Arguments("Math.Min(length, Math.Min(budget, 64))", true)]
    [Arguments("Math.Min(length, Math.Min(budget, length))", false)]
    [Arguments("Math.Min(val2: 256, val1: length)", true)]
    [Arguments("Math.Min(val2: budget, val1: length)", false)]
    [Arguments("Math.Clamp(length, 0, 256)", true)]
    [Arguments("Math.Clamp(length, 0, budget)", false)]
    [Arguments("Math.Clamp(length, 256, budget)", false)]
    [Arguments("Math.Clamp(max: 256, min: 0, value: length)", true)]
    [Arguments("Math.Clamp(max: budget, min: 0, value: length)", false)]
    [Arguments("int.Min(length, 256)", true)]
    [Arguments("int.Min(length, budget)", false)]
    [Arguments("int.Clamp(length, 0, 256)", true)]
    [Arguments("int.Clamp(length, 0, budget)", false)]
    [Arguments("ushort.Min((ushort)length, (ushort)256)", true)]
    [Arguments("ushort.Min((ushort)length, (ushort)budget)", false)]
    public Task MinAndClampNeedABoundedLimitAsync(string size, bool bounded)
    {
        var allocation = bounded ? $"stackalloc byte[{size}]" : $"{{|PSH1009:stackalloc byte[{size}]|}}";
        return VerifyNet90Async($$"""
            using System;
            class C
            {
                const int Limit = 32;
                static readonly int Shared = 64;
                int CountBytes(int length, int budget) { Span<byte> buffer = {{allocation}}; return buffer.Length; }
            }
            """);
    }

    /// <summary>Verifies the shapes from the issue: a direct length and a runtime cap are reported, a constant cap is clean.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task RuntimeBoundIsReportedBesideConstantBoundAsync() =>
        VerifyNet90Async("""
            using System;
            class C
            {
                static int CountBytes(int length, int budget)
                {
                    Span<byte> direct = {|PSH1009:stackalloc byte[length]|};
                    Span<byte> runtimeBound = {|PSH1009:stackalloc byte[Math.Min(length, budget)]|};
                    Span<byte> constantBound = stackalloc byte[Math.Min(length, 256)];
                    Span<byte> runtimeClamp = {|PSH1009:stackalloc byte[Math.Clamp(length, 0, budget)]|};
                    Span<byte> constantClamp = stackalloc byte[Math.Clamp(length, 0, 256)];
                    return direct.Length + runtimeBound.Length + constantBound.Length + runtimeClamp.Length + constantClamp.Length;
                }
            }
            """);

    /// <summary>Verifies a separate constant guard still bounds a <c>Min</c> length that has no constant operand.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task GuardedRuntimeMinIsCleanAsync() =>
        VerifyNet90Async("""
            using System;
            class C
            {
                static int CountBytes(int length, int budget)
                {
                    if (Math.Min(length, budget) > 256)
                    {
                        return 0;
                    }

                    Span<byte> buffer = stackalloc byte[Math.Min(length, budget)];
                    return buffer.Length;
                }
            }
            """);

    /// <summary>Verifies inferred array sizes and implicit stack allocations need no bound.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task InitializedAllocationsAreCleanAsync() =>
        VerifyNet90Async("using System; class C { int M() { Span<int> first = stackalloc int[] { 1, 2 }; Span<int> second = stackalloc[] { 3, 4 }; return first.Length + second.Length; } }");

    /// <summary>Verifies allocations inside a condition cannot borrow that condition as a bound.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task AllocationInItsOwnConditionIsReportedAsync() =>
        VerifyNet90Async(
            """
            using System;
            class C
            {
                bool Check(Span<byte> bytes) => bytes.Length > 0;
                int M(int length)
                {
                    if (Check({|PSH1009:stackalloc byte[length]|}) && length < 32) return 1;
                    return Check({|PSH1009:stackalloc byte[length]|}) && length < 32 ? 1 : 0;
                }
            }
            """);

    /// <summary>Verifies outer bounds do not cross local-function or lambda boundaries.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task OuterGuardDoesNotBoundNestedFunctionsAsync() =>
        VerifyNet90Async(
            """
            using System;
            class C
            {
                int M(int length)
                {
                    if (length < 32)
                    {
                        int Local() { Span<byte> buffer = {|PSH1009:stackalloc byte[length]|}; return buffer.Length; }
                        Func<int> lambda = () => { Span<byte> buffer = {|PSH1009:stackalloc byte[length]|}; return buffer.Length; };
                        return Local() + lambda();
                    }
                    return 0;
                }
            }
            """);

    /// <summary>Verifies nonconstant ternary conditions do not bound either allocation arm.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task UnboundedConditionalArmsAreReportedAsync() =>
        VerifyNet90Async(
            """
            using System;
            class C
            {
                int M(int length, bool enabled)
                {
                    Span<byte> bytes = enabled ? {|PSH1009:stackalloc byte[length]|} : {|PSH1009:stackalloc byte[length]|};
                    return bytes.Length;
                }
            }
            """);

    /// <summary>Verifies malformed multidimensional allocations are ignored before bound analysis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public Task MultidimensionalAllocationIsIgnoredAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = "class C { unsafe void M(int length) { int* buffer = stackalloc int[length, length]; } }",
        };
        return test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies non-array allocation types exit before requesting semantic size information.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NonArrayAllocationTypeIsIgnoredAsync()
    {
        var root = SyntaxFactory.ParseCompilationUnit("class C { unsafe void M() { int* buffer = stackalloc int[1]; } }");
        var allocation = root.DescendantNodes().OfType<StackAllocArrayCreationExpressionSyntax>().Single();
        var type = SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.IntKeyword));
        var tree = CSharpSyntaxTree.Create(root.ReplaceNode(allocation, allocation.WithType(type)));
        var compilation = CSharpCompilation.Create(nameof(Test), [tree], RuntimeMetadataReferences.Platform, new(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));
        var diagnostics = await compilation.WithAnalyzers([new Psh1009UnboundedStackallocAnalyzer()]).GetAnalyzerDiagnosticsAsync();
        await Assert.That(diagnostics).IsEmpty();
    }

    /// <summary>Verifies a data-driven length with no bound is flagged.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnboundedLengthIsFlaggedAsync() =>
        VerifyNet90Async(
            """
            using System;

            public class C
            {
                public int M(int length)
                {
                    Span<byte> buffer = {|PSH1009:stackalloc byte[length]|};
                    return buffer.Length;
                }
            }
            """);

    /// <summary>Verifies a constant length is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConstantLengthIsCleanAsync() =>
        VerifyNet90Async(
            """
            using System;

            public class C
            {
                public int M()
                {
                    Span<byte> buffer = stackalloc byte[256];
                    return buffer.Length;
                }
            }
            """);

    /// <summary>Verifies the guarded conditional spill shape is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GuardedConditionalIsCleanAsync() =>
        VerifyNet90Async(
            """
            using System;

            public class C
            {
                public int M(int length)
                {
                    Span<char> buffer = length <= 512 ? stackalloc char[length] : new char[length];
                    return buffer.Length;
                }
            }
            """);

    /// <summary>Verifies an enclosing if guard with a constant comparison is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EnclosingIfGuardIsCleanAsync() =>
        VerifyNet90Async(
            """
            using System;

            public class C
            {
                public int M(int length)
                {
                    if (length <= 512)
                    {
                        Span<byte> buffer = stackalloc byte[length];
                        return buffer.Length;
                    }

                    return 0;
                }
            }
            """);

    /// <summary>Verifies a relational pattern guard is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RelationalPatternGuardIsCleanAsync() =>
        VerifyNet90Async(
            """
            using System;

            public class C
            {
                public int M(int length)
                {
                    if (length is > 0 and <= 512)
                    {
                        Span<byte> buffer = stackalloc byte[length];
                        return buffer.Length;
                    }

                    return 0;
                }
            }
            """);

    /// <summary>Verifies a Math.Min clamped length is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MinClampedLengthIsCleanAsync() =>
        VerifyNet90Async(
            """
            using System;

            public class C
            {
                public int M(int length)
                {
                    Span<char> buffer = stackalloc char[Math.Min(length, 64)];
                    return buffer.Length;
                }
            }
            """);

    /// <summary>Verifies a static readonly threshold length is treated as bounded.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StaticReadonlyLengthIsCleanAsync() =>
        VerifyNet90Async(
            """
            using System;

            public class C
            {
                private static readonly int Threshold = 512;

                public int M()
                {
                    Span<byte> buffer = stackalloc byte[Threshold];
                    return buffer.Length;
                }
            }
            """);

    /// <summary>Verifies a static getter that only returns a constant is treated as bounded, in each getter shape.</summary>
    /// <param name="property">The property declaration the length reads.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("public static int Length => DigestBytes;")]
    [Arguments("public static int Length { get => sizeof(ulong); }")]
    [Arguments("public static int Length { get { return 8; } }")]
    public Task ConstantReturningStaticGetterIsCleanAsync(string property) =>
        VerifyNet90Async($$"""
            using System;

            public static class C
            {
                private const int DigestBytes = sizeof(ulong);

                {{property}}

                public static int M()
                {
                    Span<byte> buffer = stackalloc byte[Length];
                    return buffer.Length;
                }
            }
            """);

    /// <summary>Verifies a constant-returning static getter declared in another file is treated as bounded.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConstantReturningStaticGetterInAnotherFileIsCleanAsync()
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90 };
        test.TestState.Sources.Add("""
            using System;

            public static class C
            {
                public static int M()
                {
                    Span<byte> buffer = stackalloc byte[Sizes.Length];
                    return buffer.Length;
                }
            }
            """);
        test.TestState.Sources.Add("""
            public static class Sizes
            {
                public static int Length => 8;
            }
            """);
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies static getters that are not pinned to one constant are still reported.</summary>
    /// <param name="property">The property declaration the length reads.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("public static int Length => _length;")]
    [Arguments("public static int Length { get; set; } = 8;")]
    [Arguments("public static int Length { get { _length++; return 8; } }")]
    [Arguments("public static int Length => Environment.ProcessorCount;")]
    public Task NonConstantStaticGetterIsReportedAsync(string property) =>
        VerifyNet90Async($$"""
            using System;

            public static class C
            {
                private static int _length = 8;

                {{property}}

                public static int M()
                {
                    Span<byte> buffer = {|PSH1009:stackalloc byte[Length]|};
                    return buffer.Length;
                }
            }
            """);

    /// <summary>Verifies an instance getter returning a constant is still reported, since only static getters are trusted.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InstanceGetterIsReportedAsync() =>
        VerifyNet90Async(
            """
            using System;

            public class C
            {
                public virtual int Length => 8;

                public int M()
                {
                    Span<byte> buffer = {|PSH1009:stackalloc byte[Length]|};
                    return buffer.Length;
                }
            }
            """);

    /// <summary>Runs a verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The test source.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyNet90Async(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, };
        await test.RunAsync(CancellationToken.None);
    }
}
