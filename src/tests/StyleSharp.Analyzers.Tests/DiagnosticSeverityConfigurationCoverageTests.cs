// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the configured-severity check that decides whether a diagnostic is switched off.</summary>
public class DiagnosticSeverityConfigurationCoverageTests
{
    /// <summary>The diagnostic id the tests configure.</summary>
    private const string DiagnosticId = "SST9999";

    /// <summary>Verifies the editorconfig severity decides whether a diagnostic is off.</summary>
    /// <param name="severity">The configured severity, or <see langword="null"/> when unset.</param>
    /// <param name="expected">Whether the diagnostic counts as off.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, false)]
    [Arguments("none", true)]
    [Arguments("NONE", true)]
    [Arguments("silent", true)]
    [Arguments("Silent", true)]
    [Arguments("warning", false)]
    [Arguments("error", false)]
    public async Task EditorConfigSeverityDecidesWhetherDiagnosticIsOffAsync(string? severity, bool expected)
    {
        var tree = CSharpSyntaxTree.ParseText("class C { }");
        var compilation = CSharpCompilation.Create("Severity", [tree]);
        var options = new AnalyzerOptions([], new FixedOptionsProvider(new FixedOptions(severity)));

        await Assert.That(DiagnosticSeverityConfiguration.IsOff(DiagnosticId, tree, options, compilation, CancellationToken.None)).IsEqualTo(expected);
    }

    /// <summary>Verifies a command-line suppression or hidden severity switches the diagnostic off.</summary>
    /// <param name="report">The command-line severity.</param>
    /// <param name="expected">Whether the diagnostic counts as off.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ReportDiagnostic.Suppress, true)]
    [Arguments(ReportDiagnostic.Hidden, true)]
    [Arguments(ReportDiagnostic.Warn, false)]
    public async Task SpecificDiagnosticOptionDecidesWhetherDiagnosticIsOffAsync(ReportDiagnostic report, bool expected)
    {
        var tree = CSharpSyntaxTree.ParseText("class C { }");
        var compilationOptions = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
            .WithSpecificDiagnosticOptions(new Dictionary<string, ReportDiagnostic> { [DiagnosticId] = report });
        var compilation = CSharpCompilation.Create("Severity", [tree], options: compilationOptions);
        var options = new AnalyzerOptions([], new FixedOptionsProvider(new FixedOptions(null)));

        await Assert.That(DiagnosticSeverityConfiguration.IsOff(DiagnosticId, tree, options, compilation, CancellationToken.None)).IsEqualTo(expected);
    }

    /// <summary>Hands the same options to every tree.</summary>
    /// <param name="options">The options to hand out.</param>
    private sealed class FixedOptionsProvider(AnalyzerConfigOptions options) : AnalyzerConfigOptionsProvider
    {
        /// <inheritdoc/>
        public override AnalyzerConfigOptions GlobalOptions => options;

        /// <inheritdoc/>
        public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => options;

        /// <inheritdoc/>
        public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => options;
    }

    /// <summary>Supplies a single configured severity for the test diagnostic.</summary>
    /// <param name="severity">The severity, or <see langword="null"/> when unset.</param>
    private sealed class FixedOptions(string? severity) : AnalyzerConfigOptions
    {
        /// <inheritdoc/>
        public override bool TryGetValue(string key, out string value)
        {
            var configured = key == $"dotnet_diagnostic.{DiagnosticId}.severity" ? severity : null;
            value = configured ?? string.Empty;
            return configured is not null;
        }
    }
}
