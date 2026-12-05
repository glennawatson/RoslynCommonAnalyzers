// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the table of members a declaration can shadow, and the member description wording.</summary>
public class ShadowedMemberTableCoverageTests
{
    /// <summary>The name of the derived type in the sample sources.</summary>
    private const string DerivedTypeName = "Derived";

    /// <summary>Verifies the description wording for each combination of inherited and property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DescriptionNamesTheMemberKindAsync()
    {
        await Assert.That(new ShadowedMember(IsProperty: true, IsStatic: false, IsInherited: true, HidesInheritedField: false).Description).IsEqualTo("inherited property");
        await Assert.That(new ShadowedMember(IsProperty: false, IsStatic: false, IsInherited: true, HidesInheritedField: false).Description).IsEqualTo("inherited field");
        await Assert.That(new ShadowedMember(IsProperty: true, IsStatic: false, IsInherited: false, HidesInheritedField: false).Description).IsEqualTo("property");
        await Assert.That(new ShadowedMember(IsProperty: false, IsStatic: false, IsInherited: false, HidesInheritedField: false).Description).IsEqualTo("field");
        var staticProperty = new ShadowedMember(IsProperty: true, IsStatic: true, IsInherited: false, HidesInheritedField: false);
        var staticField = new ShadowedMember(IsProperty: false, IsStatic: true, IsInherited: false, HidesInheritedField: false);
        await Assert.That(staticProperty.ContainingTypeDescription).IsEqualTo("containing type's static property");
        await Assert.That(staticField.ContainingTypeDescription).IsEqualTo("containing type's static field");
    }

    /// <summary>Verifies a field of the type that hides an inherited field is marked, but only once and only for fields.</summary>
    /// <param name="name">The member name to look up.</param>
    /// <param name="hides">Whether the member is marked as hiding an inherited field.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Twice", true)]
    [Arguments("Property", false)]
    [Arguments("Plain", false)]
    public async Task HiddenInheritedFieldsAreMarkedOnceAsync(string name, bool hides)
    {
        var (_, model) = SemanticModelFactory.Create(
            """
            class Root { public int Twice; }
            class Middle : Root { public int Twice; public int Property; public int Plain; }
            class Leaf : Middle { public int Twice; public int Property { get; } }
            """);
        var table = ShadowedMemberTable.Create(model.Compilation.GetTypeByMetadataName("Leaf")!);

        await Assert.That(table.TryGet(name, out var member)).IsTrue();
        await Assert.That(member.HidesInheritedField).IsEqualTo(hides);
    }

    /// <summary>Verifies a field of the type hiding an inherited field is marked, and one hiding an inherited property is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FieldHidingInheritedFieldIsMarkedAsync()
    {
        var (_, model) = SemanticModelFactory.Create(
            """
            class Base { public int Value; public int Other { get; } }
            class Derived : Base { public int Value; public int Other; }
            """);
        var table = ShadowedMemberTable.Create(model.Compilation.GetTypeByMetadataName(DerivedTypeName)!);

        await Assert.That(table.TryGet("Value", out var value)).IsTrue();
        await Assert.That(value.HidesInheritedField).IsTrue();
        await Assert.That(table.TryGet("Other", out var other)).IsTrue();
        await Assert.That(other.HidesInheritedField).IsFalse();
        await Assert.That(table.TryGet("Missing", out _)).IsFalse();
    }

    /// <summary>Verifies the visibility of inherited members follows their accessibility.</summary>
    /// <param name="name">The inherited member name.</param>
    /// <param name="visible">Whether the derived type can see the member.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("PublicField", true)]
    [Arguments("ProtectedField", true)]
    [Arguments("ProtectedInternalField", true)]
    [Arguments("InternalField", true)]
    [Arguments("PrivateProtectedField", true)]
    [Arguments("PrivateField", false)]
    public async Task InheritedMembersAreVisibleByAccessibilityAsync(string name, bool visible)
    {
        var (_, model) = SemanticModelFactory.Create(
            """
            class Base
            {
                public int PublicField;
                protected int ProtectedField;
                protected internal int ProtectedInternalField;
                internal int InternalField;
                private protected int PrivateProtectedField;
                private int PrivateField;
            }

            class Derived : Base { }
            """);
        var table = ShadowedMemberTable.Create(model.Compilation.GetTypeByMetadataName(DerivedTypeName)!);

        await Assert.That(table.TryGet(name, out _)).IsEqualTo(visible);
    }

    /// <summary>Verifies an internal member of a base type from another assembly is not visible.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InternalMemberFromAnotherAssemblyIsNotVisibleAsync()
    {
        var library = CSharpCompilation.Create(
            "Library",
            [CSharpSyntaxTree.ParseText("public class Base { internal int InternalField; internal int PrivateProtectedField; public int PublicField; }")],
            RuntimeMetadataReferences.Platform,
            new(OutputKind.DynamicallyLinkedLibrary));
        var references = new List<MetadataReference>(RuntimeMetadataReferences.Platform) { library.ToMetadataReference() };
        var app = CSharpCompilation.Create(
            "App",
            [CSharpSyntaxTree.ParseText("class Derived : Base { }")],
            references,
            new(OutputKind.DynamicallyLinkedLibrary));
        var table = ShadowedMemberTable.Create(app.GetTypeByMetadataName(DerivedTypeName)!);

        await Assert.That(table.TryGet("PublicField", out _)).IsTrue();
        await Assert.That(table.TryGet("InternalField", out _)).IsFalse();
    }

    /// <summary>Verifies a type with nothing shadowable yields the shared empty table.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypeWithoutFieldsOrPropertiesYieldsEmptyTableAsync()
    {
        var (_, model) = SemanticModelFactory.Create("class Plain { void M() { } }");
        var table = ShadowedMemberTable.Create(model.Compilation.GetTypeByMetadataName("Plain")!);

        await Assert.That(table).IsSameReferenceAs(ShadowedMemberTable.Empty);
        await Assert.That(table.TryGet("Anything", out _)).IsFalse();
    }
}
