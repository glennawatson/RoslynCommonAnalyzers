// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2234NullableShorthandAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the position and symbol checks of <see cref="Sst2234NullableShorthandAnalyzer"/> (SST2234).</summary>
public class Sst2234NullableShorthandAnalyzerCoverageTests
{
    /// <summary>Verifies a user-defined generic named Nullable is not reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserDefinedNullableIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class Nullable<T>
            {
            }

            public class C
            {
                public Nullable<int> Field;
            }
            """);

    /// <summary>Verifies a Nullable name used as a member access qualifier or in a using alias is not reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task QualifierAndUsingAliasPositionsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using MaybeInt = System.Nullable<int>;

            public class C
            {
                public bool M() => System.Nullable<int>.Equals(1, 2);
            }
            """);

    /// <summary>Verifies non-nameof argument positions still evaluate the surrounding construct.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonNameofArgumentPositionsAreEvaluatedAsync() =>
        new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                public class C
                {
                    public int this[object key] => 0;

                    public void Call(object value) { _ = value; }

                    public void M()
                    {
                        _ = nameof(System.Nullable<int>);
                        _ = this[System.{|SST2234:Nullable<int>|}];
                        this.Call(System.{|SST2234:Nullable<int>|});
                        Call(System.{|SST2234:Nullable<int>|});
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
