// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1013Utf8SpanPropertyCodeFixProvider"/> field selection and spelling.</summary>
public class Psh1013Utf8SpanPropertyCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any field registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutFieldIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1013Utf8SpanPropertyCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a field that is not a UTF-8 literal array registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FieldWithoutUtf8SourceIsIgnoredAsync()
    {
        const string Field = "private static readonly byte[] P = new byte[1];";
        const string Source = $"class C {{ {Field} }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1013Utf8SpanPropertyCodeFixProvider>(Source, Field);
    }

    /// <summary>Verifies the span type is fully qualified when System is not imported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnimportedSystemUsesQualifiedSpanAsync()
    {
        const string Field = "private static readonly byte[] P = \"ab\"u8.ToArray();";
        const string Source = $"class C {{ {Field} }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1013Utf8SpanPropertyCodeFixProvider>(Source, Field);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { private static global::System.ReadOnlySpan<byte> P => \"ab\"u8; }");
    }
}
