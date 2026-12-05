// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the collection and comparer targets of the collection expression argument rule.</summary>
public class CollectionExpressionArgumentTargetsCoverageTests
{
    /// <summary>Verifies a type that is neither a capacity nor a named comparer is not a configuration parameter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArrayTypeIsNotAConfigurationParameterAsync()
    {
        var (_, model) = SemanticModelFactory.Create("class C { }");
        var compilation = model.Compilation;
        var targets = CollectionExpressionArgumentTargets.Resolve(compilation)!;
        var arrayType = compilation.CreateArrayTypeSymbol(compilation.GetSpecialType(SpecialType.System_String));

        await Assert.That(targets.IsConfigurationParameter(arrayType)).IsFalse();
    }

    /// <summary>Verifies a capacity and a comparer are configuration parameters while another named type is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CapacityAndComparerAreConfigurationParametersAsync()
    {
        var (_, model) = SemanticModelFactory.Create("class C { }");
        var compilation = model.Compilation;
        var targets = CollectionExpressionArgumentTargets.Resolve(compilation)!;
        var comparer = compilation.GetTypeByMetadataName("System.Collections.Generic.IEqualityComparer`1")!
            .Construct(compilation.GetSpecialType(SpecialType.System_String));

        await Assert.That(targets.IsConfigurationParameter(compilation.GetSpecialType(SpecialType.System_Int32))).IsTrue();
        await Assert.That(targets.IsConfigurationParameter(comparer)).IsTrue();
        await Assert.That(targets.IsConfigurationParameter(compilation.GetSpecialType(SpecialType.System_String))).IsFalse();
    }
}
