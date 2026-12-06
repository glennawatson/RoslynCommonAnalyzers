// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Tests for <see cref="SealBlockedTypes"/>.</summary>
public class SealBlockedTypesTests
{
    /// <summary>The declarations every case reads.</summary>
    private const string Source = """
        public interface IMarker { }
        public class Implementer : IMarker { }
        public struct Value : IMarker { }
        public class Parent { }
        public class Child : Parent { }
        """;

    /// <summary>Verifies only a class named as a base class is blocked, and a base list of interfaces blocks nothing.</summary>
    /// <param name="metadataName">The type's metadata name.</param>
    /// <param name="expected">Whether the type must stay unsealed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Parent", true)]
    [Arguments("Child", false)]
    [Arguments("Implementer", false)]
    [Arguments("Value", false)]
    public async Task OnlyBaseClassesAreBlockedAsync(string metadataName, bool expected)
    {
        var compilation = CSharpCompilation.Create("SealBlocked", [CSharpSyntaxTree.ParseText(Source)], [RuntimeMetadataReferences.CoreLibrary]);
        var blocked = SealBlockedTypes.Build(compilation, CancellationToken.None);

        await Assert.That(blocked.Contains(compilation.GetTypeByMetadataName(metadataName)!)).IsEqualTo(expected);
    }
}
