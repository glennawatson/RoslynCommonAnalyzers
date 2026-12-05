// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1495ReferenceEqualityOnValueEqualTypeAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the Equals override detection of <see cref="Sst1495ReferenceEqualityOnValueEqualTypeAnalyzer"/> (SST1495).</summary>
public class Sst1495ReferenceEqualityOnValueEqualTypeAnalyzerCoverageTests
{
    /// <summary>Verifies Equals members that are not an override of Equals(object) do not mark a type as value-equal.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonObjectEqualsMembersAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class Typed
            {
                public bool Equals(Typed other) => true;
            }

            public class Base
            {
                public virtual bool Equals(int value) => true;
            }

            public class Derived : Base
            {
                public override bool Equals(int value) => false;
            }

            public class C
            {
                public bool M(Typed a, Typed b, Derived c, Derived d) => a == b || c != d;
            }
            """);

    /// <summary>Verifies an inherited Equals override is reported unless an equality operator is defined.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InheritedEqualsOverrideIsReportedUnlessOperatorExistsAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class Value
            {
                public override bool Equals(object obj) => true;

                public override int GetHashCode() => 1;
            }

            public class Special : Value
            {
            }

            public class WithOperator
            {
                public override bool Equals(object obj) => true;

                public override int GetHashCode() => 1;

                public static bool operator ==(WithOperator left, WithOperator right) => true;

                public static bool operator !=(WithOperator left, WithOperator right) => false;
            }

            public class C
            {
                public bool M(Special a, Special b) => {|SST1495:a == b|};

                public bool N(WithOperator a, WithOperator b) => a == b;
            }
            """);
}
