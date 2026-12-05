// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the authored-member and accessibility keyword helpers.</summary>
public class MemberAccessibilityCoverageTests
{
    /// <summary>Verifies a parameter symbol is not an authored member.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ParameterIsNotAnAuthoredMemberAsync()
    {
        var (_, model) = SemanticModelFactory.Create("class C { void M(int value) { } }");
        var method = (IMethodSymbol)model.Compilation.GetTypeByMetadataName("C")!.GetMembers("M")[0];

        await Assert.That(MemberAccessibility.IsAuthored(method.Parameters[0])).IsFalse();
        await Assert.That(MemberAccessibility.IsAuthored(method.ContainingNamespace)).IsFalse();
    }

    /// <summary>Verifies authored members of each kind qualify and constructors, overrides and implicit members do not.</summary>
    /// <param name="memberName">The member to inspect on the sample type.</param>
    /// <param name="expected">Whether the member is authored.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Method", true)]
    [Arguments("Property", true)]
    [Arguments("Field", true)]
    [Arguments("Event", true)]
    [Arguments("Nested", true)]
    [Arguments("ToString", false)]
    [Arguments(".ctor", false)]
    public async Task MemberKindsDecideAuthorshipAsync(string memberName, bool expected)
    {
        var (_, model) = SemanticModelFactory.Create(
            """
            class Sample
            {
                public void Method() { }
                public int Property { get; set; }
                public int Field;
                public event System.EventHandler? Event;
                public class Nested { }
                public override string ToString() => string.Empty;
            }
            """);
        var member = model.Compilation.GetTypeByMetadataName("Sample")!.GetMembers(memberName)[0];

        await Assert.That(MemberAccessibility.IsAuthored(member)).IsEqualTo(expected);
    }

    /// <summary>Verifies each accessibility maps to its keyword and an unwritable one to its enum name.</summary>
    /// <param name="accessibility">The accessibility value.</param>
    /// <param name="expected">The expected keyword text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Accessibility.Public, "public")]
    [Arguments(Accessibility.ProtectedOrInternal, "protected internal")]
    [Arguments(Accessibility.Protected, "protected")]
    [Arguments(Accessibility.Internal, "internal")]
    [Arguments(Accessibility.ProtectedAndInternal, "private protected")]
    [Arguments(Accessibility.Private, "private")]
    [Arguments(Accessibility.NotApplicable, "NotApplicable")]
    public async Task KeywordSpellsTheAccessibilityAsync(Accessibility accessibility, string expected) =>
        await Assert.That(MemberAccessibility.Keyword(accessibility)).IsEqualTo(expected);
}
