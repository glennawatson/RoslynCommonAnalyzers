// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyUnreachableDefault = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2319UnreachableOptionalDefaultAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2319 empty required prefix.</summary>
public class Sst2319UnreachableOptionalDefaultAnalyzerCoverageTests
{
    /// <summary>Checks an optional first parameter shadowed by a parameterless overload is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OptionalFirstParameterWithParameterlessOverloadIsReportedAsync() =>
        VerifyUnreachableDefault.VerifyAnalyzerAsync("""
            public class C
            {
                public void Run(int {|SST2319:value|} = 1)
                {
                }

                public void Run()
                {
                }
            }
            """);
}
