// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyReadOnly = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2305CollectionPropertyShouldBeReadOnlyAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2305 tooling attribute recognition.</summary>
public class Sst2305CollectionPropertyShouldBeReadOnlyAnalyzerCoverageTests
{
    /// <summary>Checks tooling-only attributes do not exempt a collection property from the rule.</summary>
    /// <param name="attribute">The attribute text without brackets.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("SuppressMessage(\"Category\", \"Id\")")]
    [Arguments("SuppressMessageAttribute(\"Category\", \"Id\")")]
    [Arguments("UnconditionalSuppressMessage(\"Category\", \"Id\")")]
    [Arguments("UnconditionalSuppressMessageAttribute(\"Category\", \"Id\")")]
    [Arguments("ExcludeFromCodeCoverage")]
    [Arguments("ExcludeFromCodeCoverageAttribute")]
    [Arguments("EditorBrowsable(EditorBrowsableState.Never)")]
    [Arguments("EditorBrowsableAttribute(EditorBrowsableState.Never)")]
    [Arguments("CompilerGenerated")]
    [Arguments("CompilerGeneratedAttribute")]
    [Arguments("DebuggerBrowsable(DebuggerBrowsableState.Never)")]
    [Arguments("DebuggerBrowsableAttribute(DebuggerBrowsableState.Never)")]
    [Arguments("DebuggerDisplay(\"Items\")")]
    [Arguments("DebuggerDisplayAttribute(\"Items\")")]
    [Arguments("DebuggerHidden")]
    [Arguments("DebuggerHiddenAttribute")]
    [Arguments("DebuggerNonUserCode")]
    [Arguments("DebuggerNonUserCodeAttribute")]
    [Arguments("System.Diagnostics.DebuggerHidden")]
    [Arguments("global::System.Diagnostics.DebuggerNonUserCode")]
    public Task ToolingAttributesStillReportAsync(string attribute) =>
        VerifyReadOnly.VerifyAnalyzerAsync($$"""
            using System;
            using System.Collections.Generic;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Runtime.CompilerServices;

            public class C
            {
                [{{attribute}}]
                public List<int> {|SST2305:Items|} { get; set; }
            }
            """);

    /// <summary>Checks a generic attribute is treated as a possible contract and exempts the property.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GenericAttributeExemptsPropertyAsync() =>
        VerifyReadOnly.VerifyAnalyzerAsync("""
            using System;
            using System.Collections.Generic;

            public sealed class ContractAttribute<T> : Attribute
            {
            }

            public class C
            {
                [Contract<int>]
                public List<int> Items { get; set; }
            }
            """);

    /// <summary>Checks class-level and method-only tooling attributes do not exempt a collection property.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task ClassAndErrorRecoveryToolingAttributesStillReportAsync()
    {
        const string Source = """
            using System.Collections.Generic;
            using System.Diagnostics;

            [DebuggerTypeProxy(typeof(object))]
            [DebuggerVisualizer(typeof(object))]
            [DebuggerStepThrough]
            [DebuggerStepperBoundary]
            [DebuggerDisableUserUnhandledExceptions]
            public class C
            {
                public List<int> {|SST2305:Items|} { get; set; }
            }
            """;
        var test = new VerifyReadOnly.Test { CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Checks an unresolved member assignment on a private-type property under error recovery does not crash.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task UnresolvedWriteAndOrphanPropertyUnderErrorRecoveryAsync()
    {
        const string Source = """
            using System.Collections.Generic;

            namespace N
            {
                public List<int> {|SST2305:Orphan|} { get; set; }
            }

            public class C
            {
                private sealed class Nested
                {
                    public List<int> {|SST2305:Items|} { get; set; }
                }

                public void M() => missing.Items = null;
            }
            """;
        var test = new VerifyReadOnly.Test { CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
