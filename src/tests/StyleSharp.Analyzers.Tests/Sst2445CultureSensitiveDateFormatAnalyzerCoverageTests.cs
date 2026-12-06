// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

using VerifyDateFormat = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2445CultureSensitiveDateFormatAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2445 candidate filtering and nullable handling.</summary>
public class Sst2445CultureSensitiveDateFormatAnalyzerCoverageTests
{
    /// <summary>Checks a separator literal passed to a non-date formatting method is ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonDateFormattingCallIsCleanAsync() =>
        VerifyDateFormat.VerifyAnalyzerAsync("""
            class C
            {
                string M(int value) => value.ToString("0:0");
            }
            """);

    /// <summary>Checks a nullable date in an interpolation hole is unwrapped and reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NullableDateInterpolationIsReportedAsync() =>
        VerifyDateFormat.VerifyAnalyzerAsync("""
            using System;

            class C
            {
                string M(DateTime? value) => $"{value:{|SST2445:HH:mm|}}";
            }
            """);

    /// <summary>Checks an interpolation converted to a non-string type is ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FormattableStringInterpolationIsCleanAsync() =>
        VerifyDateFormat.VerifyAnalyzerAsync("""
            using System;

            class C
            {
                FormattableString M(DateTime value) => $"{value:HH:mm}";
            }
            """);

    /// <summary>Checks an interpolation hole that is not a date is ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonDateInterpolationHoleIsCleanAsync() =>
        VerifyDateFormat.VerifyAnalyzerAsync("""
            class C
            {
                string M(int value) => $"{value:0:0}";
            }
            """);

    /// <summary>Checks compilations missing formatting or date framework types exit cleanly.</summary>
    /// <param name="stubs">The stub framework declarations present in the minimal compilation.</param>
    /// <returns>The verification task.</returns>
    [Test]
    [Arguments("")]
    [Arguments("namespace System { public interface IFormatProvider { } }")]
    [Arguments("namespace System { public interface IFormatProvider { } } namespace System.Globalization { public class CultureInfo { } }")]
    public async Task MissingFrameworkTypesAreCleanAsync(string stubs)
    {
        var tree = CSharpSyntaxTree.ParseText($"{stubs} class C {{ void M() => ToString(\"HH:mm\"); void ToString(string s) {{ }} }}");
        var compilation = CSharpCompilation.Create(nameof(MissingFrameworkTypesAreCleanAsync), [tree]);
        var diagnostics = await compilation.WithAnalyzers([new Sst2445CultureSensitiveDateFormatAnalyzer()]).GetAnalyzerDiagnosticsAsync(CancellationToken.None);
        await Assert.That(diagnostics).IsEmpty();
    }
}
