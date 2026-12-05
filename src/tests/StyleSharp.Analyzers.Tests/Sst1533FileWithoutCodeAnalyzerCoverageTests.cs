// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;
using VerifyFileWithoutCode = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    StyleSharp.Analyzers.Sst1533FileWithoutCodeAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the file without code rule (SST1533) on files holding only extern aliases.</summary>
public class Sst1533FileWithoutCodeAnalyzerCoverageTests
{
    /// <summary>The path the analyzer config file is added at in the test workspace.</summary>
    private const string EditorConfigPath = "/.editorconfig";

    /// <summary>The editorconfig content enabling the opt-in rule.</summary>
    private const string EnableConfig = "root = true\n[*.cs]\ndotnet_diagnostic.SST1533.severity = warning\n";

    /// <summary>Verifies a file of only an extern alias is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ExternAliasOnlyFileIsReportedAsync()
    {
        var test = new VerifyFileWithoutCode.Test { TestCode = "{|SST1533:extern alias Other;|}\n", CompilerDiagnostics = CompilerDiagnostics.None, };
        test.TestState.AnalyzerConfigFiles.Add((EditorConfigPath, EnableConfig));
        await test.RunAsync(CancellationToken.None);
    }
}
