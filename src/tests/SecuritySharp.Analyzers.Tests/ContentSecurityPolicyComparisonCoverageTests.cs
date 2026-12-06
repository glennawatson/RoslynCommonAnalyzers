// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;
using AnalyzeCsp = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1515PermissiveContentSecurityPolicyAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for assertion namespace recognition in <see cref="ContentSecurityPolicyComparison"/>.</summary>
public sealed class ContentSecurityPolicyComparisonCoverageTests
{
    /// <summary>Assertion look-alikes declared in the namespaces the rule recognizes.</summary>
    private const string AssertionStubs = """

        namespace Xunit
        {
            public static class Assert
            {
                public static void Equal(string expected, string actual)
                {
                }
            }
        }

        namespace Shouldly
        {
            public static class ShouldlyExtensions
            {
                public static void ShouldBe(this string actual, string expected)
                {
                }
            }
        }

        namespace Microsoft.VisualStudio.TestTools.UnitTesting
        {
            public static class Assert
            {
                public static void AreEqual(string expected, string actual)
                {
                }
            }
        }

        namespace NUnit.Framework
        {
            public static class Assert
            {
                public static void AreEqual(string expected, string actual)
                {
                }
            }
        }

        namespace Mine.Xunit
        {
            public static class Assert
            {
                public static void Equal(string expected, string actual)
                {
                }
            }
        }

        namespace Mine
        {
            public static class AssertionExtensions
            {
                public static void Should(this string actual)
                {
                }
            }
        }
        """;

    /// <summary>Every method name the comparison recognizes before binding.</summary>
    private static readonly string[] ComparisonNames =
    [
        "Should", "Substring",
        "Contains", "StartsWith", "EndsWith", "IndexOf", "LastIndexOf", "Equals", "Compare", "CompareOrdinal",
        "That", "Equal", "NotEqual", "AreEqual", "AreNotEqual", "IsEqualTo", "IsNotEqualTo", "EqualTo",
        "DoesNotContain", "Contain", "NotContain", "Be", "NotBe", "StartWith", "EndWith",
        "BeEquivalentTo", "NotBeEquivalentTo", "ContainEquivalentOf", "NotContainEquivalentOf",
        "ShouldBe", "ShouldNotBe", "ShouldContain", "ShouldNotContain",
    ];

    /// <summary>
    /// Verifies policy text compared through a recognized assertion namespace is treated as reference text, and is
    /// reported when the consumer is not a recognized comparison.
    /// </summary>
    /// <param name="statement">A consumer of the policy literal, with diagnostic markup where it is reported.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("Xunit.Assert.Equal(\"script-src 'unsafe-inline'\", policy);")]
    [Arguments("Shouldly.ShouldlyExtensions.ShouldBe(policy, \"script-src 'unsafe-inline'\");")]
    [Arguments("Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual(\"script-src 'unsafe-inline'\", policy);")]
    [Arguments("NUnit.Framework.Assert.AreEqual(\"script-src 'unsafe-inline'\", policy);")]
    [Arguments("Mine.Xunit.Assert.Equal({|SES1515:\"script-src 'unsafe-inline'\"|}, policy);")]
    [Arguments("{|CS0103:Equal|}({|SES1515:\"script-src 'unsafe-inline'\"|}, policy);")]
    [Arguments("var copy = {|SES1515:\"script-src 'unsafe-inline'\"|}; _ = copy;")]
    [Arguments("_ = string.Concat({|SES1515:\"script-src 'unsafe-inline'\"|}, policy);")]
    [Arguments("Mine.AssertionExtensions.Should({|SES1515:\"script-src 'unsafe-inline'\"|});")]
    [Arguments("_ = ((dynamic)policy) == {|SES1515:\"script-src 'unsafe-inline'\"|};")]
    [Arguments("_ = new System.Text.StringBuilder({|SES1515:\"script-src 'unsafe-inline'\"|});")]
    [Arguments("_ = {|SES1515:\"script-src 'unsafe-inline'\"|}.Length;")]
    [Arguments("_ = new System.Collections.Generic.Dictionary<string, int>()[{|SES1515:\"script-src 'unsafe-inline'\"|}];")]
    public Task OnlyRecognizedComparisonsAreReferenceTextAsync(string statement) =>
        VerifyAsync(
            $$"""
            class C
            {
                public void M(string policy) { {{statement}} }
            }
            """);

    /// <summary>Verifies every comparison name matches, and that changing any one character of it does not.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OnlyExactComparisonNamesMatchAsync()
    {
        await Assert.That(ContentSecurityPolicyComparison.IsComparisonName(null)).IsFalse();
        await Assert.That(ContentSecurityPolicyComparison.IsComparisonName(string.Empty)).IsFalse();

        foreach (var name in ComparisonNames)
        {
            await Assert.That(ContentSecurityPolicyComparison.IsComparisonName(name)).IsTrue();
            for (var i = 0; i < name.Length; i++)
            {
                var altered = string.Concat(name.AsSpan(0, i), "#", name.AsSpan(i + 1));
                await Assert.That(ContentSecurityPolicyComparison.IsComparisonName(altered)).IsFalse();
            }
        }
    }

    /// <summary>Verifies the assertion framework namespaces, and namespaces nested inside them, are recognized while look-alikes are not.</summary>
    /// <param name="namespaceName">The dotted namespace name.</param>
    /// <param name="expected">Whether it is an assertion namespace.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("TUnit.Assertions", true)]
    [Arguments("TUnit.Assertions.Extensions", true)]
    [Arguments("NUnit.Framework", true)]
    [Arguments("Microsoft.VisualStudio.TestTools.UnitTesting", true)]
    [Arguments("Xunit", true)]
    [Arguments("FluentAssertions", true)]
    [Arguments("Shouldly", true)]
    [Arguments("TUnit.Other", false)]
    [Arguments("Other.Assertions", false)]
    [Arguments("Outer.TUnit.Assertions", false)]
    [Arguments("Other.Framework", false)]
    [Arguments("Outer.NUnit.Framework", false)]
    [Arguments("Other.UnitTesting", false)]
    [Arguments("Other.TestTools.UnitTesting", false)]
    [Arguments("Other.VisualStudio.TestTools.UnitTesting", false)]
    [Arguments("Outer.Microsoft.VisualStudio.TestTools.UnitTesting", false)]
    [Arguments("Outer.Xunit", false)]
    [Arguments("Other", false)]
    public async Task AssertionNamespacesAreRecognizedAsync(string namespaceName, bool expected)
    {
        var tree = CSharpSyntaxTree.ParseText($"namespace {namespaceName} {{ class Marker {{ }} }}");
        var compilation = CSharpCompilation.Create("Namespaces", [tree], [RuntimeMetadataReferences.CoreLibrary]);
        var marker = compilation.GetTypeByMetadataName($"{namespaceName}.Marker")!;

        await Assert.That(ContentSecurityPolicyComparison.IsAssertionNamespace(marker.ContainingNamespace)).IsEqualTo(expected);
    }

    /// <summary>Runs an analyzer-only verification with the assertion look-alikes appended.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeCsp.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source + AssertionStubs };

        await test.RunAsync(CancellationToken.None);
    }
}
