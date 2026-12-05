// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyNotImplemented = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2485NotImplementedExceptionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2485 namespace check.</summary>
public class Sst2485NotImplementedExceptionAnalyzerCoverageTests
{
    /// <summary>Checks a same-named exception in a nested System namespace is not the framework type.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NestedSystemNamespaceLookalikeIsCleanAsync() =>
        VerifyNotImplemented.VerifyAnalyzerAsync("""
            namespace Outer.System
            {
                public class NotImplementedException : global::System.Exception
                {
                }

                public class C
                {
                    public void M() => throw new NotImplementedException();
                }
            }
            """);
}
