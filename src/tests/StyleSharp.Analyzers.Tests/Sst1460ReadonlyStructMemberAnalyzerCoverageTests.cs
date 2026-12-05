// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1460ReadonlyStructMemberAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the body position lookup of <see cref="Sst1460ReadonlyStructMemberAnalyzer"/> (SST1460).</summary>
public class Sst1460ReadonlyStructMemberAnalyzerCoverageTests
{
    /// <summary>Verifies a writable ref property whose accessor has no body is not reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BodylessWritableRefPropertyIsCleanAsync() =>
        new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net80,
            TestCode = """
                public struct S
                {
                    public ref int Value { get; }
                }
                """,
            CompilerDiagnostics = CompilerDiagnostics.None,
        }.RunAsync(CancellationToken.None);
}
