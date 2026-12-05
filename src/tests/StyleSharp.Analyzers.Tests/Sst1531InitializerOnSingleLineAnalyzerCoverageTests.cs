// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using VerifyInitializer = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    StyleSharp.Analyzers.Sst1531InitializerOnSingleLineAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the initializer on a single line rule (SST1531) on initializers with no expressions.</summary>
public class Sst1531InitializerOnSingleLineAnalyzerCoverageTests
{
    /// <summary>The path the analyzer config file is added at in the test workspace.</summary>
    private const string EditorConfigPath = "/.editorconfig";

    /// <summary>The editorconfig content enabling the opt-in rule.</summary>
    private const string EnableConfig = "root = true\n[*.cs]\ndotnet_diagnostic.SST1531.severity = warning\n";

    /// <summary>Verifies an empty initializer spread over several lines is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task EmptyMultiLineInitializerIsCleanAsync()
    {
        var test = new VerifyInitializer.Test
        {
            TestCode = """
                public class C
                {
                    public System.Collections.Generic.List<int> Items = new System.Collections.Generic.List<int>
                    {
                    };
                }
                """,
        };
        test.TestState.AnalyzerConfigFiles.Add((EditorConfigPath, EnableConfig));
        await test.RunAsync(CancellationToken.None);
    }
}
