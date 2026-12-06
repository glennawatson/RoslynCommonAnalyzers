// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyOverloads = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1218OverloadsGroupedAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the placement keywords compared by <see cref="Sst1218OverloadsGroupedAnalyzer"/>.</summary>
public class Sst1218OverloadsGroupedAnalyzerCoverageTests
{
    /// <summary>Verifies separated overloads are reported for protected, internal and static families.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SeparatedOverloadsAreReportedForEveryPlacementAsync() => VerifyOverloads.VerifyAnalyzerAsync(
            """
            public class C
            {
                protected void A(int value) { }

                public void Z() { }

                protected void {|SST1218:A|}(string value) { }

                internal void B(int value) { }

                public void Y() { }

                internal void {|SST1218:B|}(string value) { }

                private static void S(int value) { }

                public void X() { }

                private static void {|SST1218:S|}(string value) { }

                public virtual void V(int value) { }

                public void W() { }

                public virtual void {|SST1218:V|}(string value) { }
            }
            """);
}
