// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeGuidSecret = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1004GuidAsSecretAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the argument target resolution of <see cref="Ses1004GuidAsSecretAnalyzer"/>.</summary>
public class Ses1004GuidAsSecretAnalyzerCoverageTests
{
    /// <summary>Verifies a GUID passed to a call that does not bind is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GuidPassedToUnresolvedCallIsSilentAsync() =>
        VerifyAsync(
            """
            using System;

            public class C
            {
                public void M()
                {
                    {|CS0103:Unknown|}(Guid.NewGuid());
                }
            }
            """);

    /// <summary>Verifies a GUID passed through a params array to a secret-named parameter is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GuidPassedToSecretNamedParamsParameterIsReportedAsync() =>
        VerifyAsync(
            """
            using System;

            public class C
            {
                public void M() => Use({|SES1004:Guid.NewGuid()|});

                private static void Use(params Guid[] secret)
                {
                }
            }
            """);

    /// <summary>Verifies a GUID reaching a secret-named parameter by name or through an indexer is reported, and a tuple element is not.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NamedIndexerAndTupleArgumentsAreMappedAsync() =>
        VerifyAsync(
            """
            using System;

            public class Store
            {
                public string this[Guid secret] => string.Empty;
            }

            public class C
            {
                public void M(Store store)
                {
                    var pair = (Guid.NewGuid(), 1);
                    _ = store[{|SES1004:Guid.NewGuid()|}];
                    Use(1, secret: {|SES1004:Guid.NewGuid()|});
                    _ = pair;
                }

                private static void Use(int count, Guid secret)
                {
                }
            }
            """);

    /// <summary>Runs an analyzer-only verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeGuidSecret.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
