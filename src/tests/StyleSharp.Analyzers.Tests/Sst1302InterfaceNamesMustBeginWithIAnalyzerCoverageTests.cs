// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyInterfaceNames = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1302InterfaceNamesMustBeginWithIAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the accepted-name path of <see cref="Sst1302InterfaceNamesMustBeginWithIAnalyzer"/>.</summary>
public class Sst1302InterfaceNamesMustBeginWithIAnalyzerCoverageTests
{
    /// <summary>Verifies an interface whose name starts with a capital I is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InterfaceStartingWithIIsCleanAsync() => VerifyInterfaceNames.VerifyAnalyzerAsync(
            """
            public interface IWidget
            {
            }
            """);
}
