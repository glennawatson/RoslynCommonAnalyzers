// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2711 code fix against types that already declare other members and a name clash.</summary>
public class Sst2711AsyncVoidLifecycleOverrideCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2711";

    /// <summary>Checks the fix ignores a method whose Task-returning name is already declared as a method or property.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { void [|OnInit|]() { } int OnInitAsync { get; } }")]
    [Arguments("class C { void [|OnInit|]() { } void OnInitAsync() { } }")]
    public Task ClashingOrMissingTargetIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2711AsyncVoidLifecycleOverrideCodeFixProvider>(markedSource, DiagnosticId);

    /// <summary>Checks the fix renames the method when the type also holds a field and a property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MethodIsRenamedBesideOtherMembersAsync() => StaleDiagnosticCodeFixProbe.AssertAppliedAsync<Sst2711AsyncVoidLifecycleOverrideCodeFixProvider>(
            "class C { int field; int P { get; } void [|OnInit|]() { } }",
            DiagnosticId,
            "class C { int field; int P { get; } global::System.Threading.Tasks.Task OnInitAsync() { } }");
}
