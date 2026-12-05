// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyGenericNull = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2493NullComparisonOnUnconstrainedGenericAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2493 constraint inspection.</summary>
public class Sst2493NullComparisonOnUnconstrainedGenericAnalyzerCoverageTests
{
    /// <summary>Checks a base-class constraint pins the parameter to a reference type.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BaseClassConstraintIsCleanAsync() =>
        VerifyGenericNull.VerifyAnalyzerAsync("""
            using System;

            class C
            {
                bool M<T>(T value) where T : Exception => value == null;
            }
            """);

    /// <summary>Checks an interface constraint still permits a value type and is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InterfaceConstraintIsReportedAsync() =>
        VerifyGenericNull.VerifyAnalyzerAsync("""
            using System;

            class C
            {
                bool M<T>(T value) where T : IDisposable => {|SST2493:value == null|};
            }
            """);
}
