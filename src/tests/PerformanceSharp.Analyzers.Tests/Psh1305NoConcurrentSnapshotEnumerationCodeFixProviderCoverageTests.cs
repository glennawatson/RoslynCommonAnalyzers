// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1305NoConcurrentSnapshotEnumerationCodeFixProvider"/> loop shapes.</summary>
public class Psh1305NoConcurrentSnapshotEnumerationCodeFixProviderCoverageTests
{
    /// <summary>The imports every source in this class starts with.</summary>
    private const string Imports = "using System.Collections.Concurrent; ";

    /// <summary>Verifies a target that is not a member access registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonMemberAccessTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1305NoConcurrentSnapshotEnumerationCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a member access outside a foreach registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MemberAccessOutsideForEachIsIgnoredAsync()
    {
        const string? source = $"{Imports}class C {{ object M(ConcurrentDictionary<int, int> d) => d.Keys; }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1305NoConcurrentSnapshotEnumerationCodeFixProvider>(source, "d.Keys");
    }

    /// <summary>Verifies a foreach with an explicit element type registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ForEachWithExplicitTypeIsIgnoredAsync()
    {
        const string? source = $"{Imports}class C {{ void M(ConcurrentDictionary<int, int> d) {{ foreach (int k in d.Keys) {{ }} }} }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1305NoConcurrentSnapshotEnumerationCodeFixProvider>(source, "d.Keys");
    }

    /// <summary>Verifies a foreach over a member that is not a snapshot property registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ForEachOverOtherMemberIsIgnoredAsync()
    {
        const string? source = $"{Imports}class C {{ void M(ConcurrentDictionary<int, int> d) {{ foreach (var k in d.Count) {{ }} }} }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1305NoConcurrentSnapshotEnumerationCodeFixProvider>(source, "d.Count");
    }

    /// <summary>Verifies Keys and Values loops become deconstructing loops over the dictionary.</summary>
    /// <param name="member">The snapshot property.</param>
    /// <param name="expected">The deconstruction the fixed document contains.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("Keys", "(k, _)")]
    [Arguments("Values", "(_, k)")]
    public async Task SnapshotLoopBecomesDeconstructionAsync(string member, string expected)
    {
        var target = $"d.{member}";
        var source = $"{Imports}class C {{ void M(ConcurrentDictionary<int, int> d) {{ foreach (var k in {target}) {{ }} }} }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1305NoConcurrentSnapshotEnumerationCodeFixProvider>(source, target);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).Contains(expected);
    }

    /// <summary>Verifies a compilation with no core library, and so no key/value pair type, cannot use the deconstruction rewrite.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CompilationWithoutPairTypeCannotDeconstructAsync()
    {
        var compilation = Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create("NoCoreLibrary");
        await Assert.That(Psh1305NoConcurrentSnapshotEnumerationCodeFixProvider.PairSupportsDeconstruct(compilation)).IsFalse();
    }
}
