// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1206StringConcatenationInLoopAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the target kinds and loop boundaries in <see cref="Psh1206StringConcatenationInLoopAnalyzer"/>.</summary>
public class Psh1206StringConcatenationInLoopAnalyzerCoverageTests
{
    /// <summary>Verifies fields, parameters, properties and member accesses accumulated in a loop are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonLocalTargetsAreReportedAsync() =>
        VerifyAsync(
            """
            public class C
            {
                private string _field = string.Empty;

                public string Property { get; set; } = string.Empty;

                public void Field(int count)
                {
                    for (var i = 0; i < count; i++)
                    {
                        _field {|PSH1206:+=|} "x";
                    }
                }

                public void Parameter(string text, int count)
                {
                    while (count-- > 0)
                    {
                        text {|PSH1206:+=|} "x";
                    }
                }

                public void Prop(int count)
                {
                    do
                    {
                        Property {|PSH1206:+=|} "x";
                    }
                    while (count-- > 0);
                }

                public void Member(int count)
                {
                    foreach (var item in new int[count])
                    {
                        this._field {|PSH1206:=|} this._field + "x" + item;
                    }
                }
            }
            """);

    /// <summary>Verifies targets and boundaries the rule does not track are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UntrackedTargetsAndBoundariesAreCleanAsync() =>
        VerifyAsync(
            """
            using System;

            public class C
            {
                public void Element(string[] items, int count)
                {
                    for (var i = 0; i < count; i++)
                    {
                        items[0] += "x";
                    }
                }

                public void DeclaredInside(int count)
                {
                    for (var i = 0; i < count; i++)
                    {
                        var text = string.Empty;
                        text += "x";
                    }
                }

                public void NotSelfConcatenation(string text, int count)
                {
                    for (var i = 0; i < count; i++)
                    {
                        text = "x" + text;
                        text = "y";
                        text = text;
                    }
                }

                public void OutsideLoop(string text)
                {
                    text += "x";
                }

                public Action Lambda(string text, int count)
                {
                    for (var i = 0; i < count; i++)
                    {
                        return () => text += "x";
                    }

                    return null;
                }

                public void NotAString(int total, int count)
                {
                    for (var i = 0; i < count; i++)
                    {
                        total += 1;
                    }
                }
            }
            """);

    /// <summary>Runs an analyzer verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
