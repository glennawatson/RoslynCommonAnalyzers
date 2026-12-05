// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.FileTypeNamespaceAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the member kinds <see cref="FileTypeNamespaceAnalyzer"/> counts (SST1402 and SST1403).</summary>
public class FileTypeNamespaceAnalyzerCoverageTests
{
    /// <summary>Verifies a second enum is counted as a second top-level type.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SecondEnumIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public enum First
            {
                A,
            }

            public enum {|SST1402:Second|}
            {
                B,
            }
            """);

    /// <summary>Verifies partial declarations of one type count once and delegates are not counted.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PartialDeclarationsAndDelegatesAreNotCountedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public partial class Widget
            {
            }

            public partial class Widget
            {
            }

            public delegate void Handler();

            public delegate void OtherHandler();
            """);

    /// <summary>Verifies a generic type and a non-generic type of the same name are distinct.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DifferentArityTypesAreDistinctAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class Widget
            {
            }

            public class {|SST1402:Widget|}<T>
            {
            }
            """);

    /// <summary>Verifies a second namespace is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SecondNamespaceIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            namespace First
            {
                public class A
                {
                }
            }

            namespace {|SST1403:Second|}
            {
                public class {|SST1402:B|}
                {
                }
            }
            """);
}
