// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the framework probe in <see cref="Psh1309UnsafeRegisterAnalyzer"/>.</summary>
public class Psh1309UnsafeRegisterAnalyzerCoverageTests
{
    /// <summary>Verifies the token type is only resolved when it has <c>UnsafeRegister</c>.</summary>
    /// <param name="source">The source compiled with no references, which may declare a stand-in token type.</param>
    /// <param name="expected">Whether the probe resolves a token type.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("", false)]
    [Arguments("namespace System.Threading { public struct CancellationToken { public void Register(object callback, object state) { } } }", false)]
    [Arguments("namespace System.Threading { public struct CancellationToken { public void UnsafeRegister(object callback, object state) { } } }", true)]
    public async Task TokenTypeRequiresUnsafeRegisterAsync(string source, bool expected)
    {
        var compilation = CSharpCompilation.Create("Probe", [CSharpSyntaxTree.ParseText(source)]);
        await Assert.That(Psh1309UnsafeRegisterAnalyzer.ResolveTokenType(compilation) is not null).IsEqualTo(expected);
    }

    /// <summary>Verifies the framework's own token type resolves.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FrameworkTokenTypeResolvesAsync()
    {
        var compilation = CSharpCompilation.Create("Probe", references: RuntimeMetadataReferences.Platform);
        await Assert.That(Psh1309UnsafeRegisterAnalyzer.ResolveTokenType(compilation)).IsNotNull();
    }
}
