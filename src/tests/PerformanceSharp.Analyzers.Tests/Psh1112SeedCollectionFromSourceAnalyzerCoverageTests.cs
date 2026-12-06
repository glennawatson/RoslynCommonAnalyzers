// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1112SeedCollectionFromSourceAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the statement-shape and type checks in <see cref="Psh1112SeedCollectionFromSourceAnalyzer"/>.</summary>
public class Psh1112SeedCollectionFromSourceAnalyzerCoverageTests
{
    /// <summary>Verifies a bulk add that is not a plain statement directly inside a block is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BulkAddOutsideABlockStatementIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System;
            using System.Collections.Generic;

            public class C
            {
                public void Embedded(List<int> source, bool flag)
                {
                    var list = new List<int>();
                    if (flag)
                        list.AddRange(source);
                }

                public Action Lambda(List<int> source)
                {
                    var list = new List<int>();
                    return () => list.AddRange(source);
                }
            }
            """);

    /// <summary>Verifies the statement before the bulk add must be a single-variable declaration.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnsuitablePrecedingStatementIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public void First(List<int> list, List<int> source)
                {
                    list.AddRange(source);
                }

                public void NotADeclaration(List<int> list, List<int> source)
                {
                    System.Console.WriteLine();
                    list.AddRange(source);
                }

                public void TwoVariables(List<int> source)
                {
                    List<int> first = new List<int>(), second = new List<int>();
                    first.AddRange(source);
                    second.AddRange(source);
                }
            }
            """);

    /// <summary>Verifies the declaration must be an empty creation of the receiver itself.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonEmptyOrUnrelatedDeclarationsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                private static List<int> Make() => new List<int>();

                public void DifferentVariable(List<int> list, List<int> source)
                {
                    var other = new List<int>();
                    list.AddRange(source);
                    other.Clear();
                }

                public void NotACreation(List<int> source)
                {
                    var list = Make();
                    list.AddRange(source);
                }

                public void WithCapacity(List<int> source)
                {
                    var list = new List<int>(8);
                    list.AddRange(source);
                }

                public void WithInitializer(List<int> source)
                {
                    var list = new List<int> { 1 };
                    list.AddRange(source);
                }

                public void SourceMentionsTheList()
                {
                    var list = new List<int>();
                    list.AddRange(list);
                }
            }
            """);

    /// <summary>Verifies a same-named method on a user collection is not the framework bulk add.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserCollectionWithAddRangeIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class MyList<T>
            {
                public void AddRange(IEnumerable<T> items)
                {
                }
            }

            public class C
            {
                public void M(List<int> source)
                {
                    var list = new MyList<int>();
                    list.AddRange(source);
                }
            }
            """);

    /// <summary>Verifies a declaration with no initializer is not a seed shape.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DeclarationWithoutInitializerIsCleanAsync()
    {
        const string Source = """
            using System.Collections.Generic;

            public class C
            {
                public void M(List<int> source)
                {
                    List<int> list;
                    list.AddRange(source);
                }
            }
            """;
        var test = new Verify.Test { TestCode = Source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a compilation without the framework collections is not analyzed.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CompilationWithoutCollectionTypesIsCleanAsync()
    {
        const string Source = """
            class Bag { public void AddRange(Bag other) { } }
            class C { void M(Bag source) { var list = new Bag(); list.AddRange(source); } }
            """;
        var diagnostics = await ReferencelessCompilationAnalysis.GetAnalyzerDiagnosticsAsync(new Psh1112SeedCollectionFromSourceAnalyzer(), Source);
        await Assert.That(diagnostics).IsEmpty();
    }
}
