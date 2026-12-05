// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2247MemberCopyDeconstructionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the tuple element matching of <see cref="Sst2247MemberCopyDeconstructionAnalyzer"/> (SST2247).</summary>
public class Sst2247MemberCopyDeconstructionAnalyzerCoverageTests
{
    /// <summary>Verifies unnamed tuples read through ItemN, named tuples read by name or ItemN, and out-of-order reads.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TupleElementReadsAreMatchedByPositionAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int Unnamed((int, int) pair)
                {
                    {|SST2247:var first = pair.Item1;|}
                    var second = pair.Item2;
                    return first + second;
                }

                public int Named((int X, int Y) point)
                {
                    {|SST2247:var x = point.X;|}
                    var y = point.Y;
                    return x + y;
                }

                public int NamedByPosition((int X, int Y) point)
                {
                    {|SST2247:var x = point.Item1;|}
                    var y = point.Item2;
                    return x + y;
                }

                public int OutOfOrder((int X, int Y) point)
                {
                    var y = point.Y;
                    var x = point.X;
                    return x + y;
                }
            }
            """);

    /// <summary>Verifies a declaration without an initializer does not start a run.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task DeclarationWithoutInitializerIsCleanAsync()
    {
        var test = new Verify.Test
        {
            TestCode = """
                public class C
                {
                    public void M((int, int) pair)
                    {
                        var missing;
                        var second = pair.Item2;
                    }
                }
                """,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
