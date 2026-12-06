// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;
using VerifyExplicitCollection = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2101ExplicitCollectionExpressionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers target-type rejection paths of <see cref="Sst2101ExplicitCollectionExpressionAnalyzer"/>.</summary>
public class Sst2101ExplicitCollectionExpressionAnalyzerCoverageTests
{
    /// <summary>Verifies an expression that is not a collection creation has no initializer.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task NonCreationExpressionHasNoInitializerAsync()
    {
        var expression = SyntaxFactory.ParseExpression("1");
        var found = Sst2101ExplicitCollectionExpressionAnalyzer.TryGetInitializer(expression, out var initializer);
        await Assert.That(found).IsFalse();
        await Assert.That(initializer).IsNull();
    }

    /// <summary>Verifies a creation converted to a type that is not an accepted collection is left alone.</summary>
    /// <param name="declaration">The member declaration holding the creation.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("public object Values = new int[] { 1, 2 };")]
    [Arguments("public dynamic Values = new int[] { 1, 2 };")]
    [Arguments("public void CallDynamic(dynamic d) => d(new int[] { 1, 2 });")]
    public async Task UnacceptedTargetTypeIsCleanAsync(string declaration)
    {
        var source = $"public class C {{ {declaration} }}";
        var test = new VerifyExplicitCollection.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
