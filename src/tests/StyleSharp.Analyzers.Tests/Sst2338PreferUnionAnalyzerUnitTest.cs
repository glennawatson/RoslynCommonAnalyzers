// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using VerifyUnion = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    StyleSharp.Analyzers.Sst2338PreferUnionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Unit tests for the prefer-union rule (SST2338, opt-in).</summary>
public class Sst2338PreferUnionAnalyzerUnitTest
{
    /// <summary>A stand-in union marker, so the rule sees a runtime that supports unions.</summary>
    private const string Marker = """
                                  #nullable enable
                                  namespace System.Runtime.CompilerServices { public interface IUnion { } }

                                  """;

    /// <summary>Verifies a tag beside coexisting nullable DTO payloads is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CoexistingNullableDtoPayloadsAreCleanAsync() =>
        RunAsync(Marker + """
            public enum PayloadKind
            {
                Text,
                Bytes,
            }

            public sealed class Payload
            {
                public PayloadKind Kind { get; set; }

                public string? Text { get; set; }

                public byte[]? Bytes { get; set; }
            }
            """);

    /// <summary>Verifies a tag beside a single payload is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SinglePayloadIsCleanAsync() =>
        RunAsync(Marker + """
            public enum PayloadKind
            {
                Text,
            }

            public sealed class Payload
            {
                public PayloadKind Kind { get; set; }

                public string? Text { get; set; }
            }
            """);

    /// <summary>Verifies payloads with no discriminator are not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NoDiscriminatorIsCleanAsync() =>
        RunAsync(Marker + """
            public sealed class Payload
            {
                public string? Text { get; set; }

                public byte[]? Bytes { get; set; }
            }
            """);

    /// <summary>Verifies a type that is already a union is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ExistingUnionIsCleanAsync() =>
        RunAsync(Marker + """
            public enum PayloadKind
            {
                Text,
                Bytes,
            }

            public sealed class Payload : System.Runtime.CompilerServices.IUnion
            {
                public PayloadKind Kind { get; }

                public string? Text { get; }

                public byte[]? Bytes { get; }
                public Payload(string text) { Kind = PayloadKind.Text; Text = text; }
                public Payload(byte[] bytes) { Kind = PayloadKind.Bytes; Bytes = bytes; }
            }
            """);

    /// <summary>Verifies nothing is reported when the runtime has no union support.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NoMarkerIsCleanAsync() =>
        RunAsync("""
            #nullable enable
            public enum PayloadKind
            {
                Text,
                Bytes,
            }

            public sealed class Payload
            {
                public PayloadKind Kind { get; }

                public string? Text { get; }

                public byte[]? Bytes { get; }
                public Payload(string text) { Kind = PayloadKind.Text; Text = text; }
                public Payload(byte[] bytes) { Kind = PayloadKind.Bytes; Bytes = bytes; }
            }
            """);

    /// <summary>Verifies a value-typed payload is not pushed toward a union, because the union form boxes it.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ValueTypePayloadIsCleanAsync() =>
        RunAsync(Marker + """
            public enum ReadingKind
            {
                Count,
                Ratio,
            }

            public sealed class Reading
            {
                public ReadingKind Kind { get; }

                public int? Count { get; }

                public double? Ratio { get; }
                    public Reading(int count) { Kind = ReadingKind.Count; Count = count; }
                    public Reading(double ratio) { Kind = ReadingKind.Ratio; Ratio = ratio; }
            }
            """);

    /// <summary>Verifies one value-typed payload is enough to leave a mixed type alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task MixedPayloadWithValueTypeIsCleanAsync() =>
        RunAsync(Marker + """
            public enum PayloadKind
            {
                Text,
                Count,
            }

            public sealed class Payload
            {
                public PayloadKind Kind { get; set; }

                public string? Text { get; set; }

                public int? Count { get; }
            }
            """);

