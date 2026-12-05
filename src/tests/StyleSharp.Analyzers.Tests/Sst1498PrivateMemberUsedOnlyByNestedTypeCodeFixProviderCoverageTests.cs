// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1498 code fix when the reported member cannot be moved mechanically.</summary>
public class Sst1498PrivateMemberUsedOnlyByNestedTypeCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix offers nothing for a member it leaves to a human.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M() { } class N { void P(C c) { c.M(); } } }", "void M()")]
    [Arguments("class C { static void M() { } static void M(int x) { } class N { void P() { M(); } } }", "void M()")]
    [Arguments("class C { static void M() { } class N : System.Exception { void P() { M(); } } }", "void M()")]
    [Arguments("class C { static void M() { } partial class N { void P() { M(); } } }", "void M()")]
    [Arguments("class C { static void M() { } class N { void M2() { } void P() { C.M(); } } }", "void M()")]
    [Arguments("class C { static int F = 1; class N { int P() => F; } }", "F")]
    public Task UnmovableMemberRegistersNoFixAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst1498PrivateMemberUsedOnlyByNestedTypeCodeFixProvider>("SST1498", source, target);
}
