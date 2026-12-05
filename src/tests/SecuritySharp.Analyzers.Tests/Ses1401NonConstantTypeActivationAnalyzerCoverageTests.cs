// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeActivation = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1401NonConstantTypeActivationAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the argument value checks of <see cref="Ses1401NonConstantTypeActivationAnalyzer"/>.</summary>
public class Ses1401NonConstantTypeActivationAnalyzerCoverageTests
{
    /// <summary>Verifies a GetType-shaped call whose result is converted before use is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConvertedGetTypeResultIsSilentAsync() =>
        VerifyAsync(
            """
            using System;
            using System.Reflection;

            public class Resolver
            {
                public TypeInfo GetType(string name) => null;
            }

            public class C
            {
                public object M(Resolver resolver, string name) => Activator.CreateInstance(resolver.GetType(name));
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeActivation.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
