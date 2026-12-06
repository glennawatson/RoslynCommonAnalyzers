// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1224UseConvertToHexStringAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the rejection paths of <see cref="Psh1224UseConvertToHexStringAnalyzer"/>.</summary>
public class Psh1224UseConvertToHexStringAnalyzerCoverageTests
{
    /// <summary>Verifies a <c>Replace</c> declared on a user type is not mistaken for the string one.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserReplaceIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            public class Text
            {
                public string Replace(string oldValue, string newValue) => oldValue;
            }

            public static class Hex
            {
                public static Text ToString(byte[] bytes) => new Text();
            }

            public class C
            {
                public string M(byte[] bytes) => Hex.ToString(bytes).Replace("-", "");
            }
            """);

    /// <summary>Verifies a chain on a converter with no type, while the code is being written, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnboundChainIsSilentAsync()
    {
        const string Source = """
            public class C
            {
                public string M(byte[] bytes) => Missing.ToString(bytes).Replace("-", "");
            }
            """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source, CompilerDiagnostics = CompilerDiagnostics.None };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a compilation without <c>System.Convert</c> is never told to use it.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CompilationWithoutConvertIsSilentAsync()
    {
        const string Source = """class C { string M(byte[] bytes) => System.BitConverter.ToString(bytes).Replace("-", ""); }""";
        var diagnostics = await ReferencelessCompilationAnalysis.GetAnalyzerDiagnosticsAsync(new Psh1224UseConvertToHexStringAnalyzer(), Source);
        await Assert.That(diagnostics).IsEmpty();
    }

    /// <summary>Verifies an instance ToString followed by the hyphen strip is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InstanceToStringIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            using System;

            public class C
            {
                public string M(Guid id) => id.ToString("D").Replace("-", "");
            }
            """);

    /// <summary>Verifies a ranged BitConverter.ToString, which has no matching hex overload, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RangedBitConverterToStringIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            using System;

            public class C
            {
                public string M(byte[] bytes) => BitConverter.ToString(bytes, 1).Replace("-", "");
            }
            """);

    /// <summary>Verifies a user type named BitConverter outside System is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserBitConverterIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            namespace Mine
            {
                public static class BitConverter
                {
                    public static string ToString(byte[] bytes) => "";
                }

                public class C
                {
                    public string M(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "");
                }
            }
            """);

    /// <summary>Verifies a replacement that is not empty is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonEmptyReplacementIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            using System;

            public class C
            {
                public string M(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", " ");
            }
            """);

    /// <summary>Verifies a replacement taken from a variable is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task VariableReplacementIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            using System;

            public class C
            {
                public string M(byte[] bytes, string other) => BitConverter.ToString(bytes).Replace("-", other);
            }
            """);

    /// <summary>Verifies a separator taken from a variable is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task VariableSeparatorIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            using System;

            public class C
            {
                public string M(byte[] bytes, string separator) => BitConverter.ToString(bytes).Replace(separator, "");
            }
            """);

    /// <summary>Verifies the rule stays silent where Convert.ToHexString does not exist.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FrameworkWithoutToHexStringIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net462,
            """
            using System;

            public class C
            {
                public string M(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "");
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="references">The reference assemblies.</param>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(ReferenceAssemblies references, string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = references, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