    /// <summary>Verifies the boxing carve-out can be opted out of for a type where boxing does not matter.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ValueTypePayloadReportedWhenOptedInAsync()
    {
        var test = new VerifyUnion.Test
        {
            TestCode = Marker + """
                public enum ReadingKind
                {
                    Count,
                    Ratio,
                }

                public sealed class {|SST2338:Reading|}
                {
                    public ReadingKind Kind { get; }

                    public int? Count { get; }

                    public double? Ratio { get; }
                    public Reading(int count) { Kind = ReadingKind.Count; Count = count; }
                    public Reading(double ratio) { Kind = ReadingKind.Ratio; Ratio = ratio; }
                }
                """,
        };
        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", """
            root = true
            [*.cs]
            stylesharp.SST2338.report_value_type_payloads = true

            """));
        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.Preview));
        });

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies coexisting required metadata and nonnullable collections are not alternatives.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task RequiredMetadataIsCleanAsync() => RunAsync(Marker + """
        public enum OperationType { Create, Update }
        public sealed record Operation
        {
            public required OperationType Type { get; init; }
            public required string? Identity { get; init; }
            public required byte[] Payload { get; init; }
            public string? Version { get; init; }
            public System.Collections.Generic.IReadOnlyDictionary<string, string> Metadata { get; init; }
                = new System.Collections.Generic.Dictionary<string, string>();
        }
        """);

    /// <summary>Verifies storage and computed projections do not inflate the optional payload count.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ComputedProjectionIsCleanAsync() => RunAsync(Marker + """
        public enum PayloadKind { Text, Bytes }
        public sealed class Payload
        {
            private readonly byte[] _bytes = new byte[0];
            public PayloadKind Kind { get; init; }
            public string? Text { get; init; }
            public byte[]? Bytes => _bytes;
            public object? Value { get { return Text; } }
        }
        """);

    /// <summary>Verifies constructor-assigned readonly and auto-property alternatives remain reportable.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReadonlyAlternativesReportedAsync() => RunAsync(Marker + """
        public enum PayloadKind { Text, Bytes }
        public sealed class {|SST2338:Payload|}
        {
            public PayloadKind Kind { get; }
            public readonly string? Text;
            public byte[]? Bytes { get; }
            public Payload(string text) { Kind = PayloadKind.Text; Text = text; }
            public Payload(byte[] bytes) { Kind = PayloadKind.Bytes; Bytes = bytes; }
        }
        """);

    /// <summary>Verifies nullable-oblivious DTOs require evidence of exclusive alternatives.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ObliviousCoexistingPayloadsAreCleanAsync() => RunAsync(Marker + """
        #nullable disable
        public enum PayloadKind { Text, Bytes }
        public sealed class Payload
        {
            public PayloadKind Kind { get; set; }
            public string Text { get; set; }
            public byte[] Bytes { get; set; }
        }
        """);

    /// <summary>Verifies CRDT state and mutable input payloads can coexist.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CollectionStateAndInputAlternativesAsync() => RunAsync(Marker + """
        public enum StateKind { Counter, Set, Register }
        public enum InputKind { Mutation, State }
        public sealed record State
        {
            private readonly byte[] _bytes = new byte[0];
            public required StateKind Kind { get; init; }
            public System.Collections.Generic.IReadOnlyDictionary<string, long> Components
            {
                get;
                init => field = value;
            } = new System.Collections.Generic.Dictionary<string, long>();
            public System.Collections.Generic.IReadOnlyList<string> Elements { get; init; } = new string[0];
            public System.Collections.Generic.IReadOnlyList<string> RemovedElements { get; init; } = new string[0];
            public System.ReadOnlyMemory<byte> Bytes { get => _bytes; init => _bytes = value.ToArray(); }
            public object? Stamp { get; init; }
            public object Value => Components;
        }
        public sealed record Mutation
        {
            private readonly byte[] _bytes = new byte[0];
            public required StateKind Kind { get; init; }
            public string? Actor { get; init; }
            public System.Collections.Generic.IReadOnlyList<string> Dots { get; init; } = new string[0];
            public byte[] Bytes { get => _bytes; init => _bytes = value; }
        }
        public sealed record Input
        {
            public required InputKind Kind { get; init; }
            public Mutation? Mutation { get; init; }
            public State? State { get; init; }
        }
        """);

    /// <summary>Verifies duplicate reference types do not form two alternatives.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DuplicateTypesAreCleanAsync() => RunAsync(Marker + """
        public enum PayloadKind { First, Second }
        public sealed class Payload
        {
            public PayloadKind Kind { get; init; }
            public string? First { get; init; }
            public string? Second { get; init; }
        }
        """);

    /// <summary>Verifies the rule cannot suggest C# 15 syntax in an earlier language.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    public async Task EarlierLanguageIsCleanAsync()
    {
        const string Source = Marker + """
        public enum PayloadKind { Text, Bytes }
        public sealed class Payload
        {
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
                public Payload(string text) { Kind = PayloadKind.Text; Text = text; }
                public Payload(byte[] bytes) { Kind = PayloadKind.Bytes; Bytes = bytes; }
        }
        """;
        await RunAsync(Source, LanguageVersion.CSharp12);
    }

    /// <summary>Verifies a WPF-style control can keep content and presentation state together.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task WpfCompositeIsCleanAsync() => RunAsync(Marker + """
        public enum HeaderType { Text, Custom }
        public sealed class ContentPresenter
        {
            public HeaderType HeaderType { get; set; }
            public object? Content { get; set; }
            public string? Header { get; set; }
            public System.Action? Loaded { get; set; }
            public object? Template { get; set; }
        }
        """);

    /// <summary>Verifies navigation state and its services are coexisting data.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NavigationCompositeIsCleanAsync() => RunAsync(Marker + """
        public enum NavigationType { Forward, Back }
        public sealed class NavigationState
        {
            public NavigationType Type { get; }
            public object? ViewModel { get; }
            public System.Uri? Route { get; }
            public string? Contract { get; }
            public NavigationState(object? viewModel, System.Uri? route, string? contract)
            {
                Type = NavigationType.Forward;
                ViewModel = viewModel;
                Route = route;
                Contract = contract;
            }
        }
        """);

    /// <summary>Verifies assigning both payloads does not establish exclusive alternatives.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CoexistingConstructorPayloadsAreCleanAsync() => RunAsync(Marker + """
        public enum PayloadKind { Text, Bytes }
        public sealed class Payload
        {
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
            public Payload(string text, byte[] bytes) { Kind = PayloadKind.Text; Text = text; Bytes = bytes; }
            public Payload(byte[] bytes, string text) { Kind = PayloadKind.Bytes; Text = text; Bytes = bytes; }
        }
        """);

    /// <summary>Verifies enum aliases cannot establish distinct cases.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task AliasedTagsAreCleanAsync() => RunAsync(Marker + """
        public enum PayloadKind { Text = 0, Bytes = 0 }
        public sealed class Payload
        {
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
            public Payload(string text) { Kind = PayloadKind.Text; Text = text; }
            public Payload(byte[] bytes) { Kind = PayloadKind.Bytes; Bytes = bytes; }
        }
        """);

    /// <summary>Verifies assignments to another instance do not establish this instance's alternatives.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task OtherReceiverIsCleanAsync() => RunAsync(Marker + """
        public enum PayloadKind { Text, Bytes }
        public sealed class Payload
        {
            public PayloadKind Kind { get; private set; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
            public Payload(Payload other, string text) { other.Kind = PayloadKind.Text; Text = text; }
            public Payload(Payload other, byte[] bytes) { other.Kind = PayloadKind.Bytes; Bytes = bytes; }
        }
        """);

    /// <summary>Runs the analyzer verifier at the requested language version.</summary>
    /// <param name="source">The source code, including diagnostic markup, to analyze.</param>
    /// <param name="languageVersion">The language version to parse with.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, LanguageVersion languageVersion = LanguageVersion.Preview)
    {
        var test = new VerifyUnion.Test { TestCode = source };

        test.SolutionTransforms.Add((solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(languageVersion));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
