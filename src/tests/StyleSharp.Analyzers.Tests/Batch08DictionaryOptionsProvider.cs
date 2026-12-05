// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Hands the same dictionary-backed options to every tree, for the coverage tests that read configuration.</summary>
/// <param name="values">The option keys and values to expose.</param>
internal sealed class Batch08DictionaryOptionsProvider(Dictionary<string, string> values) : AnalyzerConfigOptionsProvider
{
    /// <summary>Gets the options every tree and the global scope share.</summary>
    private readonly Batch08DictionaryOptions _options = new(values);

    /// <inheritdoc/>
    public override AnalyzerConfigOptions GlobalOptions => _options;

    /// <summary>Gets the dictionary-backed options directly, for helpers that take options rather than a provider.</summary>
    internal AnalyzerConfigOptions Options => _options;

    /// <inheritdoc/>
    public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => _options;

    /// <inheritdoc/>
    public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => _options;

    /// <summary>Exposes a dictionary as analyzer configuration options.</summary>
    /// <param name="values">The option keys and values to expose.</param>
    private sealed class Batch08DictionaryOptions(Dictionary<string, string> values) : AnalyzerConfigOptions
    {
        /// <inheritdoc/>
        public override bool TryGetValue(string key, out string value) => values.TryGetValue(key, out value!);
    }
}
