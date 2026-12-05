// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2422 code fix against diagnostics that no longer match a getter read.</summary>
public class Sst2422BackingFieldMismatchCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2422";

    /// <summary>Checks the fix ignores a diagnostic that carries a setter field but has no getter read to repoint.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <param name="field">The setter field stored on the diagnostic, or <see langword="null"/>.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("class C { int _f; int P { set { [|_f = value|]; } } }", "_f")]
    [Arguments("class C { int _f; int P => [|_f|]; }", "_f")]
    [Arguments("class C { int _f; int P { [|get;|] set; } }", "_f")]
    [Arguments("class C { int _f; int P { [|get|] { return _f; } set { _f = value; } } }", null)]
    public async Task DiagnosticWithoutGetterReadIsIgnoredAsync(string markedSource, string? field)
    {
        var properties = ImmutableDictionary<string, string?>.Empty.Add(Sst2422BackingFieldMismatchAnalyzer.SetterFieldKey, field);
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2422BackingFieldMismatchCodeFixProvider>(markedSource, DiagnosticId, properties);
    }

    /// <summary>Checks the fix ignores a diagnostic that has no setter field property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticWithoutSetterFieldIsIgnoredAsync() => StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2422BackingFieldMismatchCodeFixProvider>(
            "class C { int _f; int P { get { return [|_f|]; } set { _f = value; } } }",
            DiagnosticId);
}
