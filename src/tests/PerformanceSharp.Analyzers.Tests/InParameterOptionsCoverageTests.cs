// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for size parsing and type exclusion in <see cref="InParameterOptions"/>.</summary>
public class InParameterOptionsCoverageTests
{
    /// <summary>The rule-specific size key.</summary>
    private const string SizeRuleKey = "performancesharp.PSH1007.in_parameter_minimum_size";

    /// <summary>The project-wide size key.</summary>
    private const string SizeGeneralKey = "performancesharp.in_parameter_minimum_size";

    /// <summary>The types the exclusion checks run against.</summary>
    private const string Source = """
        public struct GlobalType { }

        namespace Shapes
        {
            public struct Point { }
        }
        """;

    /// <summary>Verifies the minimum size is read from the rule key, then the general key, clamped to the register-passing floor.</summary>
    /// <param name="ruleValue">The rule-specific value, or null when unset.</param>
    /// <param name="generalValue">The project-wide value, or null when unset.</param>
    /// <param name="expected">The expected minimum size.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments(null, null, InParameterOptions.DefaultMinimumSize)]
    [Arguments("64", null, 64)]
    [Arguments("5", null, InParameterOptions.MinimumConfigurableSize)]
    [Arguments("0", null, InParameterOptions.DefaultMinimumSize)]
    [Arguments("-4", null, InParameterOptions.DefaultMinimumSize)]
    [Arguments("abc", null, InParameterOptions.DefaultMinimumSize)]
    [Arguments(null, "48", 48)]
    [Arguments("64", "48", 64)]
    public async Task MinimumSizeIsResolvedAsync(string? ruleValue, string? generalValue, int expected)
    {
        var values = new Dictionary<string, string>();
        if (ruleValue is not null)
        {
            values[SizeRuleKey] = ruleValue;
        }

        if (generalValue is not null)
        {
            values[SizeGeneralKey] = generalValue;
        }

        var options = InParameterOptions.Read(new DictionaryOptions(values));

        await Assert.That(options.MinimumSize).IsEqualTo(expected);
    }

    /// <summary>Verifies built-in and configured exclusions match by full name or bare name, including types in the global namespace.</summary>
    /// <param name="typeName">The metadata name of the type to check.</param>
    /// <param name="excluded">The configured exclusions.</param>
    /// <param name="expected">Whether the type is excluded.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("GlobalType", new string[0], false)]
    [Arguments("GlobalType", new[] { "GlobalType" }, true)]
    [Arguments("Shapes.Point", new string[0], false)]
    [Arguments("Shapes.Point", new[] { "Point" }, true)]
    [Arguments("Shapes.Point", new[] { "Shapes.Point" }, true)]
    [Arguments("Shapes.Point", new[] { "Other", "Elsewhere.Point" }, false)]
    [Arguments("System.Threading.CancellationToken", new string[0], true)]
    public async Task ExclusionMatchesFullOrBareNameAsync(string typeName, string[] excluded, bool expected)
    {
        var compilation = CSharpCompilation.Create(
            "InOptions",
            [CSharpSyntaxTree.ParseText(Source)],
            [RuntimeMetadataReferences.CoreLibrary]);
        var type = compilation.GetTypeByMetadataName(typeName);
        await Assert.That(type).IsNotNull();

        await Assert.That(InParameterOptions.IsExcluded(type!, excluded)).IsEqualTo(expected);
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
