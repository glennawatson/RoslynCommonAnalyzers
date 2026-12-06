// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynCommon.Analyzers.Tests;
using AnalyzeCertificate = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1108AlwaysTrueServerCertificateValidationAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the framework gating of <see cref="Ses1108AlwaysTrueServerCertificateValidationAnalyzer"/>.</summary>
public class Ses1108AlwaysTrueServerCertificateValidationAnalyzerCoverageTests
{
    /// <summary>A user handler whose callback property shares the framework name.</summary>
    private const string UserHandler = """

                                       public class Handler
                                       {
                                           public object ServerCertificateCustomValidationCallback { get; set; }
                                       }

                                       public class C
                                       {
                                           public void M(Handler handler) => handler.ServerCertificateCustomValidationCallback = value => true;
                                       }
                                       """;

    /// <summary>Verifies a same-named callback property on a user type is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserHandlerPropertyIsSilentAsync() =>
        VerifyAsync(
            """
            using System;

            public class Handler
            {
                public Func<object, bool> ServerCertificateCustomValidationCallback { get; set; }
            }

            public class C
            {
                public void M(Handler handler) => handler.ServerCertificateCustomValidationCallback = value => true;
            }
            """);

    /// <summary>Verifies the rule is silent where the framework has no handler type, or a handler without the callback.</summary>
    /// <param name="frameworkHandler">The framework handler declaration, or an empty string for none.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("")]
    [Arguments("namespace System.Net.Http { public class HttpClientHandler { } }")]
    public async Task FrameworkWithoutCallbackIsSilentAsync(string frameworkHandler)
    {
        const string CoreLibrary = """
            namespace System
            {
                public class Object { }
                public class ValueType { }
                public struct Void { }
                public struct Boolean { }
                public sealed class String { }
            }

            """;
        var source = CoreLibrary + frameworkHandler + UserHandler;
        var compilation = CSharpCompilation.Create("SourceCoreLibrary", [CSharpSyntaxTree.ParseText(source)]);
        var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(new Ses1108AlwaysTrueServerCertificateValidationAnalyzer());

        var diagnostics = await compilation.WithAnalyzers(analyzers).GetAnalyzerDiagnosticsAsync(CancellationToken.None);

        await Assert.That(diagnostics).IsEmpty();
    }

    /// <summary>Runs an analyzer-only verification against the .NET Standard 2.0 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeCertificate.Test { ReferenceAssemblies = AnalyzerFrameworks.NetStandard20, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
