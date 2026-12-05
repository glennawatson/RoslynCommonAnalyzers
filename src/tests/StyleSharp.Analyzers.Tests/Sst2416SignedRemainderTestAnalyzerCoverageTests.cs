// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifySignedRemainder = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2416SignedRemainderTestAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers a lookalike big integer type in <see cref="Sst2416SignedRemainderTestAnalyzer"/>.</summary>
public class Sst2416SignedRemainderTestAnalyzerCoverageTests
{
    /// <summary>Verifies a type named BigInteger outside System.Numerics is not treated as signed.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task LookalikeBigIntegerIsCleanAsync()
    {
        const string Source = """
            namespace Foo
            {
                public struct BigInteger
                {
                    public static int operator %(BigInteger left, int right) => 0;
                }
            }

            public class C
            {
                public bool M(Foo.BigInteger number) => number % 2 == 1;
            }
            """;
        var test = new VerifySignedRemainder.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
