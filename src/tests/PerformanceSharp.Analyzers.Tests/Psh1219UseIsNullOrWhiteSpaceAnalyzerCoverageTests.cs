// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1219UseIsNullOrWhiteSpaceAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the shape and binding checks of <see cref="Psh1219UseIsNullOrWhiteSpaceAnalyzer"/>.</summary>
public class Psh1219UseIsNullOrWhiteSpaceAnalyzerCoverageTests
{
    /// <summary>Verifies a trimmed value compared on the right-hand side resolves its receiver.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task RightHandTrimResolvesReceiverAsync()
    {
        var expression = SyntaxFactory.ParseExpression("\"\" != text.Trim()");

        var found = Psh1219UseIsNullOrWhiteSpaceAnalyzer.TryGetBlankTest(expression, out var receiver, out var negated);

        await Assert.That(found).IsTrue();
        await Assert.That(negated).IsTrue();
        await Assert.That(receiver!.ToString()).IsEqualTo("text");
    }

    /// <summary>Verifies a trimmed length compared on the right-hand side resolves its receiver.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task RightHandTrimLengthResolvesReceiverAsync()
    {
        var expression = SyntaxFactory.ParseExpression("0 == text.Trim().Length");

        var found = Psh1219UseIsNullOrWhiteSpaceAnalyzer.TryGetBlankTest(expression, out var receiver, out var negated);

        await Assert.That(found).IsTrue();
        await Assert.That(negated).IsFalse();
        await Assert.That(receiver!.ToString()).IsEqualTo("text");
    }

    /// <summary>Verifies a comparison with no trim on either side is not a blank test.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ComparisonWithoutTrimIsNotBlankTestAsync()
    {
        var expression = SyntaxFactory.ParseExpression("text == other");

        var found = Psh1219UseIsNullOrWhiteSpaceAnalyzer.TryGetBlankTest(expression, out var receiver, out _);

        await Assert.That(found).IsFalse();
        await Assert.That(receiver).IsNull();
    }

    /// <summary>Verifies a node that is neither a comparison nor a call is not a blank test.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonTestNodeIsNotBlankTestAsync()
    {
        var expression = SyntaxFactory.ParseExpression("text");

        var found = Psh1219UseIsNullOrWhiteSpaceAnalyzer.TryGetBlankTest(expression, out _, out var negated);

        await Assert.That(found).IsFalse();
        await Assert.That(negated).IsFalse();
    }

    /// <summary>Verifies a call with two arguments is not a blank test.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TwoArgumentCallIsNotBlankTestAsync()
    {
        var expression = SyntaxFactory.ParseExpression("string.IsNullOrEmpty(text.Trim(), 1)");

        var found = Psh1219UseIsNullOrWhiteSpaceAnalyzer.TryGetBlankTest(expression, out _, out _);

        await Assert.That(found).IsFalse();
    }

    /// <summary>Verifies a one-argument call whose argument is not a trim is not a blank test.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OneArgumentCallWithoutTrimIsNotBlankTestAsync()
    {
        var expression = SyntaxFactory.ParseExpression("string.IsNullOrEmpty(text)");

        var found = Psh1219UseIsNullOrWhiteSpaceAnalyzer.TryGetBlankTest(expression, out _, out _);

        await Assert.That(found).IsFalse();
    }

