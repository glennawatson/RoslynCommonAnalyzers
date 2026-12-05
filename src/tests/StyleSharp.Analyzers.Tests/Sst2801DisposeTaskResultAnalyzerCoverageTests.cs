// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyTaskResult = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2801DisposeTaskResultAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2801 disposal contract check on the task result type.</summary>
public class Sst2801DisposeTaskResultAnalyzerCoverageTests
{
    /// <summary>Checks a task whose result type is the disposal interface itself is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TaskOfDisposableInterfaceIsReportedAsync() =>
        VerifyTaskResult.VerifyAnalyzerAsync("""
            using System;
            using System.Threading.Tasks;

            class C
            {
                void M()
                {
                    using var pending = {|SST2801:Load()|};
                }

                static Task<IDisposable> Load() => Task.FromResult<IDisposable>(null);
            }
            """);
}
