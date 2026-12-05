// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the suppression category lookup for rules it does not know.</summary>
public class SuppressionCategoryResolverCoverageTests
{
    /// <summary>The category returned for rules that are not defined by this package.</summary>
    private const string DefaultCategory = "Usage";

    /// <summary>Verifies an unknown rule identifier falls back to the default category.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownRuleUsesDefaultCategoryAsync() => await Assert.That(SuppressionCategoryResolver.Resolve("NOT9999")).IsEqualTo(DefaultCategory);

    /// <summary>Verifies a rule this package defines resolves to its own category.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KnownRuleUsesItsDescriptorCategoryAsync() =>
        await Assert.That(SuppressionCategoryResolver.Resolve(CorrectnessRules.ToStringReturnsNull.Id)).IsEqualTo(CorrectnessRules.ToStringReturnsNull.Category);
}
