// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyPropertyValue = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.PropertyValueDocumentationAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the property value documentation that has text.</summary>
public class PropertyValueDocumentationAnalyzerCoverageTests
{
    /// <summary>Checks a property whose value element has text is clean.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ValueElementWithTextIsCleanAsync() =>
        VerifyPropertyValue.VerifyAnalyzerAsync("""
            public class C
            {
                /// <summary>Gets the amount.</summary>
                /// <value>The amount in whole units.</value>
                public int Amount { get; }
            }
            """);
}
