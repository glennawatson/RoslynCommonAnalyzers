// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyEnumOrder = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1222EnumMemberOrderAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for attribute names and oversized values in <see cref="Sst1222EnumMemberOrderAnalyzer"/>.</summary>
public class Sst1222EnumMemberOrderAnalyzerCoverageTests
{
    /// <summary>Verifies an enum with a ulong value beyond the range of long is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OversizedUnsignedValueIsCleanAsync() => VerifyEnumOrder.VerifyAnalyzerAsync(
            """
            public enum Big : ulong
            {
                Small = 1,
                Huge = 18446744073709551615,
            }
            """);

    /// <summary>Verifies a generic attribute on an enum is not mistaken for the flags attribute and out-of-order values are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GenericAttributeDoesNotMakeAFlagsEnumAsync() => VerifyEnumOrder.VerifyAnalyzerAsync(
            """
            public sealed class MarkerAttribute<T> : System.Attribute
            {
            }

            [Marker<int>]
            public enum Level
            {
                High = 3,
                {|SST1222:Low|} = 1,
            }
            """);
}
