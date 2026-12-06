// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1225UseEncodingGetStringCodeFixProvider"/> targets.</summary>
public class Psh1225UseEncodingGetStringCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an object creation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonCreationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1225UseEncodingGetStringCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a creation that does not wrap a decode call registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CreationWithoutDecodeCallIsIgnoredAsync()
    {
        const string Source = "class C { string M() => new string('a', 3); }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1225UseEncodingGetStringCodeFixProvider>(Source, "new string('a', 3)");
    }

    /// <summary>Verifies no fix is offered when the decoder has <c>GetChars</c> but no matching <c>GetString</c>.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DecoderWithoutGetStringIsIgnoredAsync()
    {
        const string Creation = "new string(decoder.GetChars(bytes))";
        const string Source = $"class D {{ public char[] GetChars(byte[] bytes) => new char[0]; }} class C {{ string M(D decoder, byte[] bytes) => {Creation}; }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1225UseEncodingGetStringCodeFixProvider>(Source, Creation);
    }
}
