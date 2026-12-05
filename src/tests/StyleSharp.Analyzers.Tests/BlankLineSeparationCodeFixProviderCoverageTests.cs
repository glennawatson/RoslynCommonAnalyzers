// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the blank line removal fix for several blank lines and for a diagnostic with no blank line after it.</summary>
public class BlankLineSeparationCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the diagnostic.</summary>
    private const string DiagnosticId = "SST1531";

    /// <summary>Verifies every blank line after the token is removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SeveralBlankLinesAreRemovedAsync() => StaleDiagnosticCodeFixProbe.AssertAppliedAsync<BlankLineSeparationCodeFixProvider>(
            "class C\n{\n    int M() [|=>|]\n\n\n        1;\n}\n",
            DiagnosticId,
            "class C\n{\n    int M() =>\n        1;\n}\n");

    /// <summary>Verifies the fix registers nothing when the next line is not blank.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TokenWithoutBlankLineAfterIsIgnoredAsync() => StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<BlankLineSeparationCodeFixProvider>(
            "class C\n{\n    int M() [|=>|]\n        1;\n}\n",
            DiagnosticId);
}
