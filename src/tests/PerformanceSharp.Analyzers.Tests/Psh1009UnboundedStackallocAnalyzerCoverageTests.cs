// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;

using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1009UnboundedStackallocAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1009UnboundedStackallocAnalyzer"/> static getter length shapes.</summary>
public class Psh1009UnboundedStackallocAnalyzerCoverageTests
{
    /// <summary>Verifies which static getter bodies count as a constant bound for a stackalloc length.</summary>
    /// <param name="property">The static property that supplies the length.</param>
    /// <param name="bounded">Whether the stackalloc is treated as bounded.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("private static int Size => (Base + 2) * 4;", true)]
    [Arguments("private static int Size => -Base;", true)]
    [Arguments("private static int Size => +4;", true)]
    [Arguments("private static int Size => 8 / 2 - 1;", true)]
    [Arguments("private static int Size => 1 << 4;", true)]
    [Arguments("private static int Size => sizeof(int);", true)]
    [Arguments("private static int Size { get { return 4; } }", true)]
    [Arguments("private static int Size { get => 4; }", true)]
    [Arguments("private static int Size { get; }", false)]
    [Arguments("private static int Size { get { var x = 4; return x; } }", false)]
    [Arguments("private static int Size => Other;", false)]
    [Arguments("private static int Size => Imported;", false)]
    [Arguments("private static int Size => Base % 3;", false)]
    [Arguments("private static int Size => Other + 4;", false)]
    [Arguments("private static int Size => 4 + Other;", false)]
    [Arguments("private static int Size => ~4;", false)]
    [Arguments("private static int Size => 'a';", false)]
    [Arguments("private static int Two => 2; private static int Size => Two;", false)]
    [Arguments("private static int Size { get => 4; set { } }", false)]
    [Arguments("private static int Size { get { return 4; } set { } }", false)]
    public async Task StaticGetterShapesUseTheirCurrentBoundHeuristicAsync(string property, bool bounded)
    {
        var allocation = bounded ? "stackalloc byte[Size]" : "{|PSH1009:stackalloc byte[Size]|}";
        var source = $$"""
            using System;
            using static Holder;

            static class Holder
            {
                public const int Imported = 4;
            }

            class C
            {
                private const int Base = 8;

                private static readonly int Other = 4;

                {{property}}

                int M()
                {
                    Span<byte> bytes = {{allocation}};
                    return bytes.Length;
                }
            }
            """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a getter returning the size of a non-primitive type is not treated as a constant bound.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    /// <remarks>Such a <c>sizeof</c> needs an unsafe context, so compiler diagnostics are not checked.</remarks>
    [Test]
    public Task SizeOfNonPrimitiveTypeIsNotAConstantBoundAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                using System;

                class C
                {
                    private static int Size => sizeof(Guid);

                    int M()
                    {
                        Span<byte> bytes = {|PSH1009:stackalloc byte[Size]|};
                        return bytes.Length;
                    }
                }
                """,
        };
        return test.RunAsync(CancellationToken.None);
    }
}
