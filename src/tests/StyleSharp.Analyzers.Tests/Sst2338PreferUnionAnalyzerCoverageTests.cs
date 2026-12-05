// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;

using VerifyUnion = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2338PreferUnionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2338 discriminator name check on enum members.</summary>
public class Sst2338PreferUnionAnalyzerCoverageTests
{
    /// <summary>A stand-in union marker, so the rule sees a runtime that supports unions.</summary>
    private const string Marker = """
        #nullable enable
        namespace System.Runtime.CompilerServices { public interface IUnion { } }

        """;

    /// <summary>Checks an enum member whose name is not a discriminator word is skipped while a real tag is still found.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EnumMemberWithOrdinaryNameIsNotADiscriminatorAsync() =>
        RunAsync(Marker + """
            public enum PayloadKind
            {
                Text,
                Bytes,
            }

            public enum Appearance
            {
                Plain,
                Fancy,
            }

            public sealed class {|SST2338:Payload|}
            {
                public Payload(string text)
                {
                    Kind = PayloadKind.Text;
                    Text = text;
                }

                public Payload(byte[] bytes)
                {
                    Kind = PayloadKind.Bytes;
                    Bytes = bytes;
                }

                public PayloadKind Kind { get; }

                public Appearance Style { get; }

                public string? Text { get; }

                public byte[]? Bytes { get; }
            }
            """);

    /// <summary>Checks the constructor count is read from syntax: a non-partial type needs exactly two instance constructors.</summary>
    /// <param name="extraConstructor">A further constructor, or an empty string.</param>
    /// <param name="reported">Whether the type is expected to be reported.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("", true)]
    [Arguments("static Payload() { }", true)]
    [Arguments("public Payload() { }", false)]
    public Task ConstructorCountGatesTheRuleAsync(string extraConstructor, bool reported) =>
        RunAsync(Marker + $$"""
            public enum PayloadKind { Text, Bytes }

            public sealed class {{(reported ? "{|SST2338:Payload|}" : "Payload")}}
            {
                {{extraConstructor}}

                public Payload(string text)
                {
                    Kind = PayloadKind.Text;
                    Text = text;
                }

                public Payload(byte[] bytes)
                {
                    Kind = PayloadKind.Bytes;
                    Bytes = bytes;
                }

                public PayloadKind Kind { get; }

                public string? Text { get; }

                public byte[]? Bytes { get; }
            }
            """);

    /// <summary>Checks a partial type whose constructors sit in different parts is still found.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PartialTypeWithConstructorsInEachPartIsReportedAsync() =>
        RunAsync(Marker + """
            public enum PayloadKind { Text, Bytes }

            public sealed partial class {|SST2338:Payload|}
            {
                public Payload(string text)
                {
                    Kind = PayloadKind.Text;
                    Text = text;
                }

                public PayloadKind Kind { get; }

                public string? Text { get; }

                public byte[]? Bytes { get; }
            }

            public sealed partial class Payload
            {
                public Payload(byte[] bytes)
                {
                    Kind = PayloadKind.Bytes;
                    Bytes = bytes;
                }
            }
            """);

    /// <summary>Runs the verifier with the preview language version.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyUnion.Test { TestCode = source };

        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.Preview));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
