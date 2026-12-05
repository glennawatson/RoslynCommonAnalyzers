// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1125MultipleEnumerationAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the branch logic and member kinds <see cref="Psh1125MultipleEnumerationAnalyzer"/> handles.</summary>
public class Psh1125MultipleEnumerationAnalyzerCoverageTests
{
    /// <summary>Verifies two walks on alternative branches of every branching construct are not a re-enumeration.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task WalksOnAlternativeBranchesAreCleanAsync() => RunAsync(
            """
            using System;
            using System.Collections.Generic;
            using System.Linq;

            public class C
            {
                public int Ternary(IEnumerable<int> items, bool flag) => flag ? items.Count() : items.Sum();

                public int IfElse(IEnumerable<int> items, bool flag)
                {
                    if (flag)
                    {
                        return items.Count();
                    }
                    else
                    {
                        return items.Sum();
                    }
                }

                public int ElseIf(IEnumerable<int> items, bool first, bool second)
                {
                    if (first)
                    {
                        return items.Count();
                    }
                    else if (second)
                    {
                        return items.Sum();
                    }

                    return 0;
                }

                public int SwitchStatement(IEnumerable<int> items, bool flag)
                {
                    switch (flag)
                    {
                        case true:
                            return items.Count();
                        default:
                            return items.Sum();
                    }
                }
            }
            """);

    /// <summary>Verifies two walks on alternative arms of a switch expression or a try and catch are not a re-enumeration.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task WalksOnSwitchExpressionAndCatchArmsAreCleanAsync() => RunAsync(
            """
            using System;
            using System.Collections.Generic;
            using System.Linq;

            public class C
            {
                public int SwitchExpression(IEnumerable<int> items, bool flag) =>
                    flag switch
                    {
                        true => items.Count(),
                        _ => items.Sum(),
                    };

                public int TryCatch(IEnumerable<int> items)
                {
                    try
                    {
                        return items.Count();
                    }
                    catch (Exception)
                    {
                        return items.Sum();
                    }
                }
            }
            """);

    /// <summary>Verifies two walks that can both run are reported, including near misses of the branch checks.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task WalksThatCanBothRunAreReportedAsync() => RunAsync(
            """
            using System;
            using System.Collections.Generic;
            using System.Linq;

            public class C
            {
                public int SameBlock(IEnumerable<int> items)
                {
                    var first = items.Count();
                    return first + {|PSH1125:items|}.Sum();
                }

                public int IfWithoutElse(IEnumerable<int> items)
                {
                    if (items.Any())
                    {
                        return {|PSH1125:items|}.Count();
                    }

                    return 0;
                }

                public int TryFinally(IEnumerable<int> items)
                {
                    try
                    {
                        return items.Count();
                    }
                    finally
                    {
                        _ = {|PSH1125:items|}.Sum();
                    }
                }

                public int SwitchGoverningExpression(IEnumerable<int> items)
                {
                    switch (items.Count())
                    {
                        case 1:
                            return {|PSH1125:items|}.Sum();
                        default:
                            return 0;
                    }
                }

                public int SwitchExpressionGoverningValue(IEnumerable<int> items) =>
                    items.Count() switch
                    {
                        0 => {|PSH1125:items|}.Sum(),
                        _ => 0,
                    };
            }
            """);

    /// <summary>Verifies every kind of member that can carry a body is analyzed for its lazy sequences.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EveryMemberKindIsAnalyzedAsync() => RunAsync(
            """
            using System.Collections.Generic;
            using System.Linq;

            public abstract class C
            {
                private static IEnumerable<int> Make() => new[] { 1 };

                protected C(IEnumerable<int> items)
                {
                    var first = items.Count();
                    first += {|PSH1125:items|}.Sum();
                }

                public static C operator +(C left, IEnumerable<int> items)
                {
                    var first = items.Count();
                    first += {|PSH1125:items|}.Sum();
                    return left;
                }

                public static explicit operator int(C value)
                {
                    IEnumerable<int> source = Make();
                    return source.Count() + {|PSH1125:source|}.Sum();
                }

                public int Property
                {
                    get
                    {
                        IEnumerable<int> source = Make();
                        return source.Count() + {|PSH1125:source|}.Sum();
                    }
                }

                public int ExpressionProperty => Make().Count();

                public int this[int index]
                {
                    get
                    {
                        IEnumerable<int> source = Make();
                        return source.Count() + {|PSH1125:source|}.Sum();
                    }
                }

                public int Local(IEnumerable<int> items)
                {
                    return Inner(items);

                    static int Inner(IEnumerable<int> inner) => inner.Count() + {|PSH1125:inner|}.Sum();
                }

                public abstract int NoBody(IEnumerable<int> items);
            }
            """);

    /// <summary>Runs the analyzer against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
