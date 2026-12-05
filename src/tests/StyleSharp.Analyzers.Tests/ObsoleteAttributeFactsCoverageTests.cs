// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the obsolete attribute target lookup on attributes with no owning declaration.</summary>
public class ObsoleteAttributeFactsCoverageTests
{
    /// <summary>Verifies an attribute detached from any declaration has no target to report and is never bound.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DetachedAttributeHasNoTargetAsync()
    {
        var (_, model) = SemanticModelFactory.Create("class C { }");
        var attribute = SyntaxFactory.Attribute(SyntaxFactory.ParseName("System.Obsolete"));

        await Assert.That(ObsoleteAttributeFacts.GetFrameworkObsoleteTarget(model, attribute, CancellationToken.None)).IsNull();
        await Assert.That(ObsoleteAttributeFacts.GetAnnotatedName(null)).IsEqualTo(string.Empty);
    }
}
