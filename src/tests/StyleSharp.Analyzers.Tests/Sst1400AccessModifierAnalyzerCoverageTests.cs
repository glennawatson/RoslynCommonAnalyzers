// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1400AccessModifierAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the member kinds <see cref="Sst1400AccessModifierAnalyzer"/> decides on (SST1400).</summary>
public class Sst1400AccessModifierAnalyzerCoverageTests
{
    /// <summary>Verifies properties, events and indexers without a modifier are reported, and the exempt shapes are not.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MembersWithoutModifiersAreReportedAndExemptShapesAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public interface IContract
            {
                int Value { get; }

                event System.EventHandler Changed;

                int this[int index] { get; }

                void Run();
            }

            public partial class C : IContract
            {
                static C()
                {
                }

                partial void Hook();

                int {|SST1400:Property|} { get; set; }

                event System.EventHandler {|SST1400:Occurred|} { add { } remove { } }

                int {|SST1400:this|}[int index, int other] => index + other;

                int IContract.Value => 0;

                event System.EventHandler IContract.Changed { add { } remove { } }

                int IContract.this[int index] => index;

                void IContract.Run()
                {
                }
            }
            """);

    /// <summary>Verifies a top-level type without a modifier is reported as defaulting to internal.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TopLevelTypeWithoutModifierIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            namespace Sample
            {
                class {|SST1400:InNamespace|}
                {
                }
            }

            class {|SST1400:C|}
            {
            }
            """);
}
