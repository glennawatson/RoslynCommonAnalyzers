// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests for the escapes and top-level types of <see cref="CSharpProgramGen"/>.</summary>
public class CSharpProgramGenTests
{
    /// <summary>The programs sampled per test.</summary>
    private const long Samples = 20;

    /// <summary>The programs sampled when looking for every snippet at least once.</summary>
    private const int CoverageSamples = 100;

    /// <summary>A class member using a directive and the remainder operator.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        ##if DEBUG
        private int Rest#(int value) => value %% 7;
        ##endif
        """,
    ];

    /// <summary>A statement using the remainder operator.</summary>
    private static readonly string[] Statements = ["var rest# = a %% 3;"];

    /// <summary>A top-level static class of extension methods.</summary>
    private static readonly string[] Types =
    [
        """
        public static class Extensions#
        {
            public static int Twice(this int value) => value * 2;
        }
        """,
    ];

    /// <summary>Verifies the escapes render as one literal character and every program parses without errors.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task EscapesRenderLiterallyAsync()
    {
        foreach (var program in CSharpProgramGen.ProgramWith(ClassMembers, Statements, Types).Array[(int)Samples].Single())
        {
            await Assert.That(program).DoesNotContain("##").And.DoesNotContain("%%");
            await Assert.That(CSharpSyntaxTree.ParseText(program).GetDiagnostics().GetEnumerator().MoveNext()).IsFalse();
        }
    }

    /// <summary>Verifies a sampled program carries the directive, the remainder and the top-level type.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SnippetsReachTheProgramAsync()
    {
        var sawDirective = false;
        var sawRemainder = false;
        var sawTopLevel = false;
        foreach (var program in CSharpProgramGen.ProgramWith(ClassMembers, Statements, Types).Array[CoverageSamples].Single())
        {
            sawDirective |= program.Contains("#if DEBUG", StringComparison.Ordinal);
            sawRemainder |= program.Contains(" % ", StringComparison.Ordinal);
            sawTopLevel |= program.Contains("public static class Extensions", StringComparison.Ordinal);
        }

        await Assert.That(sawDirective).IsTrue();
        await Assert.That(sawRemainder).IsTrue();
        await Assert.That(sawTopLevel).IsTrue();
    }
}
