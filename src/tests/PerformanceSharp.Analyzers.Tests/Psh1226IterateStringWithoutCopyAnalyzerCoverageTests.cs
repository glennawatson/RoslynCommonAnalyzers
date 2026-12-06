// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1226IterateStringWithoutCopyAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the shape and usage checks of <see cref="Psh1226IterateStringWithoutCopyAnalyzer"/>.</summary>
public class Psh1226IterateStringWithoutCopyAnalyzerCoverageTests
{
    /// <summary>Verifies the declared types the fix can retype.</summary>
    /// <param name="type">The declared type text.</param>
    /// <param name="expected">Whether the type can be retyped.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("var", true)]
    [Arguments("char[]", true)]
    [Arguments("int[]", false)]
    [Arguments("char[,]", false)]
    [Arguments("char[][]", false)]
    [Arguments("string", false)]
    public async Task DeclaredTypeRetypeabilityIsClassifiedAsync(string type, bool expected) =>
        await Assert.That(Psh1226IterateStringWithoutCopyAnalyzer.IsCharArrayOrVar(SyntaxFactory.ParseTypeName(type))).IsEqualTo(expected);

    /// <summary>Verifies a declaration of several variables is not retypeable.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MultiVariableDeclarationIsNotRetypeableAsync()
    {
        var statement = (LocalDeclarationStatementSyntax)SyntaxFactory.ParseStatement("char[] a = text.ToCharArray(), b = text.ToCharArray();");
        var invocation = (InvocationExpressionSyntax)statement.Declaration.Variables[0].Initializer!.Value;

        var found = Psh1226IterateStringWithoutCopyAnalyzer.TryGetRetypeableLocal(invocation, out var declarator, out var local);

        await Assert.That(found).IsFalse();
        await Assert.That(declarator).IsNull();
        await Assert.That(local).IsNull();
    }

    /// <summary>Verifies a copy used as part of a larger expression is not retypeable.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CopyInsideLargerExpressionIsNotRetypeableAsync()
    {
        var statement = (LocalDeclarationStatementSyntax)SyntaxFactory.ParseStatement("var a = Wrap(text.ToCharArray());");
        var wrapper = (InvocationExpressionSyntax)statement.Declaration.Variables[0].Initializer!.Value;
        var invocation = (InvocationExpressionSyntax)wrapper.ArgumentList.Arguments[0].Expression;

        var found = Psh1226IterateStringWithoutCopyAnalyzer.TryGetRetypeableLocal(invocation, out _, out _);

        await Assert.That(found).IsFalse();
    }

    /// <summary>Verifies a copy declared at the top level, which has no enclosing block, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TopLevelStatementCopyIsSilentAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       string text = "abc";
                       var chars = text.ToCharArray();
                       foreach (var c in chars)
                       {
                           _ = c;
                       }
                       """,
        };
        test.TestState.OutputKind = OutputKind.ConsoleApplication;

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a copy that is also cloned is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CopyThatIsClonedIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public int M(string text)
                {
                    var chars = text.ToCharArray();
                    var copy = chars.Clone();
                    foreach (var c in chars)
                    {
                        _ = c;
                    }

                    return copy is null ? 0 : chars.Length;
                }
            }
            """);

    /// <summary>Verifies a copy that is written through its indexer is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CopyThatIsWrittenIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public int M(string text)
                {
                    var chars = text.ToCharArray();
                    chars[0] = 'x';
                    return chars.Length;
                }
            }
            """);

    /// <summary>Verifies a copy handed to another method is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CopyPassedToMethodIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public int M(string text)
                {
                    var chars = text.ToCharArray();
                    return Count(chars);
                }

                private static int Count(char[] values) => values.Length;
            }
            """);

    /// <summary>Verifies a copy that is never used is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CopyThatIsNeverUsedIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public void M(string text)
                {
                    var chars = text.ToCharArray();
                }
            }
            """);

    /// <summary>Verifies names that only look like the local, such as members, named arguments and type names, do not stop the report.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SameNameThatIsNotTheLocalIsIgnoredAsync() =>
        VerifyAsync(
            """
            namespace Outer
            {
                public class chars
                {
                }
            }

            public class chars
            {
            }

            public class Holder
            {
                public int chars;
            }

            public class C
            {
                public static void N(int chars)
                {
                }

                public int M(string text, Holder holder)
                {
                    var chars = {|PSH1226:text.ToCharArray()|};
                    var member = holder.chars;
                    var binding = holder?.chars;
                    N(chars: member);
                    var anonymous = new { chars = binding };
                    Outer.chars qualified = null;
                    global::chars aliased = null;
                    return chars.Length + chars[0] + anonymous.chars.GetValueOrDefault() + (qualified is null ? 0 : 1) + (aliased is null ? 0 : 1);
                }
            }
            """);

    /// <summary>Verifies a <c>ToCharArray</c> declared on a user type is not mistaken for the string one.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserToCharArrayIsSilentAsync() =>
        VerifyAsync(
            """
            public class Text
            {
                public char[] ToCharArray() => new char[0];
            }

            public class C
            {
                public int M(Text text)
                {
                    var chars = text.ToCharArray();
                    return chars.Length;
                }
            }
            """);

    /// <summary>Verifies a copy read through another member, such as <c>Rank</c>, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CopyReadThroughOtherMemberIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public int M(string text)
                {
                    var chars = text.ToCharArray();
                    return chars.Rank;
                }
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
