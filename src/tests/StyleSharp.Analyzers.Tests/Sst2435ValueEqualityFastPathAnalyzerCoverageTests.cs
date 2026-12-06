// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;

using VerifyFastPath = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2435ValueEqualityFastPathAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2435 fast-path detection shapes.</summary>
public class Sst2435ValueEqualityFastPathAnalyzerCoverageTests
{
    /// <summary>The shared base type whose equality is value based.</summary>
    private const string BaseType = """
        public class Base
        {
            public override bool Equals(object obj) => true;

            public override int GetHashCode() => 0;
        }
        """;

    /// <summary>Checks a parenthesized base call used as an early-out guard is still reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ParenthesizedGuardIsReportedAsync() =>
        VerifyFastPath.VerifyAnalyzerAsync($$"""
            {{BaseType}}

            public class Derived : Base
            {
                public override bool Equals(object obj)
                {
                    if (({|SST2435:base.Equals(obj)|}))
                    {
                        return true;
                    }

                    return false;
                }

                public override int GetHashCode() => 1;
            }
            """);

    /// <summary>Checks a guard whose body is a bare return statement is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnbracedReturnTrueIsReportedAsync() =>
        VerifyFastPath.VerifyAnalyzerAsync($$"""
            {{BaseType}}

            public class Derived : Base
            {
                public override bool Equals(object obj)
                {
                    if ({|SST2435:base.Equals(obj)|}) return true;
                    return false;
                }

                public override int GetHashCode() => 1;
            }
            """);

    /// <summary>Checks guard bodies that are not a single return of true are clean.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GuardBodiesThatDoNotReturnTrueAreCleanAsync() =>
        VerifyFastPath.VerifyAnalyzerAsync($$"""
            {{BaseType}}

            public class Derived : Base
            {
                private int _count;

                public override bool Equals(object obj)
                {
                    if (base.Equals(obj)) { _count++; }
                    if (base.Equals(obj)) { return false; }
                    if (base.Equals(obj)) { return _count == 0; }
                    if (base.Equals(obj)) { _count++; return true; }
                    if (base.Equals(obj)) _count++;
                    return ReferenceEquals(this, obj);
                }

                public override int GetHashCode() => 1;
            }
            """);

    /// <summary>Checks a base call in a lambda, a property or a plain conditional is clean.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonMethodScopesAreCleanAsync() =>
        VerifyFastPath.VerifyAnalyzerAsync($$"""
            using System;

            {{BaseType}}

            public class Derived : Base
            {
                public bool Property => base.Equals(this) || true;

                public override bool Equals(object obj)
                {
                    Func<bool> local = () => base.Equals(obj) || false;
                    var result = base.Equals(obj) && local();
                    return result;
                }

                public override int GetHashCode() => 1;
            }
            """);

    /// <summary>Checks a base call in top-level code, outside every member and type, is clean.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task TopLevelBaseCallIsCleanAsync()
    {
        var test = new VerifyFastPath.Test { TestCode = "_ = base.Equals(1) || true;", CompilerDiagnostics = CompilerDiagnostics.None };
        test.TestState.OutputKind = OutputKind.ConsoleApplication;
        await test.RunAsync(CancellationToken.None);
    }
}
