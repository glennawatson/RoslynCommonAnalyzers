// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using VerifyOsCheck = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2293OperatingSystemCheckAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the platform mapping and binding checks of <see cref="Sst2293OperatingSystemCheckAnalyzer"/>.</summary>
public class Sst2293OperatingSystemCheckAnalyzerCoverageTests
{
    /// <summary>Verifies each mapped platform is reported.</summary>
    /// <param name="platform">The <c>OSPlatform</c> property name.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("Linux")]
    [Arguments("OSX")]
    [Arguments("FreeBSD")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task MappedPlatformsAreReportedAsync(string platform) =>
        RunAsync(
            $$"""
            using System.Runtime.InteropServices;

            class C
            {
                bool Check() => {|SST2293:RuntimeInformation.IsOSPlatform(OSPlatform.{{platform}})|};
            }
            """);

    /// <summary>Verifies calls that do not bind to the framework check, or name an unmapped platform, are left alone.</summary>
    /// <param name="members">The members of the test class.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("bool Check() => RuntimeInformation.IsOSPlatform(Custom.Android);")]
    [Arguments("bool Check() => RuntimeInformation.IsOSPlatform(CustomFields.Windows);")]
    [Arguments("bool Check() => RuntimeInformation.IsOSPlatform(Fake.Windows);")]
    [Arguments("bool Check() => new Checker().IsOSPlatform(OSPlatform.Windows);")]
    [Arguments("bool Check() => Fakes.RuntimeInformation.IsOSPlatform(OSPlatform.Windows);")]
    [Arguments("bool Check() => Checker.Other(OSPlatform.Windows);")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task OtherCallsAreCleanAsync(string members) =>
        RunAsync(
            $$"""
            using System.Runtime.InteropServices;

            namespace Fakes
            {
                static class RuntimeInformation
                {
                    public static bool IsOSPlatform(OSPlatform platform) => false;
                }
            }

            static class Custom
            {
                public static OSPlatform Android => OSPlatform.Create("ANDROID");
            }

            static class CustomFields
            {
                public static readonly OSPlatform Windows = OSPlatform.Windows;
            }

            static class Fake
            {
                public static OSPlatform Windows => OSPlatform.Windows;
            }

            class Checker
            {
                public bool IsOSPlatform(OSPlatform platform) => false;

                public static bool Other(OSPlatform platform) => false;
            }

            class C
            {
                {{members}}
            }
            """);

    /// <summary>Runs the analyzer against the .NET 8 reference set.</summary>
    /// <param name="source">The markup source.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task RunAsync(string source) =>
        new VerifyOsCheck.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(CancellationToken.None);
}
