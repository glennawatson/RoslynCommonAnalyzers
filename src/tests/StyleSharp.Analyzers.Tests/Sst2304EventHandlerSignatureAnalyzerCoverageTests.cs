// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

using VerifyEventHandler = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2304EventHandlerSignatureAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2304 type parameter payloads and missing framework handler.</summary>
public class Sst2304EventHandlerSignatureAnalyzerCoverageTests
{
    /// <summary>Checks a payload that is an unconstrained type parameter still gets the placeholder replacement.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnconstrainedTypeParameterPayloadIsReportedAsync() =>
        VerifyEventHandler.VerifyAnalyzerAsync("""
            public delegate void Handler<TArgs>(object sender, TArgs args);

            public class Source<T>
            {
                public event Handler<T> {|SST2304:Changed|};
            }
            """);

    /// <summary>Checks a payload that is a type parameter constrained to EventArgs is reported with the generic handler.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConstrainedTypeParameterPayloadIsReportedAsync() =>
        VerifyEventHandler.VerifyAnalyzerAsync("""
            using System;

            public delegate void Handler<TArgs>(object sender, TArgs args);

            public class Source<T> where T : EventArgs
            {
                public event Handler<T> {|SST2304:Changed|};
            }
            """);

    /// <summary>Checks a compilation without the framework handler stays silent.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task MissingFrameworkHandlerIsCleanAsync()
    {
        var compilation = CSharpCompilation.Create(
            nameof(MissingFrameworkHandlerIsCleanAsync),
            [CSharpSyntaxTree.ParseText("delegate void Custom(object sender, object args); class C { event Custom Changed; }")]);
        var diagnostics = await compilation.WithAnalyzers([new Sst2304EventHandlerSignatureAnalyzer()]).GetAnalyzerDiagnosticsAsync();
        await Assert.That(diagnostics).IsEmpty();
    }
}
