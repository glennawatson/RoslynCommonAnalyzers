// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;

using VerifyInParameter = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1003InParameterWithNonReadonlyStructAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Unit tests for PSH1003 ('in' parameters should use readonly structs).</summary>
public class InParameterWithNonReadonlyStructAnalyzerUnitTest
{
    /// <summary>Verifies an <c>in</c> parameter of a mutable struct is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InParameterOfMutableStructReportedAsync() =>
        VerifyNet90Async(
            """
            public struct Point
            {
                public int X;
            }

            public static class C
            {
                public static int M(in Point {|PSH1003:point|}) => point.X;
            }
            """);

    /// <summary>Verifies the diagnostic describes a possible copy even when a readonly getter cannot cause one.</summary>
    /// <param name="modifier">The getter modifier, if any.</param>
    /// <param name="cancellationToken">The test cancellation token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("readonly ")]
    [Arguments("")]
    public async Task MutableStructGetterReportsPossibleCopyAsync(string modifier, CancellationToken cancellationToken)
    {
        var test = new VerifyInParameter.Test
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            TestCode = $$"""
                public ref struct Buffer
                {
                    private int _count;

                    public int Count { {{modifier}}get => _count; private set => _count = value; }

                    public void Reset() => Count = 0;
                }

                public static class Reader
                {
                    public static int Read(scoped in Buffer {|#0:buffer|}) => buffer.Count;
                }
                """,
        };
        test.ExpectedDiagnostics.Add(VerifyInParameter.Diagnostic().WithLocation(0).WithMessage(
            "'buffer' is passed by readonly reference, but 'Buffer' is not a readonly struct; calling a non-readonly member can copy it"));

        await test.RunAsync(cancellationToken);
    }

    /// <summary>Verifies an <c>in</c> parameter of a readonly struct is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InParameterOfReadonlyStructIsCleanAsync() =>
        VerifyNet90Async(
            """
            public readonly struct Point
            {
                public readonly int X;
            }

            public static class C
            {
                public static int M(in Point point) => point.X;
            }
            """);

    /// <summary>Verifies an <c>in</c> parameter of a primitive type is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InParameterOfPrimitiveIsCleanAsync() =>
        VerifyNet90Async(
            """
            public static class C
            {
                public static int M(in int value) => value;
            }
            """);

    /// <summary>Verifies a C# 12 <c>ref readonly</c> parameter of a mutable struct is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RefReadonlyParameterOfMutableStructReportedAsync() =>
        VerifyNet90Async(
            """
            public struct Point
            {
                public int X;
            }

            public static class C
            {
                public static int M(ref readonly Point {|PSH1003:point|}) => point.X;
            }
            """);

    /// <summary>Verifies a by-value parameter of a mutable struct is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ByValueMutableStructParameterIsCleanAsync() =>
        VerifyNet90Async(
            """
            public struct Point
            {
                public int X;
            }

            public static class C
            {
                public static int M(Point point) => point.X;
            }
            """);

    /// <summary>Verifies an <c>in</c> parameter of an enum type is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InParameterOfEnumIsCleanAsync() =>
        VerifyNet90Async(
            """
            public enum Color
            {
                Red
            }

            public static class C
            {
                public static Color M(in Color color) => color;
            }
            """);

    /// <summary>Verifies an <c>in</c> parameter of a reference type is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InParameterOfReferenceTypeIsCleanAsync() =>
        VerifyNet90Async(
            """
            public static class C
            {
                public static int M(in string value) => value.Length;
            }
            """);

    /// <summary>Runs an analyzer verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyNet90Async(string source)
    {
        var test = new VerifyInParameter.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
