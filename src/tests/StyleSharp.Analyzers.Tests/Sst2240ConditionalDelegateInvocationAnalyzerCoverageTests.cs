// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2240ConditionalDelegateInvocationAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the symbol checks of <see cref="Sst2240ConditionalDelegateInvocationAnalyzer"/> (SST2240).</summary>
public class Sst2240ConditionalDelegateInvocationAnalyzerCoverageTests
{
    /// <summary>Verifies a guard over a name that does not bind is left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task UnboundGuardedNameIsCleanAsync()
    {
        var test = new Verify.Test
        {
            TestCode = """
                public class C
                {
                    public void M(object value)
                    {
                        if (handler != null)
                        {
                            handler();
                        }

                        if (Target != null)
                        {
                            Target();
                        }

                        if (value != null)
                        {
                            value();
                        }
                    }

                    private static void Target()
                    {
                    }
                }
                """,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
