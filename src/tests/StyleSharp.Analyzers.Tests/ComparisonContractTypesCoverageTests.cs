// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the comparison contract helper when a contract is absent from the framework.</summary>
public class ComparisonContractTypesCoverageTests
{
    /// <summary>The source declaring a type that implements generic and non-generic comparison contracts.</summary>
    private const string Source = "class Sample : System.IComparable<int>, System.IComparable { public int CompareTo(int other) => 0; public int CompareTo(object? other) => 0; }";

    /// <summary>The metadata name of the sample type.</summary>
    private const string SampleTypeName = "Sample";

    /// <summary>Verifies no contracts are produced when the compilation has no framework references at all.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CompilationWithoutFrameworkHasNoContractsAsync()
    {
        var compilation = CSharpCompilation.Create("NoFramework", [CSharpSyntaxTree.ParseText("class C { }")]);

        await Assert.That(ComparisonContractTypes.Create(compilation)).IsNull();
    }

    /// <summary>Verifies an absent generic contract yields no implemented argument.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AbsentGenericContractHasNoImplementedArgumentAsync()
    {
        var (_, model) = SemanticModelFactory.Create(Source);
        var sample = model.Compilation.GetTypeByMetadataName(SampleTypeName)!;

        await Assert.That(ComparisonContractTypes.GetImplementedArgument(sample, null)).IsNull();
    }

    /// <summary>Verifies an absent non-generic contract is never implemented.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AbsentNonGenericContractIsNeverImplementedAsync()
    {
        var (_, model) = SemanticModelFactory.Create(Source);
        var sample = model.Compilation.GetTypeByMetadataName(SampleTypeName)!;

        await Assert.That(ComparisonContractTypes.Implements(sample, null)).IsFalse();
    }

    /// <summary>Verifies a present generic contract yields its bound argument and a present non-generic one is implemented.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PresentContractsAreFoundAsync()
    {
        var (_, model) = SemanticModelFactory.Create(Source);
        var contracts = ComparisonContractTypes.Create(model.Compilation)!.Value;
        var sample = model.Compilation.GetTypeByMetadataName(SampleTypeName)!;

        await Assert.That(ComparisonContractTypes.GetImplementedArgument(sample, contracts.ComparableOfT)!.SpecialType).IsEqualTo(SpecialType.System_Int32);
        await Assert.That(ComparisonContractTypes.GetImplementedArgument(sample, contracts.EquatableOfT)).IsNull();
        await Assert.That(ComparisonContractTypes.Implements(sample, contracts.Comparable)).IsTrue();
        await Assert.That(ComparisonContractTypes.Implements(sample, contracts.Comparer)).IsFalse();
    }
}
