// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Tests the syntax-only check for members a sealed class may not declare.</summary>
public class SealRejectingMembersTests
{
    /// <summary>Verifies each member shape is judged the way the compiler judges it in a sealed class.</summary>
    /// <param name="member">The member declared in the class.</param>
    /// <param name="rejects">Whether the member keeps the class from being sealed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("public void M() { }", false)]
    [Arguments("public virtual void M() { }", true)]
    [Arguments("protected void M() { }", true)]
    [Arguments("protected internal int F;", true)]
    [Arguments("private protected int P { get; set; }", true)]
    [Arguments("protected C() { }", true)]
    [Arguments("protected class Nested { }", true)]
    [Arguments("public int P { get; protected set; }", true)]
    [Arguments("public virtual event System.Action E;", true)]
    [Arguments("public override string ToString() => string.Empty;", false)]
    [Arguments("protected override void Finalize() { }", false)]
    public async Task MemberIsJudgedFromSyntaxAsync(string member, bool rejects)
    {
        var type = CreateType($"public class C {{ {member} }}");
        var expected = rejects ? SealDeclarations.DeclaresRejectingMember : SealDeclarations.Sealable;

        await Assert.That(SealRejectingMembers.Read(type, CancellationToken.None)).IsEqualTo(expected);
    }

    /// <summary>Verifies a rejecting member in any partial declaration counts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RejectingMemberInAnotherPartIsFoundAsync()
    {
        var type = CreateType("public partial class C { } public partial class C { protected void M() { } }");

        await Assert.That(SealRejectingMembers.Read(type, CancellationToken.None)).IsEqualTo(SealDeclarations.DeclaresRejectingMember);
    }

    /// <summary>Verifies a type with no source declaration is reported as such.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MetadataTypeIsNotDeclaredInSourceAsync()
    {
        var compilation = CSharpCompilation.Create(nameof(SealRejectingMembersTests), references: [RuntimeMetadataReferences.CoreLibrary]);
        var type = compilation.GetSpecialType(SpecialType.System_Object);

        await Assert.That(SealRejectingMembers.Read(type, CancellationToken.None)).IsEqualTo(SealDeclarations.NotDeclaredInSource);
    }

    /// <summary>Compiles source and returns its class <c>C</c>.</summary>
    /// <param name="source">The source.</param>
    /// <returns>The class.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static INamedTypeSymbol CreateType(string source) =>
        CSharpCompilation.Create(nameof(SealRejectingMembersTests), [CSharpSyntaxTree.ParseText(source)], [RuntimeMetadataReferences.CoreLibrary])
            .GetTypeByMetadataName("C")!;
}
