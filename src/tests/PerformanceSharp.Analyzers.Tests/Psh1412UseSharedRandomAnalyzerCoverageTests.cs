// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1412UseSharedRandomAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the creation shapes and framework gate in <see cref="Psh1412UseSharedRandomAnalyzer"/>.</summary>
public class Psh1412UseSharedRandomAnalyzerCoverageTests
{
    /// <summary>Verifies seeded and initializer-carrying allocations are not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SeededAndInitializedCreationsAreCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System;

                       public class C
                       {
                           public Random Seeded() => new Random(42);

                           public Random WithInitializer() => new Random() { };

                           public Random TargetTypedWithInitializer()
                           {
                               Random random = new() { };
                               return random;
                           }
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a framework without <c>Random.Shared</c> is not told to use it.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FrameworkWithoutSharedPropertyIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net462,
            TestCode = """
                       using System;

                       public class C
                       {
                           public Random Create() => new Random();
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a same-named user type is not mistaken for the framework <c>Random</c>.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserRandomTypeIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class Random
            {
            }

            public class C
            {
                public Random Create() => new Random();
            }
            """);
}
