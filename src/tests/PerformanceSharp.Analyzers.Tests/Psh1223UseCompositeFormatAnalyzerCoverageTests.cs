// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1223UseCompositeFormatAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the rejection paths of <see cref="Psh1223UseCompositeFormatAnalyzer"/>.</summary>
public class Psh1223UseCompositeFormatAnalyzerCoverageTests
{
    /// <summary>Verifies a Format call with a named argument is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NamedArgumentFormatIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            public class C
            {
                public string M() => string.Format("{0}", arg0: 1);
            }
            """);

    /// <summary>Verifies a Format method declared on a user type is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserFormatMethodIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            public static class Helper
            {
                public static string Format(string format, object value) => format;
            }

            public class C
            {
                public string M() => Helper.Format("{0}", 1);
            }
            """);

    /// <summary>Verifies an instance method named Format is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InstanceFormatMethodIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            public class Formatter
            {
                public string Format(string format, object value) => format;
            }

            public class C
            {
                public string M(Formatter formatter) => formatter.Format("{0}", 1);
            }
            """);

    /// <summary>Verifies a provider call with no values is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ProviderFormatWithoutValuesIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            using System.Globalization;

            public class C
            {
                public string M() => string.Format(CultureInfo.InvariantCulture, "{0}");
            }
            """);

    /// <summary>Verifies a call that already passes a parsed format is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AlreadyCompositeFormatIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            using System.Globalization;
            using System.Text;

            public class C
            {
                public string M(CompositeFormat format) => string.Format(CultureInfo.InvariantCulture, format, 1);
            }
            """);

    /// <summary>Verifies the rule stays silent when a CompositeFormat type exists but string has no matching Format overload.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CompositeFormatTypeWithoutFormatOverloadIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net462,
            """
            namespace System.Text
            {
                public sealed class CompositeFormat
                {
                }
            }

            public class C
            {
                public string M() => string.Format("{0}", 1);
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
