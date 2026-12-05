// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the same analyzers as <see cref="MaintainabilityRulesSst1400ToSst1499FuzzTests"/> with a further set of generated snippets.</summary>
public class MaintainabilityRulesSst1400ToSst1499Statements1FuzzTests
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
        try
        {
            a = int.Parse(s);
        }
        catch (Exception)
        {
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch
        {
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (System.Exception)
        {
            // ignored
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (Exception) when (a > 0)
        {
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (FormatException)
        {
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (FormatException ex)
        {
            a = 0;
            throw ex;
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (Exception ex) when (ex is FormatException)
        {
            throw ex;
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (Exception ex)
        {
            var inner# = ex;
            throw inner#;
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("wrapped", ex);
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (Exception ex)
        {
            Action rethrow# = () => throw ex;
        }
        """,
        """
        try
        {
            try
            {
                a = int.Parse(s);
            }
            catch (Exception inner)
            {
                throw inner;
            }
        }
        catch (Exception)
        {
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (FormatException)
        {
            throw;
        }
        catch (Exception)
        {
            a = 0;
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (Exception)
        {
            throw;
        }
        finally
        {
            a++;
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch
        {
            throw;
        }
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (Exception ex) when (ex.Message.Length > 0)
        {
            throw;
        }
        """,
        "a = a + a * 2;",
        "a = a - a / 2;",
        "a = a << 1 + a;",
        "a = a & 1 + 2;",
        "a = a | a & 3;",
        "a = a ^ a & 3;",
        "a = a + a >> 2;",
        "a = a * 2 + a * 3 - a / 4;",
        "a += a * 2 + 1;",
        "var logic# = a > 1 || a < 0 && a != 3;",
        "var logic2# = a > 1 && a < 0 || a == 3;",
        "var logic3# = s == null || s.Length > 1 && a > 0;",
        "var ternary# = a > 1 ? a : a < 0 ? 1 : 2;",
        """var coalesce# = s ?? "x" + "y";""",
        "var mixed# = (a > 1 ? 1 : 2) + a * 2;",
        """
        if (a > 1 || a < 0 && s != null)
        {
            a++;
        }
        """,
        "var negated# = !(a > 1 || a < 0 && s == null);",
        "a = a %% 3 + a * 2;",
        """
        for (var i# = 0; i# < xs.Length; i#++)
        {
            if (xs[i#] > 0 && xs[i#] < 10)
            {
                foreach (var j# in xs)
                {
                    if (j# > i# || j# == a)
                    {
                        while (a > 100)
                        {
                            a -= j#;
                        }
                    }
                }
            }
        }
        """,
        """
        for (var i# = 0; i# < xs.Length; i#++)
        {
            a += i#;
            break;
        }
        """,
        """
        foreach (var x# in xs)
        {
            a += x#;
            break;
        }
        """,
        """
        while (a > 0)
        {
            a--;
            break;
        }
        """,
        """
        do
        {
            a++;
            break;
        }
        while (a < 3);
        """,
        """
        foreach (var x# in xs)
        {
            a += x#;
            throw new InvalidOperationException();
        }
        """,
        """
        foreach (var x# in xs)
        {
            if (x# > 1)
            {
                break;
            }

            a++;
        }
        """,
        """
        foreach (var x# in xs)
        {
            a++;
            continue;
        }
        """,
        """
        foreach (var x# in xs)
        {
            foreach (var y# in xs)
            {
                a += y#;
            }

            break;
        }
        """,
        """
        foreach (var x# in xs)
        {
            switch (x#)
            {
                case 1:
                    break;
                default:
                    a++;
                    break;
            }
        }
        """,
        """
        foreach (var x# in xs)
        {
            void Local#() { return; }
            Local#();
            a++;
        }
        """,
        "a = a * 37 + 11;",
        """
        if (a > 1000)
        {
            a = 0;
        }
        """,
        "var scale# = 3.14159;",
        "const int Limit# = 99;",
        "var buffer# = new int[100];",
        "a += xs.Length * 60 * 60 * 24;",
        "s = s.PadLeft(42);",
        "a = Math.Max(a, -7);",
        "var timeout# = TimeSpan.FromSeconds(30);",
        "a = 0x7F & a;",
        "double ratio# = a * 0.75;",
        "var table# = new[] { 5, 6, 7 };",
        "a = a switch { 12 => 1, 13 => 2, _ => 3 };",
        "a = 0 + 1 + 2;",
        """
        int Opt#(int x, int y = 5) => x + y;
        a = Opt#(1, 5);
        """,
        "s = string.Join(\",\", s.Split(',', StringSplitOptions.None));",
        "a += s.IndexOf('x', 0);",
        "a += string.Compare(s, \"x\", StringComparison.Ordinal);",
        """
        int Inner#(int used, int unused) => used;
        a = Inner#(a, 1);
        """,
        "Func<int, int, int> first# = (l, r) => l; a = first#(a, 1);",
        """
        string Who#([System.Runtime.CompilerServices.CallerMemberName] string? m = null) => m ?? "";
        s = Who#("manual");
        s = Who#();
        """,
        """
        if (s == null)
        {
            throw new ArgumentNullException("s");
        }
        """,
        """
        if (a < 0)
        {
            throw new ArgumentOutOfRangeException("a");
        }
        """,
        """
        if (xs is null)
        {
            throw new ArgumentNullException("xs", "message");
        }
        """,
        """
        if (a == null)
        {
            a = 1;
        }
        """,
        """
        if (a != null)
        {
            a++;
        }
        """,
        """
        if (null == a)
        {
            a = 2;
        }
        """,
        """
        if (DateTime.Now == null)
        {
            a = 3;
        }
        """,
        """
        if (DayOfWeek.Monday == null)
        {
            a = 4;
        }
        """,
        """
        if (TimeSpan.Zero != null)
        {
            a = 5;
        }
        """,
        """
        int? maybe# = a;
        if (maybe# == null)
        {
            a = 6;
        }
        """,
        """
        switch (a)
        {
            case 1:
                a = 2;
                break;
            case 2:
            default:
                a = 3;
                break;
        }
        """,
        """
        switch (a)
        {
            default:
            case 3:
                a = 3;
                break;
        }
        """,
        """
        switch (a)
        {
            case 1:
            case 2:
            default:
                a = 4;
                break;
        }
        """,
        """
        switch (s)
        {
            case "a":
            default:
                a++;
                break;
        }
        """,
        """
        switch (a)
        {
            case int n when n > 1:
            default:
                a = 5;
                break;
        }
        """,
        """
        foreach (var item# in xs)
        {
            if (item# > a)
            {
                continue;
            }
            else
            {
                a += item#;
            }
        }
        """,
        """
        foreach (var item# in xs)
        {
            if (item# == 0)
            {
                break;
            }
            else
            {
                a += item#;
            }
        }
        """,
        """
        if (a > 100)
        {
            throw new InvalidOperationException();
        }
        else
        {
            a++;
        }
        """,
        """
        foreach (var item# in xs)
        {
            if (item# > 1)
            {
                continue;
            }
            else
            {
                var tmp# = item#;
                a += tmp#;
            }

            if (item# > 2)
            {
                continue;
            }
            else
            {
                var tmp# = item#;
                a += tmp#;
            }
        }
        """,
        """
        if (a > 1)
        {
            a = 1;
        }
        else if (a > 1)
        {
            a = 2;
        }
        """,
        """
        if (s == "x")
        {
            a++;
        }
        else if (s == "x")
        {
            a--;
        }
        else
        {
            a = 0;
        }
        """,
        """
        if (a > 0)
        {
            a++;
        }

        if (a > 0)
        {
            a--;
        }
        """,
        """
        if (a > 1 && s != null)
        {
            a = 1;
        }
        else if (s != null && a > 1)
        {
            a = 2;
        }
        """,
        """
        switch (s)
        {
            case "a" when a > 1:
                a++;
                break;
            case "a" when a > 1:
                a--;
                break;
        }
        """,
        """
        object boxed# = a;
        var kind# = boxed# switch
        {
            int n when n > 5 => "a",
            int n when n > 5 => "b",
            _ => "c",
        };
        s += kind#;
        """,
        """
        if (a > 1)
        {
            a++;
        }
        else
        {
            a++;
        }
        """,
        "a = a > 1 ? 1 : 1;",
        """
        if (a == 1)
        {
            s = "x";
        }
        else if (a == 2)
        {
            s = "x";
        }
        else
        {
            s = "y";
        }
        """,
        """
        switch (a)
        {
            case 1:
                s = "x";
                break;
            case 2:
                s = "x";
                break;
            default:
                s = "y";
                break;
        }
        """,
        """
        var same# = a switch { 1 => "x", 2 => "x", _ => "y" };
        var all# = a switch { 1 => "x", _ => "x" };
        s += same# + all#;
        """,
        """
        if (a > 1)
        {
            s = "x";
        }

        if (a < 0)
        {
            s = "x";
        }
        """,
        "double d# = a / 2;",
        "float f# = a / 3;",
        "decimal m# = a / 4;",
        "var cast# = (double)(a / 2);",
        "double fine# = a / 2.0;",
        "double fine2# = (double)a / 2;",
        "double root# = Math.Sqrt(a / 2);",
        "double len# = xs.Length / 2;",
        "double ratio# = a / xs.Length;",
        """
        double sum# = 0;
        sum# += a / 2;
        """,
        "double wrapped# = (a + 1) / 2;",
        "double literal# = 1 / 3;",
        "double modulo# = a %% 2 / 2;",
        """
        if (xs.Length < 0)
        {
            a = 0;
        }
        """,
        "var nonNegative# = xs.Length >= 0;",
        "var linq# = xs.Count() >= 0;",
        "var negative# = xs.Length > -1;",
        "var swapped# = 0 > xs.Length;",
        "var wrapped# = (xs.Length) < 0;",
        "var text# = s.Length >= 0;",
        "var longs# = xs.LongLength >= 0;",
        "var enumerable# = Enumerable.Count(xs) >= 0;",
        "var equals# = xs.Count() == -1;",
        "var fine# = xs.Length <= 0;",
        """
        a = a | 0;
        a = a & 0;
        a = a ^ 0;
        a = a & -1;
        a = a | -1;
        a = a << 0;
        a = a >> 0;
        a = 0 | a;
        """,
        """
        a |= 0;
        a &= -1;
        a ^= 0;
        a <<= 0;
        """,
        """
        DayOfWeek day# = DayOfWeek.Monday;
        day# |= 0;
        day# = day# & (DayOfWeek)0;
        a += (int)day#;
        """,
        """
        byte b# = 1;
        b# = (byte)(b# & 0xFF);
        uint u# = 3;
        u# = u# & uint.MaxValue;
        long l# = a;
        l# = l# | 0L;
        a += b# + (int)u# + (int)l#;
        """,
        """
        var flag# = true;
        flag# = flag# & true;
        flag# |= false;
        a += flag# ? 1 : 0;
        """,
        """
        xs[0] = 1;
        xs[0] = 2;
        """,
        """
        var map# = new Dictionary<string, int>();
        map#["k"] = 1;
        map#["k"] = 2;
        a += map#.Count;
        """,
        """
        var list# = new List<int> { 1 };
        list#[0] = a;
        list#[0] = a + 1;
        """,
        """
        xs[a] = 1;
        xs[a] = 2;
        """,
        """
        xs[0] = 1;
        xs[1] = 2;
        xs[0] = 3;
        """,
        """
        xs[0] = xs[0] + 1;
        xs[0] = 2;
        """,
        """
        var grid# = new int[2, 2];
        grid#[0, 0] = 1;
        grid#[0, 0] = 2;
        a += grid#.Length;
        """,
        """
        if (a != xs.Length)
        {
            a = xs.Length;
        }
        """,
        """
        if (s != "x")
        {
            s = "x";
        }
        """,
        """
        if (a != 0) a = 0;
        """,
        """
        if (xs.Length != a)
        {
            a = xs.Length;
        }
        """,
        """
        if (!(a == xs.Length))
        {
            a = xs.Length;
        }
        """,
        """
        if (a != xs.Length)
        {
            a = xs.Length;
        }
        else
        {
            a++;
        }
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith([], Statements, []), Set, cancellationToken);
}
