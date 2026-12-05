// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1018RedundantParamsArrayAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the less common shapes <see cref="Psh1018RedundantParamsArrayAnalyzer"/> inspects.</summary>
public class Psh1018RedundantParamsArrayAnalyzerCoverageTests
{
    /// <summary>Verifies a multi-dimensional array creation is not treated as a params array.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MultiDimensionalArrayIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void Log(params object[] args)
                {
                }

                public void M() => Log(new object[,] { { 1 } });
            }
            """);

    /// <summary>Verifies a sized array without an initializer is clean, whether the size is a literal or not.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SizedArrayWithoutInitializerIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void Log(params object[] args)
                {
                }

                public void M(int count)
                {
                    Log(new object[3]);
                    Log(new object[count]);
                }
            }
            """);

    /// <summary>Verifies a plain method call returning an array is not mistaken for the empty-array factory.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ArrayReturningCallsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public static class Helper
            {
                public static object[] Make() => new object[1];

                public static object[] MakeOf<T>() => new object[1];
            }

            public class C
            {
                public void Log(params object[] args)
                {
                }

                public object[] Local() => new object[1];

                public object[] LocalOf<T>() => new object[1];

                public void M()
                {
                    Log(Local());
                    Log(Helper.Make());
                    Log(LocalOf<int>());
                    Log(Helper.MakeOf<int>());
                }
            }
            """);

    /// <summary>Verifies an unqualified <c>Empty&lt;T&gt;()</c> reached through a static using is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnqualifiedEmptyThroughStaticUsingIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using static System.Array;

            public class C
            {
                public void Log(params object[] args)
                {
                }

                public void M() => Log({|PSH1018:Empty<object>()|});
            }
            """);

    /// <summary>Verifies a user-defined <c>Empty&lt;T&gt;()</c> is not the shared empty-array factory.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserDefinedEmptyFactoryIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public static class Other
            {
                public static T[] Empty<T>() => new T[1];
            }

            public class C
            {
                public void Log(params object[] args)
                {
                }

                public void M() => Log(Other.Empty<object>());
            }
            """);

    /// <summary>Verifies an array passed in the expanded form of a longer params method is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ArrayInExpandedFormWithOptionalLeadingParameterIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void Log(object prefix = null, params object[] args)
                {
                }

                public void M() => Log(new object[0]);
            }
            """);
}
