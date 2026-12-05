// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the same analyzers as <see cref="MaintainabilityRulesSst1400ToSst1499FuzzTests"/> with a further set of generated snippets.</summary>
public class MaintainabilityRulesSst1400ToSst1499Statements2FuzzTests
{
    /// <summary>The maintainability analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(ExceptionConstructorAnalyzer),
            typeof(ExceptionHandlingAnalyzer),
            typeof(FileTypeNamespaceAnalyzer),
            typeof(FunctionComplexityAnalyzer),
            typeof(GlobalSuppressionTargetAnalyzer),
            typeof(IdenticalBranchesAnalyzer),
            typeof(NonShortCircuitOperatorAnalyzer),
            typeof(PrecedenceAnalyzer),
            typeof(RedundantModifierAnalyzer),
            typeof(SingleIterationLoopAnalyzer),
            typeof(Sst1400AccessModifierAnalyzer),
            typeof(Sst1401FieldVisibilityAnalyzer),
            typeof(Sst1404SuppressionJustificationAnalyzer),
            typeof(Sst1413TrailingCommaAnalyzer),
            typeof(Sst1416NoPublicOnInternalTypeAnalyzer),
            typeof(Sst1420TrivialAutoPropertyAnalyzer),
            typeof(Sst1421WriteOnlyPropertyAnalyzer),
            typeof(Sst1423TooManySwitchLabelsAnalyzer),
            typeof(Sst1425PrimaryConstructorParameterMutationAnalyzer),
            typeof(Sst1440PrivateMemberUsageAnalyzer),
            typeof(Sst1445UnnecessaryUsingDirectiveAnalyzer),
            typeof(Sst1446InheritanceDepthAnalyzer),
            typeof(Sst1448CallerInfoArgumentAnalyzer),
            typeof(Sst1449NoConsoleOutputAnalyzer),
            typeof(Sst1451DateTimeKindAnalyzer),
            typeof(Sst1452UnusedTypeParameterAnalyzer),
            typeof(Sst1454CompositeFormatStringAnalyzer),
            typeof(Sst1459UnnecessaryParenthesesAnalyzer),
            typeof(Sst1460ReadonlyStructMemberAnalyzer),
            typeof(Sst1461UnusedParameterAnalyzer),
            typeof(Sst1462DisabledDiagnosticSuppressionAnalyzer),
            typeof(Sst1463NameofLiteralAnalyzer),
            typeof(Sst1464UnwrapElseAfterJumpAnalyzer),
            typeof(Sst1466RemoveCaseBesideDefaultAnalyzer),
            typeof(Sst1469ValueTypeNullComparisonAnalyzer),
            typeof(Sst1470RemoveRethrowOnlyCatchAnalyzer),
            typeof(Sst1471MagicNumberAnalyzer),
            typeof(Sst1472TooManyParametersAnalyzer),
            typeof(Sst1475DuplicateConditionAnalyzer),
            typeof(Sst1477IntegerDivisionAsFloatingPointAnalyzer),
            typeof(Sst1479MeaninglessCountComparisonAnalyzer),
            typeof(Sst1481RedundantBitwiseOperationAnalyzer),
            typeof(Sst1483VirtualCallInConstructorAnalyzer),
            typeof(Sst1484ShadowedDeclarationAnalyzer),
            typeof(Sst1485UnexpectedThrowAnalyzer),
            typeof(Sst1486DuplicatedStringLiteralAnalyzer),
            typeof(Sst1487OverwrittenCollectionElementAnalyzer),
            typeof(Sst1490RedundantBaseListEntryAnalyzer),
            typeof(Sst1492SelfAssignmentGuardAnalyzer),
            typeof(Sst1493MethodReturnsConstantAnalyzer),
            typeof(Sst1494RedundantDefaultArgumentAnalyzer),
            typeof(Sst1495ReferenceEqualityOnValueEqualTypeAnalyzer),
            typeof(Sst1496AbstractTypeWithoutAbstractMembersAnalyzer),
            typeof(Sst1497UnusedLocalAnalyzer),
            typeof(Sst1499MutableStaticFieldAnalyzer),
            typeof(TypeDesignAnalyzer),
        ],
        [
            typeof(AbstractTypePublicConstructorCodeFixProvider),
            typeof(MakeClassStaticCodeFixProvider),
            typeof(PrecedenceCodeFixProvider),
            typeof(PreserveStackTraceCodeFixProvider),
            typeof(RemoveModifierCodeFixProvider),
            typeof(Sst1400AccessModifierCodeFixProvider),
            typeof(Sst1402MoveTypeToFileCodeFixProvider),
            typeof(Sst1413TrailingCommaCodeFixProvider),
            typeof(Sst1416NoPublicOnInternalTypeCodeFixProvider),
            typeof(Sst1420TrivialAutoPropertyCodeFixProvider),
            typeof(Sst1440PrivateMemberUsageCodeFixProvider),
            typeof(Sst1445UnnecessaryUsingDirectiveCodeFixProvider),
            typeof(Sst1448CallerInfoArgumentCodeFixProvider),
            typeof(Sst1463NameofLiteralCodeFixProvider),
            typeof(Sst1464UnwrapElseAfterJumpCodeFixProvider),
            typeof(Sst1466RemoveCaseBesideDefaultCodeFixProvider),
            typeof(Sst1468UseShortCircuitOperatorCodeFixProvider),
            typeof(Sst1470RemoveRethrowOnlyCatchCodeFixProvider),
            typeof(Sst1477IntegerDivisionAsFloatingPointCodeFixProvider),
            typeof(Sst1479MeaninglessCountComparisonCodeFixProvider),
            typeof(Sst1481RedundantBitwiseOperationCodeFixProvider),
            typeof(Sst1488ExceptionStandardConstructorsCodeFixProvider),
            typeof(Sst1489ObsoleteSerializationMemberCodeFixProvider),
            typeof(Sst1490RedundantBaseListEntryCodeFixProvider),
            typeof(Sst1492SelfAssignmentGuardCodeFixProvider),
            typeof(Sst1493MethodReturnsConstantCodeFixProvider),
            typeof(Sst1494RedundantDefaultArgumentCodeFixProvider),
            typeof(Sst1495ReferenceEqualityOnValueEqualTypeCodeFixProvider),
            typeof(Sst1496AbstractTypeWithoutAbstractMembersCodeFixProvider),
            typeof(Sst1497UnusedLocalCodeFixProvider),
            typeof(Sst1499MutableStaticFieldCodeFixProvider),
        ]);

    /// <summary>Statements aimed at SST1400 to SST1499.</summary>
    private static readonly string[] Statements =
    [
        """
        var unused# = a + 1;
        """,
        """
        int assigned# = 0;
        assigned# = 1;
        """,
        """
        int writes#;
        writes# = 2;
        """,
        """
        if (int.TryParse(s, out var parsed#))
        {
            a++;
        }
        """,
        "_ = int.TryParse(s, out var also#);",
        """
        var (x#, y#) = (1, 2);
        a += x#;
        """,
        """
        foreach (var item# in xs)
        {
            a++;
        }
        """,
        """
        using var res# = new MemoryStream();
        """,
        """
        var sideEffect# = a++;
        var call# = Math.Abs(a);
        var ternary# = a > 1 ? 1 : 2;
        """,
        """
        string? text# = null;
        text# = s;
        """,
        """
        int inc# = 0;
        inc#++;
        int compound# = 0;
        compound# += 2;
        """,
        "var lambda# = (Func<int>)(() => 1);",
        """
        int scoped#;
        if (int.TryParse(s, out scoped#))
        {
            a = 1;
        }

        a += scoped#;
        """,
    ];

    /// <summary>Whole top-level declarations aimed at SST1400 to SST1499.</summary>
    private static readonly string[] Types =
    [
        """
        namespace Extra#
        {
            using System.Collections.Concurrent;
            using System.Diagnostics;
            using System.Globalization;

            public class UsesOne#
            {
                public ConcurrentDictionary<int, int> Map { get; } = new();
            }
        }
        """,
        """
        namespace Aliased#
        {
            using Builder = System.Text.StringBuilder;
            using static System.Math;
            using System.Net;

            public class UsesAlias#
            {
                public Builder Make() => new Builder();

                public int Absolute(int v) => Abs(v);
            }
        }
        """,
        """
        public sealed record Extra#(int Id);
        """,
        """
        public static class Helpers#
        {
            public static int Twice(int v) => v * 2;
        }
        """,
        """
        public struct Counter#
        {
            public int Value;
        }
        """,
        """
        public class FirstInFile# { }

        public class SecondInFile# { }
        """,
        """
        ##nullable disable
        public class Oblivious# { public string Name { get; set; } }
        ##nullable restore
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith([], Statements, Types), Set, cancellationToken);
}
