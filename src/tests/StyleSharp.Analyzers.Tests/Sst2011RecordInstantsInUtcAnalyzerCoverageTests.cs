// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using VerifyRecordUtc = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2011RecordInstantsInUtcAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the assignment shapes handled by <see cref="Sst2011RecordInstantsInUtcAnalyzer"/>.</summary>
public class Sst2011RecordInstantsInUtcAnalyzerCoverageTests
{
    /// <summary>Verifies a coalescing assignment of the local clock is not treated as a plain store.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CoalescingAssignmentIsCleanAsync() => RunAsync(
            """
            using System;

            public class C
            {
                private DateTime? _seen;

                public void M()
                {
                    _seen ??= DateTime.Now;
                }
            }
            """);

    /// <summary>Verifies storing the local clock into a local variable is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StoreIntoLocalIsCleanAsync() => RunAsync(
            """
            using System;

            public class C
            {
                public DateTime M()
                {
                    DateTime stamp = default;
                    stamp = DateTime.Now;
                    return stamp.Date;
                }
            }
            """);

    /// <summary>Runs the analyzer against the .NET 8 reference set.</summary>
    /// <param name="source">The markup source.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyRecordUtc.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
