// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1211RemoveIntermediateToStringAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the interpolation and receiver checks in <see cref="Psh1211RemoveIntermediateToStringAnalyzer"/>.</summary>
public class Psh1211RemoveIntermediateToStringAnalyzerCoverageTests
{
    /// <summary>The reference assemblies a verification runs against.</summary>
    private enum Framework
    {
        /// <summary>.NET 9.</summary>
        Net90 = 0,

        /// <summary>.NET Framework 4.6.2.</summary>
        Net462 = 1,
    }

    /// <summary>Verifies <c>ToString</c> shapes that cannot be dropped are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonDroppableToStringShapesAreCleanAsync() =>
        VerifyAsync(
            Framework.Net90,
            """
            using System;

            public class Base
            {
                public override string ToString() => "base";
            }

            public class C : Base
            {
                public string Formattable(int value) => ((FormattableString)$"a{value.ToString()}").ToString();

                public string SingleHole(int value) => $"{value.ToString()}";

                public string FromBase() => $"a{base.ToString()}";

                public string Own() => $"a{ToString()}";
            }
            """);

    /// <summary>Verifies a ref struct receiver cannot be formatted directly where the framework has no interpolation handler.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RefStructWithoutHandlerIsCleanAsync() =>
        VerifyAsync(
            Framework.Net462,
            """
            public ref struct Slice
            {
                public override string ToString() => string.Empty;
            }

            public class C
            {
                public string RefLike(Slice slice) => $"a{slice.ToString()}";

                public string Plain(int value) => $"a{ {|PSH1211:value.ToString()|} }";
            }
            """);

    /// <summary>Verifies a receiver with no type, such as a namespace typed mid-edit, is left alone where there is no interpolation handler.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UntypedReceiverWithoutHandlerIsCleanAsync()
    {
        const string Source = """
            public class C
            {
                public string M() => $"a{System.ToString()}";
            }
            """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net462, TestCode = Source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs an analyzer verification against the chosen reference assemblies.</summary>
    /// <param name="framework">The framework to compile against.</param>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(Framework framework, string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = framework == Framework.Net90 ? AnalyzerFrameworks.Net90 : AnalyzerFrameworks.Net462, TestCode = source, };

        await test.RunAsync(CancellationToken.None);
    }
}
