// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1200AvoidCaseConversionComparisonAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the <c>Equals</c> shapes and binding checks in <see cref="Psh1200AvoidCaseConversionComparisonAnalyzer"/>.</summary>
public class Psh1200AvoidCaseConversionComparisonAnalyzerCoverageTests
{
    /// <summary>Verifies the static and instance <c>Equals</c> shapes over case conversions are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EqualsShapesAreReportedAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public bool Static(string a, string b) => string.{|PSH1200:Equals|}(a.ToLower(), b.ToLower());

                public bool Instance(string a, string b) => a.ToUpperInvariant().{|PSH1200:Equals|}(b.ToUpperInvariant());

                public bool Operator(string a, string b) => a.ToLower() {|PSH1200:==|} b.ToLower();
            }
            """);

    /// <summary>Verifies <c>Equals</c> calls that do not compare two matching case conversions are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonMatchingEqualsShapesAreCleanAsync() =>
        VerifyAsync(
            """
            using System;

            public class C
            {
                public bool StaticRightPlain(string a, string b) => string.Equals(a.ToLower(), b);

                public bool StaticLeftPlain(string a, string b) => string.Equals(a, b.ToLower());

                public bool StaticMixedNames(string a, string b) => string.Equals(a.ToLower(), b.ToUpper());

                public bool StaticWithComparison(string a, string b) => string.Equals(a.ToLower(), b.ToLower(), StringComparison.Ordinal);

                public bool InstanceRightPlain(string a, string b) => a.ToLower().Equals(b);

                public bool InstanceLeftPlain(string a, string b) => a.Equals(b.ToLower());

                public bool InstanceMixedNames(string a, string b) => a.ToLower().Equals(b.ToUpper());

                public bool NotEqualsPlain(string a, string b) => a.ToLower() != b;

                public bool ToLowerWithArgument(string a, string b) => a.ToLower(null) == b.ToLower(null);

                public bool Unrelated(string a, string b) => a.Equals(b);
            }
            """);

    /// <summary>Verifies lookalike types whose conversions or <c>Equals</c> are not the string ones are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LookalikeTypesAreCleanAsync() =>
        VerifyAsync(
            """
            public class Custom
            {
                public string ToLower() => string.Empty;

                public static bool Equals(string left, string right) => left == right;

                public bool Equals(Custom other) => true;
            }

            public class ObjectReturning
            {
                public object ToLower() => string.Empty;
            }

            public static class Extensions
            {
                public static string ToUpper(this int value) => string.Empty;
            }

            public class C
            {
                public bool CustomOperator(Custom a, Custom b) => a.ToLower() == b.ToLower();

                public bool CustomStaticEquals(Custom a, Custom b) => Custom.Equals(a.ToLower(), b.ToLower());

                public bool CustomInstanceEquals(Custom a, Custom b) => a.Equals(b.ToLower());

                public bool ObjectInstanceEquals(string a, ObjectReturning b) => a.ToLower().Equals(b.ToLower());

                public bool ObjectStaticEquals(ObjectReturning a, ObjectReturning b) => string.Equals(a.ToLower(), b.ToLower());

                public bool ExtensionOperator(int a, int b) => a.ToUpper() == b.ToUpper();
            }
            """);

    /// <summary>Verifies a conversion on a receiver that does not bind, while the code is being written, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnboundConversionIsCleanAsync()
    {
        const string Source = """
            public class C
            {
                public bool M(string text) => missing.ToLower() == text.ToLower();
            }
            """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs an analyzer verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
