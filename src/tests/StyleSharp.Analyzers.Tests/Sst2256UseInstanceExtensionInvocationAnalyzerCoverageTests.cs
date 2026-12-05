// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2256UseInstanceExtensionInvocationAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the rebind check of <see cref="Sst2256UseInstanceExtensionInvocationAnalyzer"/> (SST2256).</summary>
public class Sst2256UseInstanceExtensionInvocationAnalyzerCoverageTests
{
    /// <summary>Verifies a static-form call is left alone when an instance method of the same name would win.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InstanceMethodShadowsExtensionIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class Widget
            {
                public int Measure() => 1;
            }

            public static class WidgetExtensions
            {
                public static int Measure(this Widget widget) => 2;
            }

            public class C
            {
                public int M(Widget widget) => WidgetExtensions.Measure(widget);
            }
            """);
}
