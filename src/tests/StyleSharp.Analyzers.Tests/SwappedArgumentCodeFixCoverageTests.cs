// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the shared argument swap fix for missing, malformed and out-of-range partners.</summary>
public class SwappedArgumentCodeFixCoverageTests
{
    /// <summary>The property key that names the swap partner.</summary>
    private const string PartnerKey = "Partner";

    /// <summary>The call used by the tests.</summary>
    private const string CallText = "f(a, b)";

    /// <summary>Verifies which index pairs can be swapped.</summary>
    /// <param name="index">The index of the reported argument.</param>
    /// <param name="partner">The index of the argument to swap with.</param>
    /// <param name="expected">Whether the pair is swappable.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, 1, true)]
    [Arguments(1, 0, true)]
    [Arguments(-1, 1, false)]
    [Arguments(0, -1, false)]
    [Arguments(0, 0, false)]
    [Arguments(5, 1, false)]
    [Arguments(0, 5, false)]
    public async Task OnlyDistinctInRangePairsAreSwappableAsync(int index, int partner, bool expected)
    {
        var list = ((InvocationExpressionSyntax)SyntaxFactory.ParseExpression(CallText)).ArgumentList;
        await Assert.That(SwappedArgumentCodeFix.IsSwappablePair(list, index, partner)).IsEqualTo(expected);
    }

    /// <summary>Verifies the swap is built or refused depending on the diagnostic.</summary>
    /// <param name="partner">The partner property, or <see langword="null"/> to omit it.</param>
    /// <param name="target">The text the diagnostic points at.</param>
    /// <param name="expected">Whether a swap is expected.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("1", "a", true)]
    [Arguments(null, "a", false)]
    [Arguments("x", "a", false)]
    [Arguments("5", "a", false)]
    [Arguments("1", "f", false)]
    public async Task SwapIsBuiltOnlyForUsableDiagnosticsAsync(string? partner, string target, bool expected)
    {
        var root = SyntaxFactory.ParseExpression(CallText);
        var diagnostic = CreateDiagnostic(root, target, partner);
        var replacement = SwappedArgumentCodeFix.TryBuildSwap(root, diagnostic, PartnerKey);
        await Assert.That(replacement is not null).IsEqualTo(expected);
        await Assert.That(SwappedArgumentCodeFix.CanSwap(root, diagnostic, PartnerKey)).IsEqualTo(expected);
        if (replacement is not { } built)
        {
            return;
        }

        await Assert.That(built.Replacement.ToFullString()).IsEqualTo("(b, a)");
    }

    /// <summary>Verifies the deferred rewrite leaves nodes that are no longer a swappable list unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeferredRewriteIgnoresUnrelatedNodesAsync()
    {
        var root = SyntaxFactory.ParseExpression(CallText);
        var replacement = SwappedArgumentCodeFix.TryBuildSwap(root, CreateDiagnostic(root, "a", "1"), PartnerKey);
        var rewrite = replacement!.Value.RewriteCurrent!;
        var singleArgumentList = ((InvocationExpressionSyntax)SyntaxFactory.ParseExpression("f(a)")).ArgumentList;
        await Assert.That(rewrite(root)).IsSameReferenceAs(root);
        await Assert.That(rewrite(singleArgumentList)).IsSameReferenceAs(singleArgumentList);
    }

    /// <summary>Builds a diagnostic on the first occurrence of some text.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="target">The text the diagnostic points at.</param>
    /// <param name="partner">The partner property, or <see langword="null"/> to omit it.</param>
    /// <returns>The diagnostic.</returns>
    private static Diagnostic CreateDiagnostic(SyntaxNode root, string target, string? partner)
    {
        var descriptor = new DiagnosticDescriptor("TEST001", "Test", "Test", "Test", DiagnosticSeverity.Info, true);
        var span = new TextSpan(root.ToFullString().IndexOf(target, StringComparison.Ordinal), target.Length);
        var properties = partner is null
            ? ImmutableDictionary<string, string?>.Empty
            : ImmutableDictionary<string, string?>.Empty.Add(PartnerKey, partner);
        return Diagnostic.Create(descriptor, Location.Create(root.SyntaxTree, span), null, properties);
    }
}
