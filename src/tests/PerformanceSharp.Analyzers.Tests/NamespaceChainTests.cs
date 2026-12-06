// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Tests for <see cref="NamespaceChain"/>.</summary>
public class NamespaceChainTests
{
    /// <summary>The top-level namespace name the tests match.</summary>
    private const string SystemName = "System";

    /// <summary>The namespaces each test resolves its marker type from.</summary>
    private const string Source = """
        namespace System { public class InSystem { } }
        namespace Outer.System { public class InOuterSystem { } }
        namespace Other { public class InOther { } }
        namespace System.Collections.Generic { public class InGeneric { } }
        namespace Outer.System.Collections.Generic { public class InOuterGeneric { } }
        namespace System.Other.Generic { public class InOtherGeneric { } }
        public class InGlobal { }
        """;

    /// <summary>Verifies only a top-level namespace with the exact name matches.</summary>
    /// <param name="typeName">The marker type whose namespace is tested.</param>
    /// <param name="expected">Whether the namespace is the top-level <c>System</c>.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("System.InSystem", true)]
    [Arguments("Outer.System.InOuterSystem", false)]
    [Arguments("Other.InOther", false)]
    [Arguments("InGlobal", false)]
    public async Task TopLevelMatchesOnlyTheExactRootNamespaceAsync(string typeName, bool expected) =>
        await Assert.That(NamespaceChain.IsTopLevel(ResolveNamespace(typeName), SystemName)).IsEqualTo(expected);

    /// <summary>Verifies a missing namespace never matches.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TopLevelRejectsAMissingNamespaceAsync() =>
        await Assert.That(NamespaceChain.IsTopLevel(null, SystemName)).IsFalse();

    /// <summary>Verifies only the exact namespace chain under the global namespace matches.</summary>
    /// <param name="typeName">The marker type whose namespace is tested.</param>
    /// <param name="expected">Whether the namespace is <c>System.Collections.Generic</c>.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("System.Collections.Generic.InGeneric", true)]
    [Arguments("Outer.System.Collections.Generic.InOuterGeneric", false)]
    [Arguments("System.Other.Generic.InOtherGeneric", false)]
    [Arguments("System.InSystem", false)]
    public async Task ChainMatchesOnlyTheExactNamespaceAsync(string typeName, bool expected) =>
        await Assert.That(NamespaceChain.Is(ResolveNamespace(typeName), ["Generic", "Collections", SystemName])).IsEqualTo(expected);

    /// <summary>Resolves the containing namespace of a marker type declared in <see cref="Source"/>.</summary>
    /// <param name="typeName">The marker type's metadata name.</param>
    /// <returns>The type's containing namespace.</returns>
    private static INamespaceSymbol ResolveNamespace(string typeName)
    {
        var compilation = CSharpCompilation.Create("Namespaces", [CSharpSyntaxTree.ParseText(Source)]);
        return compilation.GetTypeByMetadataName(typeName)!.ContainingNamespace;
    }
}
