// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

using VerifyDispose = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2316DisposeWithoutInterfaceAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2316 disposal method shape filtering.</summary>
public class Sst2316DisposeWithoutInterfaceAnalyzerCoverageTests
{
    /// <summary>Checks disposal-named members that are not the public parameterless instance methods are ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonMatchingDisposalMembersAreCleanAsync() =>
        RunAsync("""
            using System.Threading.Tasks;

            public class Overloads
            {
                public void Dispose(bool disposing)
                {
                }

                public static void Dispose()
                {
                }
            }

            public class Hidden
            {
                private void Dispose()
                {
                }

                public ValueTask DisposeAsync(int count) => default;

                public static ValueTask DisposeAsync() => default;
            }

            public class WrongReturn
            {
                public void DisposeAsync()
                {
                }
            }
            """);

    /// <summary>Checks a by-reference struct that disposes by pattern is ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RefStructDisposeIsCleanAsync() =>
        RunAsync("""
            public ref struct Scope
            {
                public void Dispose()
                {
                }
            }
            """);

    /// <summary>Checks a type is reported unless it has both a public <c>bool MoveNext()</c> and a public <c>Current</c>.</summary>
    /// <param name="members">The enumerator-like members beside <c>Dispose</c>.</param>
    /// <param name="reported">Whether the type falls short of the enumerator shape and is reported.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("public bool MoveNext() => false; public int Current => 0;", false)]
    [Arguments("public bool MoveNext(int step) => false; public int Current => 0;", true)]
    [Arguments("private bool MoveNext() => false; public int Current => 0;", true)]
    [Arguments("public void MoveNext() { } public int Current => 0;", true)]
    [Arguments("public bool MoveNext() => false; private int Current => 0;", true)]
    [Arguments("public bool MoveNext() => false; public int Current() => 0;", true)]
    [Arguments("public bool MoveNext() => false;", true)]
    public Task EnumeratorShapeDecidesTheReportAsync(string members, bool reported) =>
        RunAsync($$"""
            public sealed class Cursor
            {
                {{members}}

                public void {{(reported ? "{|SST2316:Dispose|}" : "Dispose")}}()
                {
                }
            }
            """);

    /// <summary>Runs the verifier against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyDispose.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, };

        await test.RunAsync(CancellationToken.None);
    }
}
