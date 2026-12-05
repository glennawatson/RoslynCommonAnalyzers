// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the documentation example filter of <see cref="HardcodedSecretClassifier"/>.</summary>
public class HardcodedSecretClassifierCoverageTests
{
    /// <summary>An AWS access-key-shaped test value built from plain fixture text.</summary>
    private static readonly string SyntheticAwsId = $"AKIA{Convert.ToHexString("WasmTest"u8)}";

    /// <summary>Verifies a real-looking key is still reported when documentation examples are allowed.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonExampleKeyIsReportedWhenExamplesAreAllowedAsync()
    {
        var kind = HardcodedSecretClassifier.Classify(SyntheticAwsId, new(AllowDocumentationExamples: true, AllowedExamples: null));

        await Assert.That(kind).IsNotNull();
    }

    /// <summary>Verifies the example marker is matched regardless of letter case.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LowerCaseExampleMarkerIsRecognizedAsync()
    {
        var kind = HardcodedSecretClassifier.Classify("AKIAIOSFODNN7example", new(AllowDocumentationExamples: true, AllowedExamples: null));

        await Assert.That(kind).IsNull();
    }
}
