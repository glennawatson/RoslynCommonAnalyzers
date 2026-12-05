// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1114FreezeStaticLookupsCodeFixProvider"/> declarations it must leave alone.</summary>
public class Psh1114FreezeStaticLookupsCodeFixProviderCoverageTests
{
    /// <summary>The imports every source in this class starts with.</summary>
    private const string Imports = "using System; using System.Collections.Generic; ";

    /// <summary>Verifies a diagnostic that is not on a variable declarator registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutDeclaratorIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1114FreezeStaticLookupsCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies declarators that are not generic lookup fields with a creation initializer register nothing and edit nothing.</summary>
    /// <param name="member">The member declaration text.</param>
    /// <param name="target">The declarator text the diagnostic points at.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("void M() { Dictionary<string, int> d = new(); }", "d = new()")]
    [Arguments("object o = new();", "o = new()")]
    [Arguments("Dictionary<string, int> d = Make(); static Dictionary<string, int> Make() => null;", "d = Make()")]
    [Arguments("List<int> l = new();", "l = new()")]
    public async Task NonLookupDeclaratorsAreIgnoredAsync(string member, string target)
    {
        var source = $"{Imports}class C {{ {member} }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1114FreezeStaticLookupsCodeFixProvider>(source, target);
    }

    /// <summary>Verifies a dictionary field without the frozen import is rewritten with fully qualified names and keeps its comparer.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnimportedDictionaryUsesQualifiedFrozenNamesAsync()
    {
        const string Target = "D = new(comparer: StringComparer.Ordinal)";
        const string? source = $"{Imports}class C {{ static readonly Dictionary<string, int> {Target}; }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1114FreezeStaticLookupsCodeFixProvider>(source, Target);
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: the comma spacing between the two ToFrozenDictionary arguments; the expected text assumes ", ".
        const string Expected =
            "using System; using System.Collections.Generic; class C { static readonly global::System.Collections.Frozen.FrozenDictionary<string, int> D = "
            + "global::System.Collections.Frozen.FrozenDictionary.ToFrozenDictionary(new Dictionary<string, int>(comparer: StringComparer.Ordinal), StringComparer.Ordinal); }";
        await Assert.That(results[0]).IsEqualTo(Expected);
    }
}
