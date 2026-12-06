// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.EmptyCodeAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the empty code rules, covering struct constructors and the blocks they inspect.</summary>
public class EmptyCodeAnalyzerCoverageTests
{
    /// <summary>Verifies an empty constructor is kept clean where a struct field initializer forces an explicit one.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StructWithInstanceFieldInitializerNeedsItsConstructorAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public struct S
            {
                public int X = 1;

                public S() { }
            }
            """);

    /// <summary>Verifies an empty constructor is kept clean where a struct property initializer forces an explicit one.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StructWithInstancePropertyInitializerNeedsItsConstructorAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public struct S
            {
                public int X { get; set; } = 1;

                public S() { }
            }
            """);

    /// <summary>Verifies an empty constructor is reported when the struct has only static, constant or uninitialized members.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StructWithoutInstanceInitializersReportsItsConstructorAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public struct S
            {
                public static int Shared = 1;

                public static int Count { get; set; } = 1;

                private const int Limit = 1;

                public int Y;

                public {|SST1433:S|}() { }
            }
            """);

    /// <summary>Verifies an empty block nested directly in another block is reported as free-standing, not as an empty loop or guard body.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EmptyBlockNestedInBlockIsFreeStandingAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void M()
                {
                    {|SST1138:{
                    }|}
                }
            }
            """);

    /// <summary>Verifies a comment before the closing brace documents an empty loop body.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CommentBeforeClosingBraceDocumentsEmptyLoopAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void M(bool flag)
                {
                    while (flag)
                    {
                        // intentionally empty
                    }
                }
            }
            """);

    /// <summary>Verifies a trailing comment on the opening brace documents an empty loop and a record class reports its redundant constructor.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CommentAfterOpeningBraceAndRecordClassConstructorAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public record R
            {
                public {|SST1433:R|}() { }
            }

            public class C
            {
                public void M(bool flag)
                {
                    while (flag)
                    { // intentionally empty
                    }
                }
            }
            """);
}
