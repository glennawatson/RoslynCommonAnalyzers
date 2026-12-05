// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1486DuplicatedStringLiteralAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the nameof exemption of <see cref="Sst1486DuplicatedStringLiteralAnalyzer"/> (SST1486).</summary>
public class Sst1486DuplicatedStringLiteralAnalyzerCoverageTests
{
    /// <summary>Verifies a literal written as a nameof operand is not counted as a third copy.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LiteralInsideNameofIsNotCountedAsync() =>
        new Verify.Test
        {
            TestCode = """
                public class C
                {
                    public string First() => "repeated-value";

                    public string Second() => "repeated-value";

                    public string Third() => nameof("repeated-value");
                }
                """,
            CompilerDiagnostics = CompilerDiagnostics.None,
        }.RunAsync(CancellationToken.None);
}
