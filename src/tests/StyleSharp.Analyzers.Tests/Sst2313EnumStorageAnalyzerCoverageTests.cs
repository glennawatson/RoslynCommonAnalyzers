// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyStorage = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2313EnumStorageAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2313 keyword mapping of every underlying type.</summary>
public class Sst2313EnumStorageAnalyzerCoverageTests
{
    /// <summary>Checks every non-default underlying type is reported under the default settings.</summary>
    /// <param name="storage">The underlying type keyword.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("sbyte")]
    [Arguments("byte")]
    [Arguments("short")]
    [Arguments("ushort")]
    [Arguments("uint")]
    [Arguments("long")]
    [Arguments("ulong")]
    public Task NonDefaultStorageIsReportedAsync(string storage) =>
        VerifyStorage.VerifyAnalyzerAsync($$"""
            public enum {|SST2313:Sample|} : {{storage}}
            {
                First = 1,
            }
            """);

    /// <summary>Checks an explicit int underlying type is allowed by default.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExplicitIntStorageIsCleanAsync() =>
        VerifyStorage.VerifyAnalyzerAsync("""
            public enum Sample : int
            {
                First = 1,
            }
            """);
}
