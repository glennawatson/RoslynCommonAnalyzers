// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for mutable collection type detection on types that are not named types.</summary>
public class MutableCollectionTypesCoverageTests
{
    /// <summary>Verifies the kind of a field's type decides whether it counts as a mutable collection.</summary>
    /// <param name="typeText">The field's type text.</param>
    /// <param name="expected">Whether the type is mutable.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("int[]", true)]
    [Arguments("System.Collections.Generic.List<int>", true)]
    [Arguments("string", false)]
    [Arguments("T", false)]
    [Arguments("T[]", true)]
    [Arguments("dynamic", false)]
    public async Task FieldTypeKindDecidesMutabilityAsync(string typeText, bool expected)
    {
        var (_, model) = SemanticModelFactory.Create($"class C<T> {{ {typeText} Field; }}");
        var field = (IFieldSymbol)model.Compilation.GetTypeByMetadataName("C`1")!.GetMembers("Field")[0];
        var types = new MutableCollectionTypes(model.Compilation);

        await Assert.That(types.IsMutable(field.Type)).IsEqualTo(expected);
    }
}
