// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.GlobalSuppressionTargetAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the early exits of <see cref="GlobalSuppressionTargetAnalyzer"/> (SST1457 and SST1458).</summary>
public class GlobalSuppressionTargetAnalyzerCoverageTests
{
    /// <summary>Verifies attributes that are not assembly-targeted are ignored.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonAssemblyAttributeIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System.Diagnostics.CodeAnalysis;

            [module: SuppressMessage("Style", "SST1000", Target = "M:C.Missing")]

            [SuppressMessage("Style", "SST1000", Target = "M:C.Missing")]
            public sealed class C
            {
            }
            """);

    /// <summary>Verifies an assembly attribute without arguments is ignored.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AssemblyAttributeWithoutArgumentsIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            [assembly: Marker]

            [System.AttributeUsage(System.AttributeTargets.Assembly)]
            public sealed class MarkerAttribute : System.Attribute
            {
            }
            """);

    /// <summary>Verifies an assembly attribute with arguments but no Target is ignored.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AssemblySuppressionWithoutTargetIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System.Diagnostics.CodeAnalysis;

            [assembly: SuppressMessage("Style", "SST1000", Justification = "Test.")]

            public sealed class C
            {
            }
            """);

    /// <summary>Verifies a Target that is not a constant expression is ignored.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonConstantTargetIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System.Diagnostics.CodeAnalysis;

            [assembly: SuppressMessage("Style", "SST1000", Target = {|CS0182:typeof(C).Name|})]

            public sealed class C
            {
            }
            """);

    /// <summary>Verifies targets that do not look like a declaration id are ignored.</summary>
    /// <param name="target">The target text.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    [Arguments("")]
    [Arguments("M")]
    [Arguments("Mxfoo")]
    [Arguments("A:Foo")]
    [Arguments("G:Foo")]
    [Arguments("O:Foo")]
    [Arguments("X:Foo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task TargetThatIsNotADeclarationIdIsCleanAsync(string target) =>
        Verify.VerifyAnalyzerAsync($$"""
            using System.Diagnostics.CodeAnalysis;

            [assembly: SuppressMessage("Style", "SST1000", Target = "{{target}}")]

            public sealed class C
            {
            }
            """);

    /// <summary>Verifies a look-alike attribute from another namespace is not treated as the framework attribute.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LookAlikeAttributeIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            #nullable enable
            using System;

            [assembly: Other.SuppressMessage("Style", "SST1000", Target = "M:C.Missing")]

            namespace Other
            {
                [AttributeUsage(AttributeTargets.Assembly)]
                public sealed class SuppressMessageAttribute : Attribute
                {
                    public SuppressMessageAttribute(string category, string checkId)
                    {
                    }

                    public string? Target { get; set; }
                }
            }

            public sealed class C
            {
            }
            """);
}
