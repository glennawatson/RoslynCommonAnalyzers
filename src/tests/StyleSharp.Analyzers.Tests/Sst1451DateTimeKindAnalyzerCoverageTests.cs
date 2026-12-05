// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1451DateTimeKindAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the binding checks of <see cref="Sst1451DateTimeKindAnalyzer"/> (SST1451).</summary>
public class Sst1451DateTimeKindAnalyzerCoverageTests
{
    /// <summary>Verifies a construction that does not bind to any constructor is ignored.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnboundDateTimeConstructionIsCleanAsync() =>
        new Verify.Test
        {
            TestCode = """
                using System;

                public class C
                {
                    public DateTime M() => new DateTime("text");
                }
                """,
            CompilerDiagnostics = CompilerDiagnostics.None,
        }.RunAsync(CancellationToken.None);

    /// <summary>Verifies a user type that happens to be called DateTime is not the framework type.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserDefinedDateTimeIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            namespace Other
            {
                public class DateTime
                {
                    public DateTime(int value)
                    {
                    }
                }

                public class C
                {
                    public DateTime M() => new DateTime(1);

                    public DateTime N() => new(2);
                }
            }
            """);

    /// <summary>Verifies the implicit and explicit forms are reported when no kind is passed.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ImplicitAndExplicitConstructionsAreReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public DateTime M() => {|SST1451:new DateTime(2000, 1, 1)|};

                public DateTime N() => {|SST1451:new(2000, 1, 1)|};

                public DateTime P() => new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

                public DateTime Q() => new();
            }
            """);
}
