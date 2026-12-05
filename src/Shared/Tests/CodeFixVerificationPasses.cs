// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;

namespace RoslynCommon.Analyzers.Tests;

/// <summary>Drops verifier passes that would only repeat work another pass of the same test already did.</summary>
/// <remarks>
/// A code fix test runs once with LF and once with CRLF line endings. Measured on four cores, the repeated passes cost
/// about a third of the PerformanceSharp test run, and none of them could fail where the kept passes succeed.
/// </remarks>
internal static class CodeFixVerificationPasses
{
    /// <summary>Skips project and solution fix-all when the test has a single document, since both then match document fix-all.</summary>
    /// <param name="test">The test about to run its first pass.</param>
    internal static void SkipRepeatedFixAllScopes(CodeFixTest<DefaultVerifier> test)
    {
        if (test.TestState.Sources.Count > 1 || test.TestState.AdditionalProjects.Count > 0)
        {
            return;
        }

        test.CodeFixTestBehaviors |= CodeFixTestBehaviors.SkipFixAllInProjectCheck | CodeFixTestBehaviors.SkipFixAllInSolutionCheck;
    }

    /// <summary>Limits the CRLF pass to what line endings can change: the diagnostics and each fix's output.</summary>
    /// <param name="test">The test about to run its CRLF pass.</param>
    /// <remarks>
    /// The generated-code and suppression checks, and fix-all beyond the document, depend only on the analyzer and
    /// the fix, never on the line endings, and the LF pass has already run them.
    /// </remarks>
    internal static void LimitToLineEndingChecks(CodeFixTest<DefaultVerifier> test)
    {
        test.TestBehaviors |= TestBehaviors.SkipGeneratedCodeCheck | TestBehaviors.SkipSuppressionCheck;
        test.CodeFixTestBehaviors |= CodeFixTestBehaviors.SkipFixAllInProjectCheck | CodeFixTestBehaviors.SkipFixAllInSolutionCheck;
    }
}
