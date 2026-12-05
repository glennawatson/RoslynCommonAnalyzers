// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.CodeFixes;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="NodeReplacement"/>.</summary>
public class NodeReplacementCoverageTests
{
    /// <summary>Verifies the edit deconstructs into the original node and its replacement.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task EditDeconstructsIntoOriginalAndReplacementAsync()
    {
        var original = SyntaxFactory.ParseExpression("a");
        var replacement = SyntaxFactory.ParseExpression("b");
        var edit = new NodeReplacement(original, replacement);

        var (deconstructedOriginal, deconstructedReplacement) = edit;

        await Assert.That(deconstructedOriginal).IsSameReferenceAs(original);
        await Assert.That(deconstructedReplacement).IsSameReferenceAs(replacement);
        await Assert.That(edit.RewriteCurrent).IsNull();
    }
}
