// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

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

    /// <summary>Verifies the descriptors of the types that loaded are still mapped when other types fail to load.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypesThatLoadAreMappedWhenOthersFailAsync()
    {
        var map = SuppressionCategoryResolver.BuildCategoryMap(new PartlyLoadableAssembly());

        await Assert.That(map.Count).IsEqualTo(1);
        await Assert.That(map[DescriptorHolder.Descriptor.Id]).IsEqualTo(DescriptorHolder.Descriptor.Category);
    }

    /// <summary>Declares one descriptor for the category map to find.</summary>
    public static class DescriptorHolder
    {
        /// <summary>The descriptor the map should record.</summary>
        public static readonly DiagnosticDescriptor Descriptor = new("TEST001", "Test", "Test", "TestCategory", DiagnosticSeverity.Warning, isEnabledByDefault: true);
    }

    /// <summary>An assembly whose type list fails to load, leaving one loaded type and one gap.</summary>
    private sealed class PartlyLoadableAssembly : System.Reflection.Assembly
    {
        /// <inheritdoc/>
        public override Type[] GetTypes() =>
            throw new System.Reflection.ReflectionTypeLoadException([typeof(DescriptorHolder), null], [new TypeLoadException()]);
    }
}
