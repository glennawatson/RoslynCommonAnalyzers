// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the enum switch label and pattern analysis.</summary>
public sealed class EnumSwitchCoverageCoverageTests
{
    /// <summary>The source whose enum switches the tests inspect.</summary>
    private const string Source =
        """
        using static E;
        enum E { A, B, C }
        class C
        {
            void Parenthesized(E e) { switch (e) { case (E.A): break; } }
            void ParenthesizedPattern(E e) { switch (e) { case (E.A or E.B): break; } }
            void Simple(E e) { switch (e) { case A: break; } }
            void Foreign(E e) { switch (e) { case F.A: break; } }
            void Casted(E e) { switch (e) { case (E)1: break; } }
            void NotConstant(E e, E other) { switch (e) { case (other): break; } }
            void Alternatives(E e) { switch (e) { case E.A or E.B: break; } }
            void Negated(E e) { switch (e) { case not E.A: break; } }
            void Declared(E e) { switch (e) { case var other: break; } }
            void Defaulted(E e) { switch (e) { default: break; } }
            void Guarded(E e, bool flag) { switch (e) { case E.A when flag: break; } }
            void Conjunction(E e) { switch (e) { case E.A and not E.B: break; } }
        }
        enum F { A }
        """;

    /// <summary>The source with a member that shadows the enum name.</summary>
    private const string ShadowSource =
        """
        enum Color { Red }
        class C
        {
            int Color;
            void M() { }
        }
        class D
        {
            void M() { }
        }
        class P
        {
            void M(int Color) { }
        }
        """;

    /// <summary>Verifies which label shapes cover a value, with and without guarded labels counting.</summary>
    /// <param name="method">The method holding the switch.</param>
    /// <param name="valueName">The enum value to look for.</param>
    /// <param name="covered">Whether the label counts as covering the value.</param>
    /// <param name="named">Whether the value is named by any label, guarded or not.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Parenthesized", "A", true, true)]
    [Arguments("ParenthesizedPattern", "B", true, true)]
    [Arguments("Simple", "A", true, true)]
    [Arguments("Foreign", "A", false, false)]
    [Arguments("Casted", "A", false, false)]
    [Arguments("Casted", "B", true, true)]
    [Arguments("NotConstant", "A", false, false)]
    [Arguments("Alternatives", "A", true, true)]
    [Arguments("Alternatives", "B", true, true)]
    [Arguments("Alternatives", "C", false, false)]
    [Arguments("Negated", "A", false, false)]
    [Arguments("Declared", "A", false, false)]
    [Arguments("Defaulted", "A", false, false)]
    [Arguments("Guarded", "A", false, true)]
    [Arguments("Conjunction", "A", false, false)]
    public async Task LabelShapesDecideCoverageAsync(string method, string valueName, bool covered, bool named)
    {
        var (root, model) = SemanticModelFactory.Create(Source);
        var enumType = (INamedTypeSymbol)model.GetDeclaredSymbol((EnumDeclarationSyntax)root.Members[0])!;
        var field = (IFieldSymbol)enumType.GetMembers(valueName)[0];
        var switchStatement = FindSwitch(root, method);

        await Assert.That(EnumSwitchCoverage.IsCaseLabelCovered(field, switchStatement, model, CancellationToken.None)).IsEqualTo(covered);
        await Assert.That(EnumSwitchCoverage.IsNamedByAnyLabel(field, switchStatement, model, CancellationToken.None)).IsEqualTo(named);
    }

    /// <summary>Verifies the shortest name is used where it binds and the qualified name where a member shadows it.</summary>
    /// <param name="typeIndex">The index of the class whose method body the name is written in.</param>
    /// <param name="expected">The expected written type name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1, "global::Color")]
    [Arguments(2, "Color")]
    [Arguments(3, "global::Color")]
    public async Task TypePrefixForQualifiesTheNameWhenShadowedAsync(int typeIndex, string expected)
    {
        var (root, model) = SemanticModelFactory.Create(ShadowSource);
        var enumType = (INamedTypeSymbol)model.GetDeclaredSymbol((EnumDeclarationSyntax)root.Members[0])!;
        var field = (IFieldSymbol)enumType.GetMembers("Red")[0];
        var type = (ClassDeclarationSyntax)root.Members[typeIndex];
        var method = (MethodDeclarationSyntax)type.Members[type.Members.Count - 1];

        await Assert.That(EnumSwitchCoverage.TypePrefixFor(field, model, method.Body!.SpanStart)).IsEqualTo(expected);
    }

    /// <summary>Finds the switch statement inside a named method of the source.</summary>
    /// <param name="root">The compilation unit root.</param>
    /// <param name="method">The method name.</param>
    /// <returns>The switch statement.</returns>
    /// <exception cref="InvalidOperationException">The method holds no switch statement.</exception>
    private static SwitchStatementSyntax FindSwitch(CompilationUnitSyntax root, string method)
    {
        foreach (var node in root.DescendantNodes())
        {
            if (node is MethodDeclarationSyntax declaration && declaration.Identifier.ValueText == method)
            {
                foreach (var inner in declaration.DescendantNodes())
                {
                    if (inner is SwitchStatementSyntax switchStatement)
                    {
                        return switchStatement;
                    }
                }
            }
        }

        throw new InvalidOperationException($"No switch in '{method}'.");
    }
}
