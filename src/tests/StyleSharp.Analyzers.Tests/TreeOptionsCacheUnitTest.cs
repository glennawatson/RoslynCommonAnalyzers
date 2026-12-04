// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the shared per-tree settings cache.</summary>
public sealed class TreeOptionsCacheUnitTest
{
    /// <summary>The key the example settings read.</summary>
    private const string OptionName = "stylesharp.example";

    /// <summary>The value configured under <see cref="OptionName"/>.</summary>
    private const string ConfiguredValue = "configured";

    /// <summary>One read, for the tree seen first.</summary>
    private const int OneRead = 1;

    /// <summary>Two reads, one for each tree.</summary>
    private const int TwoReads = 2;

    /// <summary>Verifies a tree's settings are read on first demand and served from the cache afterwards.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ReadsOnceThenServesTheCachedSettingsAsync()
    {
        var tree = CSharpSyntaxTree.ParseText("class C { }");
        var provider = new CountingOptionsProvider();
        var options = new AnalyzerOptions([], provider);
        var cache = new ConcurrentDictionary<SyntaxTree, ExampleOptions>();

        var first = TreeOptionsCache.GetOrRead(cache, tree, options, ExampleOptions.Read);
        var second = TreeOptionsCache.GetOrRead(cache, tree, options, ExampleOptions.Read);

        await Assert.That(first.Value).IsEqualTo(ConfiguredValue);
        await Assert.That(second).IsEqualTo(first);
        await Assert.That(provider.TreeReads).IsEqualTo(OneRead);
    }

    /// <summary>Verifies each tree is read and cached on its own.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task EachTreeIsReadOnItsOwnAsync()
    {
        var provider = new CountingOptionsProvider();
        var options = new AnalyzerOptions([], provider);
        var cache = new ConcurrentDictionary<SyntaxTree, ExampleOptions>();

        _ = TreeOptionsCache.GetOrRead(cache, CSharpSyntaxTree.ParseText("class A { }"), options, ExampleOptions.Read);
        _ = TreeOptionsCache.GetOrRead(cache, CSharpSyntaxTree.ParseText("class B { }"), options, ExampleOptions.Read);

        await Assert.That(provider.TreeReads).IsEqualTo(TwoReads);
        await Assert.That(cache.Count).IsEqualTo(TwoReads);
    }

    /// <summary>Example settings that capture the configured value.</summary>
    /// <param name="Value">The value under <see cref="OptionName"/>, or <see langword="null"/> when unset.</param>
    private readonly record struct ExampleOptions(string? Value)
    {
        /// <summary>Reads the example settings from one tree's options.</summary>
        /// <param name="options">The tree's options.</param>
        /// <returns>The settings.</returns>
        internal static ExampleOptions Read(AnalyzerConfigOptions options) =>
            new(options.TryGetValue(OptionName, out var value) ? value : null);
    }

    /// <summary>Options that hold one configured key.</summary>
    private sealed class ConfiguredOptions : AnalyzerConfigOptions
    {
        /// <inheritdoc/>
        public override bool TryGetValue(string key, out string value)
        {
            value = key == OptionName ? ConfiguredValue : null!;
            return key == OptionName;
        }
    }

    /// <summary>A provider that counts per-tree option requests.</summary>
    private sealed class CountingOptionsProvider : AnalyzerConfigOptionsProvider
    {
        /// <summary>The options every tree receives.</summary>
        private readonly ConfiguredOptions _options = new();

        /// <summary>Gets how many times a tree's options were requested.</summary>
        public int TreeReads { get; private set; }

        /// <inheritdoc/>
        public override AnalyzerConfigOptions GlobalOptions => _options;

        /// <inheritdoc/>
        public override AnalyzerConfigOptions GetOptions(SyntaxTree tree)
        {
            TreeReads++;
            return _options;
        }

        /// <inheritdoc/>
        public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => _options;
    }
}
