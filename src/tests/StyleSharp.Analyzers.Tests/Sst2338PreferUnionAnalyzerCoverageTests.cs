// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;

using VerifyUnion = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2338PreferUnionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2338 discriminator name check and rejected union shapes.</summary>
public class Sst2338PreferUnionAnalyzerCoverageTests
{
    /// <summary>A stand-in union marker, so the rule sees a runtime that supports unions.</summary>
    private const string Marker = """
        #nullable enable
        namespace System.Runtime.CompilerServices { public interface IUnion { } }

        """;

    /// <summary>Valid C# types rejected by the union shape checks.</summary>
    private const string RejectedValidShapesSource = """
        public enum PayloadKind { Text, Bytes }
        public enum OtherEnum { One }

        public static partial class StaticCandidate
        {
            public static int A;
            public static int B;
            public static int C;
        }

        public abstract class AbstractCandidate
        {
            protected AbstractCandidate(string a) { Kind = PayloadKind.Text; Text = a; }
            protected AbstractCandidate(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class FieldInitializerRejected
        {
            private readonly string? _text = null;
            public FieldInitializerRejected(string a) { Kind = PayloadKind.Text; _text = a; }
            public FieldInitializerRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class PropertyInitializerRejected
        {
            public PropertyInitializerRejected(string a) { Kind = PayloadKind.Text; Text = a; }
            public PropertyInitializerRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public string? Text { get; } = null;
            public byte[]? Bytes { get; }
        }

        public sealed class FirstStatementNotAssignment
        {
            public FirstStatementNotAssignment(string a) { return; Text = a; }
            public FirstStatementNotAssignment(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class SecondStatementCompoundAssignment
        {
            private int _count;
            public SecondStatementCompoundAssignment(string a) { Kind = PayloadKind.Text; _count += 1; }
            public SecondStatementCompoundAssignment(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class OtherInstanceAssignment
        {
            public OtherInstanceAssignment(OtherInstanceAssignment other, string a) { other.Touch = 1; Text = a; }
            public OtherInstanceAssignment(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public int Touch;
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class LiteralPayloadValueRejected
        {
            public LiteralPayloadValueRejected(string a) { Kind = PayloadKind.Text; Text = "const"; }
            public LiteralPayloadValueRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class NonEnumTagTargetRejected
        {
            public NonEnumTagTargetRejected(string a, byte[] b) { Text = a; Bytes = b; }
            public NonEnumTagTargetRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class NonConstantEnumTagRejected
        {
            public NonConstantEnumTagRejected(PayloadKind dynamicKind, string a) { Kind = dynamicKind; Text = a; }
            public NonConstantEnumTagRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class NonDiscriminatorEnumTargetRejected
        {
            public NonDiscriminatorEnumTargetRejected(string a) { Style = OtherEnum.One; Text = a; }
            public NonDiscriminatorEnumTargetRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public OtherEnum Style { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class RequiredPropertyPayloadRejected
        {
            public RequiredPropertyPayloadRejected(string a) { Kind = PayloadKind.Text; Text = a; }
            public RequiredPropertyPayloadRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public required string? Text { get; init; }
            public byte[]? Bytes { get; }
        }

        public sealed class NonNullableStructPayloadRejected
        {
            private readonly int _num;
            public NonNullableStructPayloadRejected(int a) { Kind = PayloadKind.Text; _num = a; }
            public NonNullableStructPayloadRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class StaticSourcePayloadRejected
        {
            private static readonly string? DefaultText = null;
            public StaticSourcePayloadRejected(string a) { Kind = PayloadKind.Text; Text = DefaultText; }
            public StaticSourcePayloadRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }
        """;

