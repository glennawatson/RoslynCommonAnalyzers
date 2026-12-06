// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyIncrement = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2284UseIncrementOperatorAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for user-defined stepping operators in <see cref="Sst2284UseIncrementOperatorAnalyzer"/>.</summary>
public class Sst2284UseIncrementOperatorAnalyzerCoverageTests
{
    /// <summary>Verifies a user type that declares the decrement operator is reported for a subtract-one assignment.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserDefinedDecrementIsReportedAsync() => VerifyIncrement.VerifyAnalyzerAsync(
            """
            internal struct Counter
            {
                public static Counter operator --(Counter value) => value;

                public static Counter operator -(Counter value, int amount) => value;
            }

            internal class C
            {
                public void M(Counter counter)
                {
                    {|SST2284:counter -= 1|};
                }
            }
            """);

    /// <summary>Verifies a user type with only the decrement operator is left alone for an add-one assignment.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MissingIncrementOperatorIsCleanAsync() => VerifyIncrement.VerifyAnalyzerAsync(
            """
            internal struct Counter
            {
                public int op_Increment;

                public void op_Decrement() { }

                public static Counter operator -(Counter value, int amount) => value;

                public static Counter operator +(Counter value, int amount) => value;
            }

            internal class C
            {
                public void M(Counter counter)
                {
                    counter += 1;
                    counter -= 1;
                }
            }
            """);
}
