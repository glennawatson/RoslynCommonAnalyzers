// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for binary floating-point type classification.</summary>
public class FloatingPointTypesCoverageTests
{
    /// <summary>Verifies an unresolved type is not a floating-point type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullTypeIsNotFloatingPointAsync()
    {
        await Assert.That(FloatingPointTypes.IsBinaryFloatingPoint(null)).IsFalse();
        await Assert.That(FloatingPointTypes.TryGetKeyword(null, out var keyword, out var isNullable)).IsFalse();
        await Assert.That(keyword).IsEqualTo(string.Empty);
        await Assert.That(isNullable).IsFalse();
    }

    /// <summary>Verifies each type classifies to the expected keyword and nullability.</summary>
    /// <param name="typeName">The C# type text of a field.</param>
    /// <param name="expectedKeyword">The expected keyword, or an empty string when the type is not floating point.</param>
    /// <param name="expectedNullable">Whether the type is the nullable form.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("double", "double", false)]
    [Arguments("float", "float", false)]
    [Arguments("double?", "double", true)]
    [Arguments("float?", "float", true)]
    [Arguments("int", "", false)]
    [Arguments("int?", "", true)]
    [Arguments("decimal", "", false)]
    public async Task TypesClassifyToKeywordsAsync(string typeName, string expectedKeyword, bool expectedNullable)
    {
        var (_, model) = SemanticModelFactory.Create($"class C {{ {typeName} Field; }}");
        var field = (IFieldSymbol)model.Compilation.GetTypeByMetadataName("C")!.GetMembers("Field")[0];

        var matched = FloatingPointTypes.TryGetKeyword(field.Type, out var keyword, out var isNullable);

        await Assert.That(matched).IsEqualTo(expectedKeyword.Length > 0);
        await Assert.That(keyword).IsEqualTo(expectedKeyword);
        await Assert.That(isNullable).IsEqualTo(expectedNullable);
    }
}
