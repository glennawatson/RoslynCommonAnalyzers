// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1487OverwrittenCollectionElementAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the receiver search of <see cref="Sst1487OverwrittenCollectionElementAnalyzer"/> (SST1487).</summary>
public class Sst1487OverwrittenCollectionElementAnalyzerCoverageTests
{
    /// <summary>Verifies a later write whose whole value is the collection itself keeps the earlier write alive.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LaterValueThatIsTheReceiverIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public void M(object[] items)
                {
                    items[0] = 1;
                    items[0] = items;
                }
            }
            """);

    /// <summary>Verifies a plain overwrite is reported on the earlier write.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PlainOverwriteIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public void M(int[] items)
                {
                    {|SST1487:items[0]|} = 1;
                    items[0] = 2;
                }
            }
            """);

    /// <summary>Verifies an empty element-access argument list under syntax recovery is ignored.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EmptyElementAccessArgumentsAreCleanAsync() =>
        new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                public class C
                {
                    public void M(int[] items)
                    {
                        items[] = 1;
                        items[] = 2;
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
