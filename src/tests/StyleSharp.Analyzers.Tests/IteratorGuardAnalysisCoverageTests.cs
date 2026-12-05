// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers guard recognition in <see cref="IteratorGuardAnalysis"/>.</summary>
public class IteratorGuardAnalysisCoverageTests
{
    /// <summary>Verifies how many leading statements count as argument guards.</summary>
    /// <param name="guard">The first statement of the iterator.</param>
    /// <param name="expected">The expected number of leading guards.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("if (x == null) return;", 0)]
    [Arguments("if (x == null) throw new System.ArgumentNullException(nameof(x));", 1)]
    [Arguments("System.ArgumentNullException.ThrowIfNull(x);", 1)]
    [Arguments("ArgumentNullException.ThrowIfNull(x);", 1)]
    [Arguments("Make().ThrowIfNull(x);", 0)]
    [Arguments("(Make()).ThrowIfNull(x);", 0)]
    [Arguments("System.ArgumentNullException.Other(x);", 0)]
    public async Task LeadingGuardsAreCountedAsync(string guard, int expected)
    {
        var source = $"class C {{ System.Collections.Generic.IEnumerable<int> M(string x) {{ {guard} yield return 1; }} }}";
        var method = (MethodDeclarationSyntax)((ClassDeclarationSyntax)SyntaxFactory.ParseCompilationUnit(source).Members[0]).Members[0];
        var count = IteratorGuardAnalysis.CountLeadingGuards(method.Body!, method.ParameterList);
        await Assert.That(count).IsEqualTo(expected);
    }
}
