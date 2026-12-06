// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2263 code fix when the reported loop has no hoistable leading break.</summary>
public class Sst2263HoistLoopConditionCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a loop, or on a loop whose shape cannot be hoisted.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M(bool b) { while (b) { } } }", "while (b) { }")]
    [Arguments("class C { void M() { while (true) M(); } }", "while (true) M();")]
    [Arguments("class C { void M() { for (;;) { } } }", "for (;;) { }")]
    [Arguments("class C { void M() { for (;;) M(); } }", "for (;;) M();")]
    [Arguments("class C { void M(int i) { for (i = 0; ;) { } } }", "for (i = 0; ;) { }")]
    [Arguments("class C { void M(int i) { for (; ; i++) { } } }", "for (; ; i++) { }")]
    [Arguments("class C { void M(bool b) { for (; b;) { } } }", "for (; b;) { }")]
    [Arguments("class C { void M() { for (int i = 0; ;) { } } }", "for (int i = 0; ;) { }")]
    [Arguments("class C { void M(bool b) { while (true) { if (b) { M(); } M(); } } }", "while (true) { if (b) { M(); } M(); }")]
    [Arguments("class C { void M(bool b) { while (true) { if (b) { M(); } else M(); } } }", "while (true) { if (b) { M(); } else M(); }")]
    [Arguments("class C { void M(bool b) { while (true) { if (b) { M(); } else { M(); } } } }", "while (true) { if (b) { M(); } else { M(); } }")]
    [Arguments("class C { void M(bool b) { while (true) { if (b) { M(); } else { M(); M(); } } } }", "while (true) { if (b) { M(); } else { M(); M(); } }")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2263HoistLoopConditionCodeFixProvider>("SST2263", source, target);
}
