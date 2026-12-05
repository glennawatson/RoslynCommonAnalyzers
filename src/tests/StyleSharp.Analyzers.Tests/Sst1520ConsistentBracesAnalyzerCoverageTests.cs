// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1520ConsistentBracesAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the consistent braces rule (SST1520) across else-if chains.</summary>
public class Sst1520ConsistentBracesAnalyzerCoverageTests
{
    /// <summary>Verifies a chain whose later else-if is unbraced is reported once, on the top of the chain.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MixedElseIfChainIsReportedOnTopIfAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void M(bool a, bool b)
                {
                    {|SST1520:if|} (a)
                    {
                        System.Console.WriteLine(1);
                    }
                    else if (b)
                        System.Console.WriteLine(2);
                }
            }
            """);

    /// <summary>Verifies a fully braced else-if chain ending in a final else is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BracedElseIfChainIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void M(bool a, bool b)
                {
                    if (a)
                    {
                        System.Console.WriteLine(1);
                    }
                    else if (b)
                    {
                        System.Console.WriteLine(2);
                    }
                    else
                    {
                        System.Console.WriteLine(3);
                    }
                }
            }
            """);
}
