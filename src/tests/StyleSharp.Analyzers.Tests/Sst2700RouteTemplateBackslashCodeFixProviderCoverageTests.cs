// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2700 code fix against attribute arguments and diagnostics with no string template.</summary>
public class Sst2700RouteTemplateBackslashCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2700";

    /// <summary>Checks the fix ignores diagnostics that are not on a string literal template.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { int F = [|1|]; }")]
    [Arguments("class C { [Route([|Template = Value|])] void M() { } }")]
    public Task NonTemplateTargetIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2700RouteTemplateBackslashCodeFixProvider>(markedSource, DiagnosticId);

    /// <summary>Checks the fix rewrites the template when the diagnostic covers the whole attribute argument.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NamedAttributeArgumentTemplateIsRewrittenAsync() => StaleDiagnosticCodeFixProbe.AssertAppliedAsync<Sst2700RouteTemplateBackslashCodeFixProvider>(
            """class C { [Route([|Template = "a\\b"|])] void M() { } }""",
            DiagnosticId,
            """class C { [Route(Template = "a/b")] void M() { } }""");
}
