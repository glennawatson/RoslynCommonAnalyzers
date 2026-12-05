// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyUnusedReceiver = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1708UnusedExtensionReceiverAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1708 bodiless extension method.</summary>
public class Sst1708UnusedExtensionReceiverAnalyzerCoverageTests
{
    /// <summary>Checks an extension method with no body has no receiver usage to inspect.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExternExtensionMethodIsCleanAsync() =>
        VerifyUnusedReceiver.VerifyAnalyzerAsync("""
            public static class NativeExtensions
            {
                public static extern void Touch(this string value);
            }
            """);
}
