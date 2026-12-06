// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1410AggressiveInliningAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the modifier, operator and test-attribute checks in <see cref="Psh1410AggressiveInliningAnalyzer"/>.</summary>
public class Psh1410AggressiveInliningAnalyzerCoverageTests
{
    /// <summary>Verifies an attribute that only resembles a test framework attribute does not exempt the forwarder.</summary>
    /// <param name="declaration">The declaration of the lookalike attribute.</param>
    /// <param name="attribute">How the attribute is written on the method.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("namespace Other.Framework { public class TestAttribute : System.Attribute { } }", "Other.Framework.Test")]
    [Arguments("namespace Framework { public class TestAttribute : System.Attribute { } }", "Framework.Test")]
    [Arguments("namespace NUnit.Framework { public class MarkerAttribute : System.Attribute { } }", "NUnit.Framework.Marker")]
    [Arguments("namespace Outer.NUnit.Framework { public class TestAttribute : System.Attribute { } }", "Outer.NUnit.Framework.Test")]
    [Arguments("namespace Xunit { public class MarkerAttribute : System.Attribute { } }", "Xunit.Marker")]
    [Arguments("namespace Other.Xunit { public class FactAttribute : System.Attribute { } }", "Other.Xunit.Fact")]
    [Arguments("namespace Microsoft.VisualStudio.TestTools.UnitTesting { public class MarkerAttribute : System.Attribute { } }", "Microsoft.VisualStudio.TestTools.UnitTesting.Marker")]
    [Arguments("namespace Other.UnitTesting { public class TestMethodAttribute : System.Attribute { } }", "Other.UnitTesting.TestMethod")]
    [Arguments("namespace Other.TestTools.UnitTesting { public class TestMethodAttribute : System.Attribute { } }", "Other.TestTools.UnitTesting.TestMethod")]
    [Arguments("namespace Other.VisualStudio.TestTools.UnitTesting { public class TestMethodAttribute : System.Attribute { } }", "Other.VisualStudio.TestTools.UnitTesting.TestMethod")]
    [Arguments(
        "namespace Outer.Microsoft.VisualStudio.TestTools.UnitTesting { public class TestMethodAttribute : System.Attribute { } }",
        "Outer.Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod")]
    [Arguments("public class Outer { public class TestAttribute : System.Attribute { } }", "Outer.Test")]
    public async Task LookalikeTestAttributeDoesNotExemptTheForwarderAsync(string declaration, string attribute)
    {
        var source = $$"""
            {{declaration}}

            public class C
            {
                [{{attribute}}]
                public int {|PSH1410:M|}() => Helper();

                private static int Helper()
                {
                    return 1;
                }
            }
            """;

        await Verify.VerifyAnalyzerAsync(source);
    }

    /// <summary>Verifies each modifier that rules a member out stops it being reported.</summary>
    /// <param name="member">The member declaration to analyze.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("public virtual int M() => Helper();")]
    [Arguments("public async System.Threading.Tasks.Task<int> M() => await System.Threading.Tasks.Task.FromResult(Helper());")]
    [Arguments("public partial int M();\n    public partial int M() => Helper();")]
    public async Task DisqualifyingModifierIsCleanAsync(string member)
    {
        var source = $$"""
            public partial class C
            {
                {{member}}

                private static int Helper()
                {
                    return 1;
                }
            }
            """;

        await Verify.VerifyAnalyzerAsync(source);
    }

    /// <summary>Verifies an overriding member is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OverridingMemberIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class Base
            {
                public virtual int M()
                {
                    return 1;
                }
            }

            public class C : Base
            {
                public override int M() => Helper();

                private static int Helper()
                {
                    return 2;
                }
            }
            """);

    /// <summary>Verifies an expression-bodied operator that only forwards is reported on the operator token.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ForwardingOperatorIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public static C operator {|PSH1410:+|}(C left, C right) => Add(left, right);

                private static C Add(C left, C right)
                {
                    return left;
                }
            }
            """);

    /// <summary>Verifies a fully qualified <c>MethodImplAttribute</c> already records the inlining decision.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task QualifiedMethodImplAttributeIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
                public int M() => Helper();

                private static int Helper()
                {
                    return 1;
                }
            }
            """);

    /// <summary>Verifies a forwarder inside a conditional compilation region is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ForwarderInsideConditionalRegionIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
            #if NEVER_DEFINED
                public int M() => Helper();
            #endif

                private static int Helper()
                {
                    return 1;
                }
            }
            """);

    /// <summary>Verifies a framework whose <c>MethodImplOptions</c> has no <c>AggressiveInlining</c> member gets no diagnostic.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task OptionsWithoutAggressiveInliningIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            namespace System.Runtime.CompilerServices { public enum MethodImplOptions { NoInlining = 8 } }
            public class C
            {
                public int M() => Helper();

                private static int Helper()
                {
                    return 1;
                }
            }
            """);

    /// <summary>Verifies a compilation with no references, and so no <c>MethodImplOptions</c>, gets no diagnostic.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CompilationWithoutOptionsTypeIsCleanAsync()
    {
        const string Source = "class C { int M() => Helper(); static int Helper() { return 1; } }";
        var diagnostics = await ReferencelessCompilationAnalysis.GetAnalyzerDiagnosticsAsync(new Psh1410AggressiveInliningAnalyzer(), Source);
        await Assert.That(diagnostics).IsEmpty();
    }
}
