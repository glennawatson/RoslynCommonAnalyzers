// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for list parsing where entries carry whitespace that is not a separator.</summary>
public class EditorConfigListCoverageTests
{
    /// <summary>Verifies line breaks around an entry are trimmed and every separator splits entries.</summary>
    /// <param name="list">The raw list value.</param>
    /// <param name="token">The token to find.</param>
    /// <param name="expected">Whether the list contains the token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("\nalpha", "alpha", true)]
    [Arguments("alpha\n", "alpha", true)]
    [Arguments("\r\nalpha\r\n", "alpha", true)]
    [Arguments("beta,\nalpha\n,gamma", "alpha", true)]
    [Arguments("beta;alpha", "alpha", true)]
    [Arguments("beta\talpha", "alpha", true)]
    [Arguments("beta alpha", "alpha", true)]
    [Arguments("\n\n", "alpha", false)]
    [Arguments("alphabet", "alpha", false)]
    [Arguments("", "alpha", false)]
    public async Task EntriesAreTrimmedOfNonSeparatorWhitespaceAsync(string list, string token, bool expected) =>
        await Assert.That(EditorConfigList.Contains(list, token, StringComparison.Ordinal)).IsEqualTo(expected);
}
