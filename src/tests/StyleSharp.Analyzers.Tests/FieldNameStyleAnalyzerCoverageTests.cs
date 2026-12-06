// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using VerifyFieldNameStyle = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.FieldNameStyleAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for prefixed and unnamed fields in <see cref="FieldNameStyleAnalyzer"/>.</summary>
public class FieldNameStyleAnalyzerCoverageTests
{
    /// <summary>Verifies each flagged prefix is reported together with the underscore rule.</summary>
    /// <param name="modifiers">The field modifiers.</param>
    /// <param name="name">The prefixed field name.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("public", "m_count")]
    [Arguments("public static", "s_total")]
    [Arguments("public", "t_value")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task PrefixedFieldsAreReportedAsync(string modifiers, string name) =>
        VerifyFieldNameStyle.VerifyAnalyzerAsync(
            $$"""
            public class C
            {
                {{modifiers}} int {|SST1308:{|SST1310:{{name}}|}|};
            }
            """);

    /// <summary>Verifies a field declarator with a missing identifier token is ignored.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FieldWithoutNameIsIgnoredAsync() =>
        new VerifyFieldNameStyle.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                public class C
                {
                    public int count, ;
                }
                """,
        }.RunAsync(CancellationToken.None);
}
