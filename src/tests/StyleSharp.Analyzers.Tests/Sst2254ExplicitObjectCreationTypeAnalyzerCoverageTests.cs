// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2254ExplicitObjectCreationTypeAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the type name checks of <see cref="Sst2254ExplicitObjectCreationTypeAnalyzer"/> (SST2254).</summary>
public class Sst2254ExplicitObjectCreationTypeAnalyzerCoverageTests
{
    /// <summary>Verifies target-typed creations of tuple and unresolved types are left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task TupleAndUnresolvedTargetsAreCleanAsync()
    {
        var test = new Verify.Test
        {
            TestCode = """
                public class C
                {
                    public void M()
                    {
                        (int, int) pair = new();
                        Missing missing = new();
                        Missing other = new(1, 2);
                    }
                }
                """,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
