// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1499 code fix when the field cannot take the readonly keyword.</summary>
public class Sst1499MutableStaticFieldCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix offers nothing when the field is not eligible or is written somewhere a readonly field could not be.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { static volatile int F; }", "F")]
    [Arguments("class C { static readonly int F; }", "F")]
    [Arguments("struct S { public int X; } class C { static S F; }", "F")]
    [Arguments("class A { static int F; } class B { static B() { A.F = 1; } }", "F")]
    [Arguments("class A { static int F; static A() { System.Action a = () => F = 1; } }", "F")]
    [Arguments("class A { static int F; void M() { F++; } }", "F")]
    public Task IneligibleFieldRegistersNoFixAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst1499MutableStaticFieldCodeFixProvider>("SST1499", source, target);
}
