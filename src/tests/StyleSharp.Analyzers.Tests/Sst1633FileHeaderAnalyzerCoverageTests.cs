// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using VerifyHeader = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1633FileHeaderAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1633 header comparison with extra comments and trailing whitespace.</summary>
public class Sst1633FileHeaderAnalyzerCoverageTests
{
    /// <summary>The editorconfig configuring a single-line header template.</summary>
    private const string EditorConfig = """
        root = true
        [*.cs]
        file_header_template = Copyright text.

        """;

    /// <summary>The path the analyzer configuration file is added under in the test workspace.</summary>
    private const string EditorConfigPath = "/.editorconfig";

    /// <summary>Checks comment lines after the header lines do not stop the header matching.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task ExtraCommentAfterHeaderIsCleanAsync()
    {
        var test = new VerifyHeader.Test { TestCode = "// Copyright text.\n// An extra comment line.\nnamespace N { }" };

        test.TestState.AnalyzerConfigFiles.Add((EditorConfigPath, EditorConfig));
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Checks trailing whitespace on a header comment line is ignored.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task TrailingWhitespaceOnHeaderLineIsCleanAsync()
    {
        var test = new VerifyHeader.Test { TestCode = "// Copyright text.   \nnamespace N { }" };

        test.TestState.AnalyzerConfigFiles.Add((EditorConfigPath, EditorConfig));
        await test.RunAsync(CancellationToken.None);
    }
}
