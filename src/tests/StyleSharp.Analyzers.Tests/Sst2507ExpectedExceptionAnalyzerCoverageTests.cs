// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using VerifyExpectedException = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2507ExpectedExceptionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for compilations without a test framework in <see cref="Sst2507ExpectedExceptionAnalyzer"/>.</summary>
public class Sst2507ExpectedExceptionAnalyzerCoverageTests
{
    /// <summary>Verifies an attribute spelled like the expected-exception marker is ignored when no framework defines it.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExpectedExceptionWithoutFrameworkIsCleanAsync() => VerifyExpectedException.VerifyAnalyzerAsync(
            """
            public class C
            {
                [{|CS0246:{|CS0246:ExpectedException|}|}]
                public void M()
                {
                }
            }
            """);

    /// <summary>Verifies a generic attribute on a method is ignored by the expected-exception name check.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GenericAttributeNameIsCleanAsync() =>
        new VerifyExpectedException.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                public class C
                {
                    [Marker<int>]
                    public void M()
                    {
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
