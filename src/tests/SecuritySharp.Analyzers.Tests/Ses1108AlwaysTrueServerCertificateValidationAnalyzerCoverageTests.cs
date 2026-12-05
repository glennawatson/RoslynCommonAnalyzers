// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeCertificate = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1108AlwaysTrueServerCertificateValidationAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the framework gating of <see cref="Ses1108AlwaysTrueServerCertificateValidationAnalyzer"/>.</summary>
public class Ses1108AlwaysTrueServerCertificateValidationAnalyzerCoverageTests
{
    /// <summary>Verifies the rule is silent where the framework handler has no validation callback property.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FrameworkWithoutCallbackIsSilentAsync() =>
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

    /// <summary>Runs an analyzer-only verification against the .NET Standard 2.0 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeCertificate.Test { ReferenceAssemblies = AnalyzerFrameworks.NetStandard20, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
