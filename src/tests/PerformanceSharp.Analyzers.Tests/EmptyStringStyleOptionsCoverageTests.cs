// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using Microsoft.CodeAnalysis.Diagnostics;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for style resolution and the diagnostic property round trip in <see cref="EmptyStringStyleOptions"/>.</summary>
public class EmptyStringStyleOptionsCoverageTests
{
    /// <summary>The rule-specific key.</summary>
    private const string RuleKey = "performancesharp.PSH1204.empty_string_style";

    /// <summary>The project-wide key.</summary>
    private const string GeneralKey = "performancesharp.empty_string_style";

    /// <summary>Verifies the configured style is resolved from the rule key, then the general key, and falls back to the pattern.</summary>
    /// <param name="ruleValue">The rule-specific value, or null when unset.</param>
    /// <param name="generalValue">The project-wide value, or null when unset.</param>
    /// <param name="expected">The style that should be resolved, as its value; the enum is internal and a test method is public.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments(null, null, (int)EmptyStringStyle.Pattern)]
    [Arguments("length", null, (int)EmptyStringStyle.Length)]
    [Arguments("IS_NULL_OR_EMPTY", null, (int)EmptyStringStyle.IsNullOrEmpty)]
    [Arguments("pattern", "length", (int)EmptyStringStyle.Pattern)]
    [Arguments("bogus", "length", (int)EmptyStringStyle.Length)]
    [Arguments(null, "is_null_or_empty", (int)EmptyStringStyle.IsNullOrEmpty)]
    [Arguments(null, "bogus", (int)EmptyStringStyle.Pattern)]
    public async Task ConfiguredStyleIsResolvedAsync(string? ruleValue, string? generalValue, int expected)
    {
        var values = new Dictionary<string, string>();
        if (ruleValue is not null)
        {
            values[RuleKey] = ruleValue;
        }

        if (generalValue is not null)
        {
            values[GeneralKey] = generalValue;
        }

        var options = EmptyStringStyleOptions.Read(new DictionaryOptions(values));

        await Assert.That(options.Style).IsEqualTo((EmptyStringStyle)expected);
    }

    /// <summary>Verifies each style survives the trip through diagnostic properties, and a missing or unknown value reads back as the pattern.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StyleRoundTripsThroughPropertiesAsync()
    {
        await Assert.That(EmptyStringStyleOptions.ReadStyle(EmptyStringStyleOptions.GetProperties(EmptyStringStyle.Length)))
            .IsEqualTo(EmptyStringStyle.Length);
        await Assert.That(EmptyStringStyleOptions.ReadStyle(EmptyStringStyleOptions.GetProperties(EmptyStringStyle.IsNullOrEmpty)))
            .IsEqualTo(EmptyStringStyle.IsNullOrEmpty);
        await Assert.That(EmptyStringStyleOptions.ReadStyle(EmptyStringStyleOptions.GetProperties(EmptyStringStyle.Pattern)))
            .IsEqualTo(EmptyStringStyle.Pattern);
        await Assert.That(EmptyStringStyleOptions.ReadStyle(ImmutableDictionary<string, string?>.Empty))
            .IsEqualTo(EmptyStringStyle.Pattern);
        await Assert.That(EmptyStringStyleOptions.ReadStyle(
                ImmutableDictionary<string, string?>.Empty.Add(EmptyStringStyleOptions.StyleKey, "bogus")))
            .IsEqualTo(EmptyStringStyle.Pattern);
    }

    /// <summary>An options provider backed by a dictionary.</summary>
    /// <param name="values">The option values.</param>
    private sealed class DictionaryOptions(Dictionary<string, string> values) : AnalyzerConfigOptions
    {
        /// <inheritdoc/>
        public override bool TryGetValue(string key, out string value)
        {
            if (values.TryGetValue(key, out var found))
            {
                value = found;
                return true;
            }

            value = string.Empty;
            return false;
        }
    }
}
