// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the positional constructor type set.</summary>
public class PositionalConstructorTypesCoverageTests
{
    /// <summary>Verifies a missing type is never positional and each known type is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContainsOnlyKnownTypesAsync()
    {
        var (_, model) = SemanticModelFactory.Create("class C { }");
        var types = PositionalConstructorTypes.Create(model.Compilation);

        await Assert.That(types.Contains(null)).IsFalse();
        await Assert.That(types.Contains(model.Compilation.GetTypeByMetadataName("System.Guid"))).IsTrue();
        await Assert.That(types.Contains(model.Compilation.GetTypeByMetadataName("System.Version"))).IsTrue();
        await Assert.That(types.Contains(model.Compilation.GetTypeByMetadataName("System.TimeSpan"))).IsTrue();
        await Assert.That(types.Contains(model.Compilation.GetTypeByMetadataName("System.DateTimeOffset"))).IsTrue();
        await Assert.That(types.Contains(model.Compilation.GetTypeByMetadataName("System.DateTime"))).IsTrue();
        await Assert.That(types.Contains(model.Compilation.GetTypeByMetadataName("System.Uri"))).IsFalse();
    }
}
