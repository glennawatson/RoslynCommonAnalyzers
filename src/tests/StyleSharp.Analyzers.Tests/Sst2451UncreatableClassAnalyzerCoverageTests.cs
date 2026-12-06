// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyUncreatable = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2451UncreatableClassAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2451 constructor attribute and creation scan shapes.</summary>
public class Sst2451UncreatableClassAnalyzerCoverageTests
{
    /// <summary>Checks unrelated and alias-qualified attributes and non-serialization signatures do not hide the defect.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnrelatedAttributesAndSignaturesAreReportedAsync() =>
        VerifyUncreatable.VerifyAnalyzerAsync("""
            using System;

            public sealed class MyMarkAttribute : Attribute
            {
            }

            public sealed class {|SST2451:C|}
            {
                [Obsolete]
                private C(int first, string second)
                {
                }

                [global::MyMark]
                private C(string only)
                {
                }
            }
            """);

    /// <summary>Checks creations and base types naming other types do not count as creating the class.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CreationsOfOtherTypesAreReportedAsync() =>
        VerifyUncreatable.VerifyAnalyzerAsync("""
            using System.Collections.Generic;

            public class Other
            {
            }

            public class Generic<T>
            {
            }

            public class {|SST2451:C|}
            {
                private C()
                {
                }

                public object First() => new Other();

                public object Second() => new Other();

                public class Nested : Other
                {
                }

                public class NestedGeneric : Generic<int>
                {
                }

                public class NestedQualified : System.Collections.Generic.List<int>
                {
                }
            }
            """);

    /// <summary>Checks a nested class that derives from the outer class counts as creating it.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NestedDerivedClassIsCleanAsync() =>
        VerifyUncreatable.VerifyAnalyzerAsync("""
            public class C
            {
                private C()
                {
                }

                private sealed class Nested : C
                {
                }
            }
            """);

    /// <summary>Checks an unresolved self-creation under error recovery does not count as creating the class.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task UnresolvedCreationStillReportsAsync()
    {
        const string Source = """
            public class {|SST2451:C|}
            {
                private C()
                {
                }

                public static object Bad() => new C(123);
            }
            """;
        var test = new VerifyUncreatable.Test { CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
