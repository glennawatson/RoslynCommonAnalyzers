// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

using VerifyObsolete = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2314ObsoleteWithoutDiagnosticIdAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2314 framework probe.</summary>
public class Sst2314ObsoleteWithoutDiagnosticIdAnalyzerCoverageTests
{
    /// <summary>Checks a framework whose obsolete attribute has no diagnostic id leaves the rule silent.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FrameworkWithoutDiagnosticIdIsCleanAsync() =>
        new VerifyObsolete.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net462,
            TestCode = """
                using System;

                public class C
                {
                    [Obsolete("Use something else.")]
                    public void Old()
                    {
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
