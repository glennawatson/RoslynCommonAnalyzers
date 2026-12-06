// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1483VirtualCallInConstructorAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the body forms, patterns, events and records <see cref="Sst1483VirtualCallInConstructorAnalyzer"/> walks (SST1483).</summary>
public class Sst1483VirtualCallInConstructorAnalyzerCoverageTests
{
    /// <summary>Verifies a property pattern in the constructor does not report the member name it matches.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PropertyPatternNameIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public virtual int Value => 1;

                public C()
                {
                    if (this is { Value: 1 })
                    {
                    }
                }
            }
            """);

    /// <summary>Verifies an expression-bodied constructor is walked.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExpressionBodiedConstructorIsWalkedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public virtual void Run()
                {
                }

                public C(int value) => {|SST1483:Run|}();
            }
            """);

    /// <summary>Verifies a constructor with no body declares nothing to walk.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConstructorWithoutBodyIsCleanAsync() =>
        new Verify.Test
        {
            TestCode = """
                public class C
                {
                    public extern C(string value);
                }
                """,
            CompilerDiagnostics = CompilerDiagnostics.None,
        }.RunAsync(CancellationToken.None);

    /// <summary>Verifies events are judged by whether a subscription dispatches through an accessor.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EventSubscriptionsAreJudgedByTheirAccessorsAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public abstract class C
            {
                public virtual event EventHandler FieldLike;

                public virtual event EventHandler Accessors { add { } remove { } }

                public abstract event EventHandler Abstract;

                public virtual void Run()
                {
                }

                protected C()
                {
                    FieldLike += Handler;
                    FieldLike = Handler;
                    _ = FieldLike;
                    EventHandler local = Handler;
                    local += FieldLike;
                    {|SST1483:Accessors|} += Handler;
                    {|SST1483:Accessors|} -= Handler;
                    {|SST1483:Abstract|} += Handler;
                    Action method = Run;
                    method();
                }

                private void Handler(object sender, EventArgs e)
                {
                }
            }
            """);

    /// <summary>Verifies a with initializer in a record constructor follows only the assigned values.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RecordWithInitializerFollowsValuesAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public record class R(int X)
            {
                public virtual int Value => 1;

                public R(string text)
                    : this(0)
                {
                    var copy = this with { X = {|SST1483:Value|} };
                }
            }

            public record struct S(int X)
            {
                public S(string text)
                    : this(1)
                {
                }
            }
            """);

    /// <summary>Verifies a malformed with-initializer element without an assignment still walks the expression.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MalformedWithInitializerElementIsWalkedAsync() =>
        new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                public sealed class Box
                {
                    public int X { get; set; }
                }

                public class Holder
                {
                    public virtual int Value => 1;

                    public Holder()
                    {
                        var box = new Box { X = 1, (Value) };
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
