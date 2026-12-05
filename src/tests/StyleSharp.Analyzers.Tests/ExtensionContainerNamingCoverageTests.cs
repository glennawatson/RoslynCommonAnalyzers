// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the extension container suffix naming helpers.</summary>
public class ExtensionContainerNamingCoverageTests
{
    /// <summary>Verifies an accepted suffix is replaced by the preferred one and a bare name gains it.</summary>
    /// <param name="currentName">The current container name.</param>
    /// <param name="preferredSuffix">The preferred suffix.</param>
    /// <param name="expected">The expected container name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("StringExtensions", "Mixins", "StringMixins")]
    [Arguments("StringMixins", "Extensions", "StringExtensions")]
    [Arguments("String", "Mixins", "StringMixins")]
    [Arguments("StringExtensions", "Extensions", "StringExtensions")]
    public async Task PreferredNameReplacesAcceptedSuffixAsync(string currentName, string preferredSuffix, string expected) =>
        await Assert.That(ExtensionContainerNaming.BuildPreferredName(currentName, preferredSuffix)).IsEqualTo(expected);

    /// <summary>Verifies the specific key wins, then the general key, then the default.</summary>
    /// <param name="specific">The rule-specific value, or <see langword="null"/> when unset.</param>
    /// <param name="general">The general value, or <see langword="null"/> when unset.</param>
    /// <param name="expected">The expected suffix.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, null, "Extensions")]
    [Arguments("extensions", null, "Extensions")]
    [Arguments("MIXINS", null, "Mixins")]
    [Arguments("bogus", null, "Extensions")]
    [Arguments("", "Mixins", "Mixins")]
    [Arguments("bogus", "mixins", "Mixins")]
    [Arguments("bogus", "bogus", "Extensions")]
    [Arguments("Extensions", "Mixins", "Extensions")]
    public async Task ConfiguredSuffixIsReadInPriorityOrderAsync(string? specific, string? general, string expected)
    {
        var values = new Dictionary<string, string>();
        if (specific is not null)
        {
            values[ExtensionContainerNaming.PreferredSuffixSpecificKey] = specific;
        }

        if (general is not null)
        {
            values[ExtensionContainerNaming.PreferredSuffixGeneralKey] = general;
        }

        var provider = new Batch08DictionaryOptionsProvider(values);

        await Assert.That(ExtensionContainerNaming.ReadPreferredSuffix(provider.Options)).IsEqualTo(expected);
    }
}
