// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1416NoPublicOnInternalTypeAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the member kinds <see cref="Sst1416NoPublicOnInternalTypeAnalyzer"/> inspects (SST1416).</summary>
public class Sst1416NoPublicOnInternalTypeAnalyzerCoverageTests
{
    /// <summary>Verifies public fields, constructors, events and indexers on an internal type are judged by whether they implement an interface.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PublicMembersOfEveryKindOnInternalTypeAreJudgedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            internal interface IThing
            {
                event System.EventHandler Changed;

                int this[int index] { get; }

                int Count { get; }
            }

            internal class Thing : IThing
            {
                {|SST1416:public|} int Field;

                {|SST1416:public|} Thing()
                {
                }

                public event System.EventHandler Changed { add { } remove { } }

                public int this[int index] => index;

                public int Count => 0;

                {|SST1416:public|} event System.EventHandler Other { add { } remove { } }

                {|SST1416:public|} int this[int first, int second] => first + second;

                public class Nested
                {
                }
            }
            """);

    /// <summary>Verifies a public type nested in an internal type is treated as not effectively public.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PublicTypeNestedInInternalTypeIsJudgedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            internal class Outer
            {
                public class Inner
                {
                    {|SST1416:public|} int Value;
                }
            }
            """);
}
