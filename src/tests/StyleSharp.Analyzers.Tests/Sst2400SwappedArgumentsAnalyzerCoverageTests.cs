// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using VerifySwappedArguments = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2400SwappedArgumentsAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers unresolved calls, non-identifier arguments and ref mismatches in <see cref="Sst2400SwappedArgumentsAnalyzer"/>.</summary>
public class Sst2400SwappedArgumentsAnalyzerCoverageTests
{
    /// <summary>Verifies a call that does not bind is left to the compiler.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task UnresolvedCallIsCleanAsync()
    {
        const string Source = """
            public class C
            {
                public void Call()
                {
                    int a = 1;
                    int b = 2;
                    {|CS0103:Missing|}(b, a);
                }
            }
            """;
        await VerifySwappedArguments.VerifyAnalyzerAsync(Source);
    }

    /// <summary>Verifies a call mixing identifiers and literals with every identifier in place is clean.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task LiteralBetweenIdentifiersIsCleanAsync()
    {
        const string Source = """
            public class C
            {
                public void M(int a, int x, int b)
                {
                }

                public void Call()
                {
                    int a = 1;
                    int b = 2;
                    M(a, 1, b);
                }
            }
            """;
        await VerifySwappedArguments.VerifyAnalyzerAsync(Source);
    }

    /// <summary>Verifies arguments that trade names but differ in reference kind are not reported.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task DifferentReferenceKindsAreCleanAsync()
    {
        const string Source = """
            public class C
            {
                public void M(ref int a, int b)
                {
                }

                public void Call()
                {
                    int a = 1;
                    int b = 2;
                    M(ref b, a);
                }
            }
            """;
        await VerifySwappedArguments.VerifyAnalyzerAsync(Source);
    }
}