    /// <summary>Error-recovery C# types rejected by the union shape checks.</summary>
    private const string ErrorRecoveryShapesSource = """
        public enum PayloadKind { Text, Bytes }
        public enum WrongEnum { One }

        public class BaseHost
        {
            public PayloadKind Kind;
            public string? BaseText;
        }

        public sealed class RequiredFieldPayloadRejected
        {
            public readonly required string? Text;
            public RequiredFieldPayloadRejected(string a) { Kind = PayloadKind.Text; Text = a; }
            public RequiredFieldPayloadRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class InheritedTagRejected : BaseHost
        {
            public InheritedTagRejected(string a) { Kind = PayloadKind.Text; Text = a; }
            public InheritedTagRejected(byte[] b) { OwnKind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind OwnKind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class InheritedPayloadRejected : BaseHost
        {
            public InheritedPayloadRejected(string a) { OwnKind = PayloadKind.Text; BaseText = a; }
            public InheritedPayloadRejected(byte[] b) { OwnKind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind OwnKind { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class WrongEnumConstantRejected
        {
            public WrongEnumConstantRejected(string a) { Kind = WrongEnum.One; Text = a; }
            public WrongEnumConstantRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class ComputedPropertyTargetRejected
        {
            public ComputedPropertyTargetRejected(string a) { Kind = PayloadKind.Text; Computed = a; }
            public ComputedPropertyTargetRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public string? Computed => null;
            public byte[]? Bytes { get; }
        }

        public sealed class CustomGetterPropertyTargetRejected
        {
            public CustomGetterPropertyTargetRejected(string a) { Kind = PayloadKind.Text; CustomGetter = a; }
            public CustomGetterPropertyTargetRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public string? CustomGetter { get { return null; } }
            public byte[]? Bytes { get; }
        }

        public sealed class EventTargetRejected
        {
            public event System.Action? Fired;
            public EventTargetRejected(System.Action a) { Fired = a; Kind = PayloadKind.Text; }
            public EventTargetRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class {|SST2338:OptionalPropertyShapesChecked|}
        {
            public OptionalPropertyShapesChecked(string a) { Kind = PayloadKind.Text; Text = a; }
            public OptionalPropertyShapesChecked(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
            public required int? RequiredOption { get; }
            public int? ComputedOption => null;
            public int? CustomGetterOption { get { return null; } }
        }

        public sealed class UnresolvedTargetRejected
        {
            public UnresolvedTargetRejected(string a) { UnknownTarget = a; Kind = PayloadKind.Text; }
            public UnresolvedTargetRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
            public PayloadKind Kind { get; }
            public byte[]? Bytes { get; }
        }

        public sealed class Outer(string? outerParam)
        {
            public string? Hold => outerParam;

            public sealed class NestedOuterParamRejected
            {
                public NestedOuterParamRejected(int unused) { Kind = PayloadKind.Text; Text = outerParam; }
                public NestedOuterParamRejected(byte[] b) { Kind = PayloadKind.Bytes; Bytes = b; }
                public PayloadKind Kind { get; }
                public string? Text { get; }
                public byte[]? Bytes { get; }
            }
        }
        """;

    /// <summary>Checks an enum member whose name is not a discriminator word is skipped while a real tag is still found.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EnumMemberWithOrdinaryNameIsNotADiscriminatorAsync() =>
        RunAsync(Marker + """
            public enum PayloadKind { Text, Bytes }
            public enum Appearance { Plain, Fancy }

            public sealed class {|SST2338:Payload|}
            {
                public Payload(string text) { Kind = PayloadKind.Text; Text = text; }
                public Payload(byte[] bytes) { Kind = PayloadKind.Bytes; Bytes = bytes; }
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
                public Payload(string text) { Kind = PayloadKind.Text; Text = text; }
                public Payload(byte[] bytes) { Kind = PayloadKind.Bytes; Bytes = bytes; }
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
                public Payload(string text) { Kind = PayloadKind.Text; Text = text; }
                public PayloadKind Kind { get; }
                public string? Text { get; }
                public byte[]? Bytes { get; }
            }

            public sealed partial class Payload
            {
                public Payload(byte[] bytes) { this.Bytes = bytes; this.Kind = PayloadKind.Bytes; }
            }
            """);

    /// <summary>Checks partial declarations across separate files are analyzed once on the primary part.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task MultiFilePartialIsReportedOnceAsync()
    {
        const string FirstPart = """
            #nullable enable
            public sealed partial class {|SST2338:Payload|}
            {
                public Payload(string text) { Kind = PayloadKind.Text; Text = text; }
                public Payload(byte[] bytes) { Kind = PayloadKind.Bytes; Bytes = bytes; }
                public int Marker => 0;
            }
            """;
        const string SecondPart = """
            #nullable enable
            public sealed partial class Payload
            {
                public PayloadKind Kind { get; }
                public string? Text { get; }
                public byte[]? Bytes { get; }
            }

            public enum PayloadKind { Text, Bytes }
            namespace System.Runtime.CompilerServices { public interface IUnion { } }
            """;
        var test = new VerifyUnion.Test();
        test.TestState.Sources.Add(FirstPart);
        test.TestState.Sources.Add(SecondPart);
        test.SolutionTransforms.Add(static (solution, projectId) =>
            solution.WithProjectParseOptions(projectId, ((CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!).WithLanguageVersion(LanguageVersion.Preview)));
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Checks valid and error-recovery constructor and member shapes that must not be suggested as unions.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task RejectedUnionShapesAreCleanAsync()
    {
        await RunAsync(Marker + RejectedValidShapesSource);

        var errorRecovery = new VerifyUnion.Test { CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None, TestCode = Marker + ErrorRecoveryShapesSource };
        errorRecovery.SolutionTransforms.Add(static (solution, projectId) =>
            solution.WithProjectParseOptions(projectId, ((CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!).WithLanguageVersion(LanguageVersion.Preview)));
        await errorRecovery.RunAsync(CancellationToken.None);
    }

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
