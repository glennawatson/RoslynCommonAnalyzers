// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyMutable = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2464EqualityOperatorOnMutableClassAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2464 identity-equality body recognition.</summary>
public class Sst2464EqualityOperatorOnMutableClassAnalyzerCoverageTests
{
    /// <summary>Checks operator bodies that are not an identity comparison are reported.</summary>
    /// <param name="body">The operator body text.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("{ var same = true; return same; }")]
    [Arguments("{ throw new System.NotSupportedException(); }")]
    [Arguments("=> left.Value == right.Value;")]
    [Arguments("=> (C)left == (C)right;")]
    [Arguments("=> (object)left.Value == (object)right.Value;")]
    [Arguments("=> ReferenceEquals(left, null);")]
    [Arguments("=> ReferenceEquals(left.Value, right.Value);")]
    [Arguments("=> ReferenceEquals(left, left);")]
    [Arguments("=> object.Equals(left, right);")]
    [Arguments("=> left.Value > 0;")]
    public Task NonIdentityBodiesAreReportedAsync(string body) =>
        VerifyMutable.VerifyAnalyzerAsync($$"""
            public class C
            {
                public int Value;

                public static bool operator {|SST2464:==|}(C left, C right) {{body}}

                public static bool operator !=(C left, C right) => !(left == right);

                public override bool Equals(object obj) => base.Equals(obj);

                public override int GetHashCode() => 0;
            }
            """);

    /// <summary>Checks identity bodies written in either operand order are clean.</summary>
    /// <param name="body">The operator body text.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("=> ReferenceEquals(right, left);")]
    [Arguments("=> ((object)right == (object)left);")]
    [Arguments("{ return ReferenceEquals(left, right); }")]
    public Task IdentityBodiesAreCleanAsync(string body) =>
        VerifyMutable.VerifyAnalyzerAsync($$"""
            public class C
            {
                public int Value;

                public static bool operator ==(C left, C right) {{body}}

                public static bool operator !=(C left, C right) => !(left == right);

                public override bool Equals(object obj) => base.Equals(obj);

                public override int GetHashCode() => 0;
            }
            """);

    /// <summary>Checks a same-named static helper that is not the object method does not count as identity equality.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LookalikeReferenceEqualsHelperIsReportedAsync() =>
        VerifyMutable.VerifyAnalyzerAsync("""
            public class C
            {
                public int Value;

                public static bool operator {|SST2464:==|}(C left, C right) => ReferenceEquals(left, right);

                public static bool operator !=(C left, C right) => !(left == right);

                public override bool Equals(object obj) => base.Equals(obj);

                public override int GetHashCode() => 0;

                private static bool ReferenceEquals(C first, C second) => first.Value == second.Value;
            }
            """);

    /// <summary>Checks an unresolved two-argument call in <c>operator ==</c> is still reported under error recovery.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task UnresolvedCallBodyIsReportedAsync()
    {
        const string Source = """
            public class C
            {
                public int Value;

                public static bool operator {|SST2464:==|}(C left, C right) => MissingHelper(left, right);

                public static bool operator !=(C left, C right) => !(left == right);

                public override bool Equals(object obj) => base.Equals(obj);

                public override int GetHashCode() => 0;
            }
            """;
        var test = new VerifyMutable.Test { CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
