// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using VerifyPartial = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.Sst1205PartialElementAccessAnalyzer,
    StyleSharp.Analyzers.Sst1400AccessModifierCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Unit tests for the partial-element access rule (SST1205).</summary>
public class OrderingPartialUnitTest
{
    /// <summary>Verifies partial hooks are left implicit when explicit access would not compile.</summary>
    /// <param name="languageVersion">The language version used to compile the partial type.</param>
    /// <param name="implementation">The optional partial method implementation.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(LanguageVersion.CSharp8, "partial void Configure() { }")]
    [Arguments(LanguageVersion.CSharp9, "")]
    public async Task PartialMethodWithoutLegalExplicitAccessIsCleanAsync(LanguageVersion languageVersion, string implementation)
    {
        var test = new VerifyPartial.Test { TestCode = $"internal partial class C {{ partial void Configure(); {implementation} }}" };
        test.SolutionTransforms.Add((solution, projectId) =>
        {
            var options = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, options.WithLanguageVersion(languageVersion));
        });
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a partial type without an access modifier is reported (SST1205) and gets one.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task PartialTypeGetsAccessModifierAsync()
    {
        const string Source = """
                              partial class {|SST1205:C|}
                              {
                              }
                              """;
        const string FixedSource = """
                                   internal partial class C
                                   {
                                   }
                                   """;
        await VerifyPartial.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies a partial type that declares its access is not flagged.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PartialTypeWithAccessIsCleanAsync() =>
        VerifyPartial.VerifyAnalyzerAsync(
            """
            internal partial class C
            {
            }
            """);

    /// <summary>Verifies matching partial method parts can still request explicit access in C# 9 or later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task MatchedPartialMethodPartsAreReportedAsync() =>
        VerifyPartial.VerifyAnalyzerAsync(
            """
            internal partial class C
            {
                partial void {|SST1205:Configure|}();

                partial void {|SST1205:Configure|}() { }
            }
            """);
}
