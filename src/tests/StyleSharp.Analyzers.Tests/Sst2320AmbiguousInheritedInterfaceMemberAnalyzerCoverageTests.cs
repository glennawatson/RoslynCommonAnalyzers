// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

using VerifyAmbiguous = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2320AmbiguousInheritedInterfaceMemberAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2320 event signatures and ineligible members.</summary>
public class Sst2320AmbiguousInheritedInterfaceMemberAnalyzerCoverageTests
{
    /// <summary>Checks the same event inherited from two interfaces is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DuplicateInheritedEventIsReportedAsync() =>
        RunAsync("""
            using System;

            public interface IFirst
            {
                event EventHandler Changed;
            }

            public interface ISecond
            {
                event EventHandler Changed;
            }

            public interface IThird
            {
                event EventHandler Changed;
            }

            public interface {|SST2320:ICombined|} : IFirst, ISecond, IThird
            {
            }
            """);

    /// <summary>Checks nested types inherited with the same name are not treated as ambiguous members.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DuplicateNestedTypesAreCleanAsync() =>
        RunAsync("""
            public interface IFirst
            {
                public class Marker
                {
                }
            }

            public interface ISecond
            {
                public class Marker
                {
                }
            }

            public interface ICombined : IFirst, ISecond
            {
            }
            """);

    /// <summary>Runs the verifier against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyAmbiguous.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, };

        await test.RunAsync(CancellationToken.None);
    }
}
