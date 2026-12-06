// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1209StringCreateAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the buffer pattern matching in <see cref="Psh1209StringCreateAnalyzer"/>.</summary>
public class Psh1209StringCreateAnalyzerCoverageTests
{
    /// <summary>Verifies the buffer copy, write and rebuild pattern is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BufferPatternIsReportedAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public string M(string s)
                {
                    var chars = {|PSH1209:s.ToCharArray()|};
                    chars[0] = 'x';
                    return new string(chars);
                }
            }
            """);

    /// <summary>Verifies shapes that are not the copy-mutate-rebuild pattern are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonPatternShapesAreCleanAsync() =>
        VerifyAsync(
            """
            using System.Text;

            public class Custom
            {
                public char[] ToCharArray() => new char[1];
            }

            public class C
            {
                public char[] ToCharArray() => new char[1];

                public string Range(string s)
                {
                    var chars = s.ToCharArray(0, 1);
                    chars[0] = 'x';
                    return new string(chars);
                }

                public string Bare()
                {
                    var chars = ToCharArray();
                    chars[0] = 'x';
                    return new string(chars);
                }

                public string Assigned(string s)
                {
                    char[] chars;
                    chars = s.ToCharArray();
                    chars[0] = 'x';
                    return new string(chars);
                }

                public string NotAStringReceiver(Custom custom)
                {
                    var chars = custom.ToCharArray();
                    chars[0] = 'x';
                    return new string(chars);
                }
            }
            """);

    /// <summary>Verifies copies declared in a for initializer or a switch section are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonBlockScopesAreCleanAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public string InForInitializer(string s)
                {
                    for (var chars = s.ToCharArray(); chars.Length > 0;)
                    {
                        chars[0] = 'x';
                        return new string(chars);
                    }

                    return string.Empty;
                }

                public string InSwitchSection(string s, int kind)
                {
                    switch (kind)
                    {
                        case 1:
                            var chars = s.ToCharArray();
                            chars[0] = 'x';
                            return new string(chars);
                        default:
                            return s;
                    }
                }
            }
            """);

    /// <summary>Verifies copies that are never both written and rebuilt are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task IncompleteUsesAreCleanAsync() =>
        VerifyAsync(
            """
            using System.Text;

            public class C
            {
                public string WriteOnly(string s)
                {
                    var chars = s.ToCharArray();
                    chars[0] = 'x';
                    return s;
                }

                public string RebuildOnly(string s)
                {
                    var chars = s.ToCharArray();
                    return new string(chars);
                }

                public string Other(string s, char[] other)
                {
                    var chars = s.ToCharArray();
                    chars[0] = 'x';
                    var builder = new StringBuilder();
                    _ = builder.Append(chars);
                    _ = new string(chars, 0, 1);
                    _ = new StringBuilder(chars.Length);
                    return new string(other);
                }
            }
            """);

    /// <summary>Verifies a framework without the span action type the replacement needs is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FrameworkWithoutSpanActionIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net462,
            TestCode = """
                public class C
                {
                    public string M(string s)
                    {
                        var chars = s.ToCharArray();
                        chars[0] = 'x';
                        return new string(chars);
                    }
                }
                """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a buffer copied from a receiver with no type, while the code is being written, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ReceiverWithoutTypeIsCleanAsync()
    {
        const string Source = """
            public class C
            {
                public string M()
                {
                    var chars = System.ToCharArray();
                    chars[0] = 'x';
                    return new string(chars);
                }
            }
            """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs an analyzer verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
