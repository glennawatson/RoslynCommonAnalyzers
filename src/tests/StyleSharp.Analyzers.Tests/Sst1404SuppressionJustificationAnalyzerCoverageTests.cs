// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1404SuppressionJustificationAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the attribute name and justification checks of <see cref="Sst1404SuppressionJustificationAnalyzer"/> (SST1404).</summary>
public class Sst1404SuppressionJustificationAnalyzerCoverageTests
{
    /// <summary>Verifies attributes other than the suppression attribute are ignored.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OtherAttributesAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            [System.Obsolete]
            public class C
            {
            }
            """);

    /// <summary>Verifies a qualified attribute name and the long attribute name are both recognised.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task QualifiedAndLongNamesAreRecognisedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System.Diagnostics.CodeAnalysis;

            [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "SST1000", Justification = "Reviewed.")]
            public class A
            {
            }

            [SuppressMessageAttribute("Style", "SST1000", Scope = "type", Justification = "Reviewed.")]
            public class B
            {
            }

            [{|SST1404:System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "SST1000")|}]
            public class D
            {
            }

            [{|SST1404:SuppressMessageAttribute("Style", "SST1000", Justification = "")|}]
            public class E
            {
            }
            """);

    /// <summary>Verifies blank, placeholder and null justifications are reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BlankPlaceholderAndNullJustificationsAreReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System.Diagnostics.CodeAnalysis;

            [{|SST1404:SuppressMessage("Style", "SST1000", Justification = "   ")|}]
            public class A
            {
            }

            [{|SST1404:SuppressMessage("Style", "SST1000", Justification = "<Pending>")|}]
            public class B
            {
            }

            [{|SST1404:SuppressMessage("Style", "SST1000", Justification = null)|}]
            public class C
            {
            }
            """);

    /// <summary>Verifies an alias-qualified name is not read as the suppression attribute.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AliasQualifiedNameIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            [global::Marker]
            public class C
            {
            }

            public sealed class MarkerAttribute : System.Attribute
            {
            }
            """);

    /// <summary>Verifies a look-alike attribute with no argument list is reported as unjustified.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AttributeWithoutArgumentListIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            [{|SST1404:Other.SuppressMessage|}]
            public class C
            {
            }

            namespace Other
            {
                public sealed class SuppressMessageAttribute : System.Attribute
                {
                }
            }
            """);
}
