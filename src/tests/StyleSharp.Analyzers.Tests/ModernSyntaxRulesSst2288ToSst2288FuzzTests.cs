// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST2288 logical operator analyzer and code fix with generated programs.</summary>
public class ModernSyntaxRulesSst2288ToSst2288FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [typeof(Sst2288UseLogicalOperatorAnalyzer)],
        [typeof(Sst2288UseLogicalOperatorCodeFixProvider)]);

    /// <summary>Class members aimed at SST2288.</summary>
    private static readonly string[] ClassMembers =
    [
        "public bool AndLiteral#(bool ready, bool hasItems) => ready ? hasItems : false;",
        "public bool OrLiteral#(bool ready, bool hasItems) => ready ? true : hasItems;",
        "public bool NegatedAnd#(bool ready, bool hasItems) => ready ? false : hasItems;",
        "public bool NegatedOr#(bool ready, bool hasItems) => ready ? hasItems : true;",
        "public bool BothLiterals#(bool ready) => ready ? true : false;",
        "public bool Parenthesized#(bool ready, bool other) => (ready ? other : false);",
        "public bool LowPrecedenceCondition#(bool ready, bool other, bool third) => ready || other ? third : false;",
        "public bool LowPrecedenceBranch#(bool ready, bool other, bool third) => ready ? other || third : false;",
        "public bool AssignmentBranch#(bool ready, bool other) => ready ? other = true : false;",
        "public bool NullableBranch#(bool ready, bool? other) => ready ? other == true : false;",
        """
        public bool Commented#(bool ready, bool other) =>
            ready // check
                ? other // value
                : false; // fallback
        """,
        """
        public bool Nested#(bool ready, bool other, bool third) =>
            ready ? (other ? third : false) : false;
        """,
        """
        public bool InStatement#(bool ready, bool other)
        {
            var result = ready ? other : false;
            return result ? true : other;
        }
        """,
        """
        public bool InCondition#(bool ready, bool other)
        {
            if (ready ? other : false)
            {
                return true;
            }

            return false;
        }
        """,
        "public bool ConstantBranch#(bool ready) => ready ? default : false;",
        "public bool DefaultElse#(bool ready, bool other) => ready ? other : default;",
        "public bool DefaultThen#(bool ready, bool other) => ready ? default : other;",
        "public bool TrueOrDefault#(bool ready) => ready ? true : default;",
        "public bool DefaultOrTrue#(bool ready) => ready ? default : true;",
        "public bool ParenthesizedDefault#(bool ready) => ready ? (default) : false;",
        "public bool TypedDefault#(bool ready, bool other) => ready ? other : default(bool);",
        "public int NotBoolean#(bool ready) => ready ? 1 : 0;",
        "public object ObjectResult#(bool ready, object other) => ready ? other : false;",
        "public static bool Static#(bool ready, bool other) => ready ? other : false;",
        "public bool Generic#<T>(T value, bool other) where T : class => value != null ? other : false;",
    ];

    /// <summary>Statements aimed at SST2288.</summary>
    private static readonly string[] Statements =
    [
        """
        var ready# = a > 1;
        var combined# = ready# ? s != null : false;
        if (combined#)
        {
            a++;
        }
        """,
        """
        var either# = a > 1 ? true : s == null;
        if (either#)
        {
            a++;
        }
        """,
        """
        var negated# = a > 1 ? false : xs.Length > 0;
        if (negated#)
        {
            a++;
        }
        """,
        """
        var implies# = a > 1 ? xs.Length > 0 : true;
        if (implies#)
        {
            a++;
        }
        """,
        """
        var literals# = a > 1 ? true : false;
        if (literals#)
        {
            a++;
        }
        """,
        """
        var other# = a > 5 ? (a < 9 ? true : a == 2) : false;
        a += other# ? 1 : 0;
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
