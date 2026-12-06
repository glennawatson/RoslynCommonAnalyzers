// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1300PreferLockTypeAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the field-name classification in <see cref="Psh1300PreferLockTypeAnalyzer"/>.</summary>
public class Psh1300PreferLockTypeAnalyzerCoverageTests
{
    /// <summary>Verifies a same-named member of a nested type does not count against the lock field.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SameNamedMemberOfNestedTypeIsIgnoredAsync() => RunAsync(
            """
            public class Outer
            {
                private readonly object {|PSH1300:_gate|} = new();

                public void M()
                {
                    lock (_gate)
                    {
                    }
                }

                private class Inner
                {
                    private int _gate;

                    public int Value => _gate;
                }
            }
            """);

    /// <summary>Verifies a local that shadows the field name in another method does not hide a real lock-only field.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LocalShadowingTheFieldInAnotherMethodStillReportsAsync() => RunAsync(
            """
            public class C
            {
                private readonly object {|PSH1300:_gate|} = new();

                public void Locked()
                {
                    lock (_gate)
                    {
                    }
                }

                public int Shadowed()
                {
                    var _gate = 1;
                    return _gate;
                }
            }
            """);

    /// <summary>Verifies an object-typed field built from another type is not a lock candidate.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ObjectFieldBuiltFromAnotherTypeIsCleanAsync() => RunAsync(
            """
            public class Marker
            {
            }

            public class C
            {
                private readonly object _gate = new Marker();

                public void M()
                {
                    lock (_gate)
                    {
                    }
                }
            }
            """);

    /// <summary>Verifies an object created with an initializer or arguments is not a lock candidate.</summary>
    /// <param name="creation">The field's initializer.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("new object { }")]
    [Arguments("new object() { }")]
    [Arguments("new() { }")]
    [Arguments("new(1)")]
    public async Task ObjectCreatedWithInitializerOrArgumentsIsCleanAsync(string creation)
    {
        var source = $$"""
                       public class C
                       {
                           private readonly object _gate = {{creation}};

                           public void M()
                           {
                               lock (_gate)
                               {
                               }
                           }
                       }
                       """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs the analyzer against the .NET 9 reference assemblies, where <c>System.Threading.Lock</c> exists.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
