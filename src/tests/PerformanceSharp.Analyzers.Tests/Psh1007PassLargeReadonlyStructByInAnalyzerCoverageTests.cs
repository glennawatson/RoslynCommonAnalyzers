// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1007PassLargeReadonlyStructByInAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the write detection in <see cref="InParameterBodyScan"/>.</summary>
public class Psh1007PassLargeReadonlyStructByInAnalyzerCoverageTests
{
    /// <summary>A large readonly struct that defines the unary operators the tests apply.</summary>
    private const string Structs = """

        public readonly struct Wide
        {
            public readonly long A;
            public readonly long B;
            public readonly long C;
            public readonly long D;
            public readonly long E;

            public static Wide operator ++(Wide value) => value;

            public static Wide operator --(Wide value) => value;

            public static Wide operator -(Wide value) => value;

            public static Wide operator +(Wide value) => value;
        }
        """;

    /// <summary>Verifies a parameter that is incremented or decremented is never turned into an in parameter.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task IncrementAndDecrementAreWritesAsync() =>
        VerifyAsync(
            """
            internal static class C
            {
                internal static long Post(Wide value)
                {
                    value++;
                    return value.A;
                }

                internal static long PostDecrement(Wide value)
                {
                    value--;
                    return value.A;
                }

                internal static long Pre(Wide value)
                {
                    ++value;
                    return value.A;
                }

                internal static long PreDecrement(Wide value)
                {
                    --value;
                    return value.A;
                }
            }
            """);

    /// <summary>Verifies a parameter that is only read through a non-writing prefix operator is still reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonWritingPrefixOperatorStillReportedAsync() =>
        VerifyAsync(
            """
            internal static class C
            {
                internal static long Negate(Wide {|PSH1007:value|}) => (-value).A;

                internal static long Plus(Wide {|PSH1007:value|}) => (+value).A;
            }
            """);

    /// <summary>Verifies a parameter passed by value is still reported, and one passed by <c>ref</c> or <c>out</c> is not.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OnlyByReferenceArgumentsAreWritesAsync() =>
        VerifyAsync(
            """
            internal static class C
            {
                internal static long ByValue(Wide {|PSH1007:value|}) => Read(value);

                internal static long ByRef(Wide value) => Mutate(ref value);

                internal static long ByOut(Wide value) => Replace(out value);

                private static long Read(Wide {|PSH1007:value|}) => value.A;

                private static long Mutate(ref Wide value) => value.A;

                private static long Replace(out Wide value)
                {
                    value = default;
                    return 0;
                }
            }
            """);

    /// <summary>Verifies a member with no body never stops a parameter from becoming an <c>in</c> parameter.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MissingBodyPermitsReadonlyReferenceAsync()
    {
        var tree = Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText("abstract class C { public abstract void M(int value); }");
        var compilation = Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create("BodylessMember", [tree], [RuntimeMetadataReferences.CoreLibrary]);
        var parameter = compilation.GetTypeByMetadataName("C")!.GetMembers("M")[0] is Microsoft.CodeAnalysis.IMethodSymbol method ? method.Parameters[0] : null;

        await Assert.That(parameter).IsNotNull();

        var result = InParameterBodyScan.CanBecomeReadonlyReference(null, parameter!, compilation.GetSemanticModel(tree), CancellationToken.None);

        await Assert.That(result).IsTrue();
    }

    /// <summary>Runs an analyzer verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source + Structs };

        await test.RunAsync(CancellationToken.None);
    }
}
