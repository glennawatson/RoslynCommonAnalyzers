// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for reading tuple element positions from member names.</summary>
public class TupleHelpersCoverageTests
{
    /// <summary>Verifies only <c>Item</c> followed by digits that form a positive position is accepted.</summary>
    /// <param name="name">The member name.</param>
    /// <param name="expected">Whether a position is read.</param>
    /// <param name="expectedPosition">The expected position, or zero when none is read.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Item1", true, 1)]
    [Arguments("Item12", true, 12)]
    [Arguments("Item", false, 0)]
    [Arguments("Element1", false, 0)]
    [Arguments("ItemX", false, 0)]
    [Arguments("Item1x", false, 0)]
    [Arguments("Item0", false, 0)]
    [Arguments("", false, 0)]
    public async Task ItemPositionRequiresDigitsAsync(string name, bool expected, int expectedPosition)
    {
        await Assert.That(TupleHelpers.TryGetItemPosition(name, out var position)).IsEqualTo(expected);
        await Assert.That(position).IsEqualTo(expectedPosition);
    }

    /// <summary>Verifies a positional field maps to its element name only when the tuple names that element.</summary>
    /// <param name="positionalName">The positional field name.</param>
    /// <param name="expected">The expected preferred name, or <see langword="null"/> when none.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Item1", "First")]
    [Arguments("Item2", null)]
    [Arguments("Item3", null)]
    [Arguments("Rest", null)]
    public async Task PreferredElementNameFollowsTheNamedElementAsync(string positionalName, string? expected)
    {
        var (_, model) = SemanticModelFactory.Create("class C { (int First, int) Field; }");
        var field = (IFieldSymbol)model.Compilation.GetTypeByMetadataName("C")!.GetMembers("Field")[0];

        var found = TupleHelpers.TryGetPreferredTupleElementName((INamedTypeSymbol)field.Type, positionalName, out var preferred);

        await Assert.That(found).IsEqualTo(expected is not null);
        await Assert.That(preferred).IsEqualTo(expected);
    }
}
