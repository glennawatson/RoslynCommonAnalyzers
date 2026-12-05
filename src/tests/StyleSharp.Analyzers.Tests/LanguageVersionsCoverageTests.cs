// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the preview and old language version paths of <see cref="LanguageVersions"/>.</summary>
public class LanguageVersionsCoverageTests
{
    /// <summary>Verifies the preview language version supports every gated version.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task PreviewSupportsEveryGatedVersionAsync()
    {
        var root = Parse(LanguageVersion.Preview);

        await Assert.That(LanguageVersions.SupportsCSharp13(root)).IsTrue();
        await Assert.That(LanguageVersions.SupportsCSharp14(root)).IsTrue();
        await Assert.That(LanguageVersions.SupportsCSharp15(root)).IsTrue();
    }

    /// <summary>Verifies an old language version supports none of the gated versions.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OldVersionSupportsNoGatedVersionAsync()
    {
        var root = Parse(LanguageVersion.CSharp9);

        await Assert.That(LanguageVersions.SupportsCSharp13(root)).IsFalse();
        await Assert.That(LanguageVersions.SupportsCSharp14(root)).IsFalse();
        await Assert.That(LanguageVersions.SupportsCSharp15(root)).IsFalse();
        await Assert.That(LanguageVersions.IsAtLeast(root, LanguageVersion.CSharp8)).IsTrue();
        await Assert.That(LanguageVersions.IsAtLeast(root, LanguageVersion.CSharp10)).IsFalse();
    }

    /// <summary>Parses a trivial class at the given language version.</summary>
    /// <param name="version">The language version to parse with.</param>
    /// <returns>The syntax root.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Microsoft.CodeAnalysis.SyntaxNode Parse(LanguageVersion version) =>
        CSharpSyntaxTree.ParseText("class C { }", new(version)).GetRoot();
}
