// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2436 code fix against diagnostics that do not point at a fixable event argument.</summary>
public class Sst2436NullEventRaiseCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2436";

    /// <summary>Checks the fix ignores arguments it cannot replace.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { void M(int[] a) { var x = a[[|0|]]; } }")]
    [Arguments("class C { void M(System.Action<object, int, int> h) { h(null, null, [|null|]); } }")]
    [Arguments("class C { void M(System.Action<object, int> h) { h(null, [|null|]); } }")]
    [Arguments("class C { C(object a, object b) { } void M() { new C(null, [|null|]); } }")]
    [Arguments("class C { C(object a, object b) { } void M() { new C([|null|], null); } }")]
    [Arguments("class C { event System.EventHandler Changed; void M() { Changed([|null|], System.EventArgs.Empty); } }")]
    [Arguments("class C { event System.Func<object, System.EventArgs, string> Changed; void M() { _ = Changed?.Invoke([|null|], System.EventArgs.Empty).Length; } }")]
    public Task UnfixableArgumentIsIgnoredAsync(string markedSource) => StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2436NullEventRaiseCodeFixProvider>(markedSource, DiagnosticId);
}
