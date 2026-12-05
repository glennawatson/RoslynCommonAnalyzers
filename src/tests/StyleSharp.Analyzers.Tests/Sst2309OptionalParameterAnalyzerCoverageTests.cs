// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

using VerifyOptional = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2309OptionalParameterAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2309 caller-info attribute exemptions.</summary>
public class Sst2309OptionalParameterAnalyzerCoverageTests
{
    /// <summary>Checks every caller-info attribute exempts its optional parameter.</summary>
    /// <param name="parameters">The parameter list text.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[CallerMemberName] string name = \"\"")]
    [Arguments("[CallerFilePath] string name = \"\"")]
    [Arguments("[CallerLineNumber] int name = 0")]
    [Arguments("int other, [CallerArgumentExpression(nameof(other))] string name = \"\"")]
    public Task CallerInfoParametersAreCleanAsync(string parameters) =>
        RunAsync($$"""
            using System.Runtime.CompilerServices;

            public class C
            {
                public void M({{parameters}})
                {
                }
            }
            """);

    /// <summary>Checks a non-caller-info attribute does not exempt an optional parameter.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OtherAttributeStillReportsAsync() =>
        RunAsync("""
            using System.Runtime.InteropServices;

            public class C
            {
                public void M([In] int {|SST2309:value|} = 1)
                {
                }
            }
            """);

    /// <summary>Runs the verifier against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyOptional.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, };

        await test.RunAsync(CancellationToken.None);
    }
}