    /// <summary>Verifies a trimmed length compared with a non-zero value is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonZeroLengthComparisonIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public bool M(string text) => text.Trim().Length == 1;
            }
            """);

    /// <summary>Verifies a trimmed value compared with a non-empty literal is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonEmptyLiteralComparisonIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public bool M(string text) => text.Trim() == "a";
            }
            """);

    /// <summary>Verifies a trimmed value compared with a variable is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task VariableComparisonIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public bool M(string text, string other) => text.Trim() == other;
            }
            """);

    /// <summary>Verifies a field named Empty on a user type is not mistaken for string.Empty.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserEmptyFieldComparisonIsSilentAsync() =>
        VerifyAsync(
            """
            public static class Holder
            {
                public static readonly string Empty = "x";
            }

            public class C
            {
                public bool M(string text) => text.Trim() == Holder.Empty;
            }
            """);

    /// <summary>Verifies a Trim declared on a user type is not mistaken for the string one.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserTrimMethodIsSilentAsync() =>
        VerifyAsync(
            """
            public class Text
            {
                public Text Trim() => this;

                public string Value => "";
            }

            public class C
            {
                public bool M(Text text) => text.Trim().Value == "";
            }
            """);

    /// <summary>Verifies a trimmed value passed to an unrelated call is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TrimPassedToOtherCallIsSilentAsync() =>
        VerifyAsync(
            """
            using System;

            public class C
            {
                public void M(string text) => Console.WriteLine(text.Trim());
            }
            """);

    /// <summary>Verifies a trimmed value passed to a named-argument call is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NamedArgumentIsNullOrEmptyIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public bool M(string text) => string.IsNullOrEmpty(value: text.Trim());
            }
            """);

    /// <summary>Verifies a trimmed value passed as one of two arguments is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TwoArgumentCallWithTrimIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public bool M(string text) => string.Equals(text.Trim(), "");
            }
            """);

    /// <summary>Verifies a trimmed value as the sole argument of a non-string helper is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OtherTypeIsNullOrEmptyIsSilentAsync() =>
        VerifyAsync(
            """
            public static class Checks
            {
                public static bool IsNullOrEmpty(string value) => value is null || value.Length == 0;
            }

            public class C
            {
                public bool M(string text) => Checks.IsNullOrEmpty(text.Trim());
            }
            """);

    /// <summary>Verifies trimmed values that feed anything but an emptiness test are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonEmptinessUsesAreSilentAsync() =>
        VerifyAsync(
            """
            public class Holder
            {
                public static string Empty => "";

                public string Other = "";
            }

            public class Instance
            {
                public string Empty = "";
            }

            public class Wrapper
            {
                public Wrapper(string value)
                {
                }
            }

            public class C
            {
                public bool NonConstantLength(string text, int count) => text.Trim().Length == count;

                public bool NullLiteral(string text) => text.Trim() == null;

                public bool OtherMember(string text, Holder holder) => text.Trim() == holder.Other;

                public bool EmptyProperty(string text) => text.Trim() == Holder.Empty;

                public bool InstanceEmptyField(string text, Instance instance) => text.Trim() == instance.Empty;

                public bool Ordering(string text) => text.Trim().Length > 0;

                public string LengthText(string text) => text.Trim().Length.ToString();

                public Wrapper Creation(string text) => new Wrapper(text.Trim());
            }
            """);

    /// <summary>Verifies a <c>Trim</c> on a receiver with no type, while the code is being written, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnboundTrimIsSilentAsync()
    {
        const string Source = """
            public class C
            {
                public bool M() => missing.Trim().Length == 0;
            }
            """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies the rule reports only when the core library's string declares <c>IsNullOrWhiteSpace</c>.</summary>
    /// <param name="replacement">The replacement member the core library declares, if any.</param>
    /// <param name="expected">The number of diagnostics expected.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("", 0)]
    [Arguments("public static bool IsNullOrWhiteSpace(string value) => false;", 1)]
    public async Task ReportsOnlyWhenCoreLibraryHasIsNullOrWhiteSpaceAsync(string replacement, int expected)
    {
        var source = $$"""
            namespace System
            {
                public class Object { }
                public class ValueType { }
                public struct Void { }
                public struct Boolean { }
                public struct Int32 { }
                public sealed class String
                {
                    public int Length => 0;

                    public string Trim() => this;

                    {{replacement}}
                }
            }

            public class C
            {
                public bool M(string text) => text.Trim().Length == 0;
            }
            """;
        var diagnostics = await ReferencelessCompilationAnalysis.GetAnalyzerDiagnosticsAsync(new Psh1219UseIsNullOrWhiteSpaceAnalyzer(), source);
        await Assert.That(diagnostics.Length).IsEqualTo(expected);
    }

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
