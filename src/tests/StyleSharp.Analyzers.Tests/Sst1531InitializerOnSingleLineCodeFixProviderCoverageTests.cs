// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1531 code fix for tokens outside an initializer and for initializers that hold a comment.</summary>
public class Sst1531InitializerOnSingleLineCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the diagnostic.</summary>
    private const string DiagnosticId = "SST1531";

    /// <summary>Verifies no change is made for a token outside an initializer or an initializer with a comment on its own line.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class|] C { }")]
    [Arguments("class C { int P; void M() { var a = new C\n[|{|] // c\nP = 1 }; } }")]
    public async Task UncollapsibleInitializerIsIgnoredAsync(string markedSource)
    {
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            Sst1531InitializerOnSingleLineCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }
}
