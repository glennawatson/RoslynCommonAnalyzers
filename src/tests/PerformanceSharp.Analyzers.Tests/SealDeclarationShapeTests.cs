// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Tests the syntax-only reading of which type declarations can block sealing a class.</summary>
public class SealDeclarationShapeTests
{
    /// <summary>The declarations every case reads.</summary>
    private const string Source =
        """
        class Widget { }
        class Plain { }
        class Derived : Widget { }
        class Holder<T> where T : Widget { }
        partial class Split { }
        partial class Split { void Use<T>() where T : Widget { } }
        class Unconstrained { void Use<T>() { } }
        abstract class Base { public abstract void Use<T>() where T : Widget; }
        class Override : Base { public override void Use<T>() { } }
        delegate void Plain<T>();
        delegate void Constrained<T>() where T : Widget;
        enum Small : byte { }
        class Outer { class Inner : Widget { } }
        class WithDelegate { delegate void Callback(); }
        partial class Spread<T> : Widget where T : Widget { }
        partial class Spread<T> { }
        """;

    /// <summary>Verifies each declaration's base list, type constraints and constrained methods are read from syntax.</summary>
    /// <param name="metadataName">The type's metadata name.</param>
    /// <param name="hasBaseList">Whether a base list is expected.</param>
    /// <param name="hasTypeConstraints">Whether type constraints are expected.</param>
    /// <param name="hasConstrainedMethod">Whether a constrained method is expected.</param>
    /// <param name="hasNestedType">Whether a nested type is expected.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Plain", false, false, false, false)]
    [Arguments("Derived", true, false, false, false)]
    [Arguments("Holder`1", false, true, false, false)]
    [Arguments("Split", false, false, true, false)]
    [Arguments("Unconstrained", false, false, false, false)]
    [Arguments("Base", false, false, true, false)]
    [Arguments("Override", true, false, false, false)]
    [Arguments("Plain`1", false, false, false, false)]
    [Arguments("Constrained`1", false, true, false, false)]
    [Arguments("Small", false, false, false, false)]
    [Arguments("Outer", false, false, false, true)]
    [Arguments("WithDelegate", false, false, false, true)]
    [Arguments("Spread`1", true, true, false, false)]
    public async Task ShapeIsReadFromEveryDeclarationAsync(string metadataName, bool hasBaseList, bool hasTypeConstraints, bool hasConstrainedMethod, bool hasNestedType)
    {
        var type = CreateCompilation().GetTypeByMetadataName(metadataName)!;

        var shape = SealDeclarationShape.Of(type, CancellationToken.None);
        SealDeclarationShape expected = new(hasBaseList, hasTypeConstraints, hasConstrainedMethod, hasNestedType);

        await Assert.That(shape).IsEqualTo(expected);
    }

    /// <summary>Compiles the declarations.</summary>
    /// <returns>The compilation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static CSharpCompilation CreateCompilation() =>
        CSharpCompilation.Create(nameof(SealDeclarationShapeTests), [CSharpSyntaxTree.ParseText(Source)], [RuntimeMetadataReferences.CoreLibrary]);
}
