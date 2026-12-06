// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2426 code fix against diagnostics that do not point at a typed parameter.</summary>
public class Sst2426OverrideChangesParamsCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2426";

    /// <summary>Checks the fix ignores diagnostics outside a parameter and parameters that have no type.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { void M() { System.Action<int> f = [|a|] => { }; } }")]
    public Task DiagnosticWithoutTypedParameterIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2426OverrideChangesParamsCodeFixProvider>(markedSource, DiagnosticId);

    /// <summary>Checks the toggle skips other modifiers, adding <c>params</c> after them and removing only <c>params</c>.</summary>
    /// <param name="parameterText">The parameter as written.</param>
    /// <param name="expected">The toggled parameter.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("this int[] items", "this params int[] items")]
    [Arguments("this params int[] items", "this int[] items")]
    public async Task ToggleKeepsOtherModifiersAsync(string parameterText, string expected)
    {
        var parameter = SyntaxFactory.ParseParameterList($"({parameterText})").Parameters[0];

        var toggled = Sst2426OverrideChangesParamsCodeFixProvider.Toggle(parameter, parameter.Type!);

        await Assert.That(toggled.ToFullString()).IsEqualTo(expected);
    }
}
