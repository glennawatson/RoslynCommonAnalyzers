// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Composition.Hosting;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Editing;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;
using VerifyConstructors = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.ExceptionConstructorAnalyzer,
    StyleSharp.Analyzers.Sst1488ExceptionStandardConstructorsCodeFixProvider>;
using VerifySerialization = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.ExceptionConstructorAnalyzer,
    StyleSharp.Analyzers.Sst1489ObsoleteSerializationMemberCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>
/// Unit tests for SST1488 (exception types should declare the standard constructors) and SST1489
/// (exception types should not carry formatter-based serialization members).
/// </summary>
public class ExceptionConstructorAnalyzerUnitTest
{
    /// <summary>The document name used when exercising the code-fix provider directly.</summary>
    private const string TestDocumentName = "Test.cs";

    /// <summary>The three constructors every exception is expected to declare.</summary>
    private const string StandardConstructors = """
                                                    /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                                    public WidgetException()
                                                    {
                                                    }

                                                    /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                                    /// <param name="message">The message that describes the error.</param>
                                                    public WidgetException(string message)
                                                        : base(message)
                                                    {
                                                    }

                                                    /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                                    /// <param name="innerException">The exception that is the cause of this exception.</param>
                                                    /// <param name="message">The message that describes the error.</param>
                                                    public WidgetException(string message, System.Exception innerException)
                                                        : base(message, innerException)
                                                    {
                                                    }
                                                """;

    /// <summary>Verifies an exception declaring all three constructors is clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExceptionWithAllConstructorsIsCleanAsync() =>
        VerifyAsync($$"""
            public class WidgetException : System.Exception
            {
            {{StandardConstructors}}
            }
            """);

    /// <summary>Verifies an exception with no constructors at all is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExceptionWithNoConstructorsIsReportedAsync() =>
        VerifyAsync("""
            public class {|SST1488:WidgetException|} : System.Exception
            {
            }
            """);

    /// <summary>
    /// Verifies an exception with a primary constructor, in this or another partial declaration, is still reported
    /// but gets no code fix: every added constructor would have to chain to the primary one.
    /// </summary>
    /// <param name="source">The exception declarations.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("public class {|SST1488:WidgetException|}(int code) : System.Exception\n{\n    public int Code { get; } = code;\n}\n")]
    [Arguments("public partial class {|SST1488:WidgetException|}(int code) : System.Exception\n{\n    public int Code { get; } = code;\n}\n\npublic partial class WidgetException\n{\n}\n")]
    public Task PrimaryConstructorExceptionIsReportedWithoutFixAsync(string source) =>
        VerifyAsync(source, source);

    /// <summary>Verifies an exception that cannot wrap a cause is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExceptionWithoutInnerExceptionConstructorIsReportedAsync() =>
        VerifyAsync("""
            public class {|SST1488:WidgetException|} : System.Exception
            {
                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                public WidgetException()
                {
                }

                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                /// <param name="message">The message that describes the error.</param>
                public WidgetException(string message)
                    : base(message)
                {
                }
            }
            """);

    /// <summary>Verifies a type deriving from a custom exception is measured on its own constructors.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>A derived type does not inherit its base's constructors, so it must declare its own.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DerivedExceptionDoesNotInheritConstructorsAsync() =>
        VerifyAsync($$"""
            public class WidgetException : System.Exception
            {
            {{StandardConstructors}}
            }

            public class {|SST1488:GadgetException|} : WidgetException
            {
            }
            """);

    /// <summary>Verifies a non-exception type is never measured.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonExceptionTypeIsCleanAsync() =>
        VerifyAsync("""
            public class Widget
            {
            }
            """);

    /// <summary>Verifies an abstract exception may declare its constructors as protected.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AbstractExceptionWithProtectedConstructorsIsCleanAsync() =>
        VerifyAsync("""
            public abstract class WidgetException : System.Exception
            {
                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                protected WidgetException()
                {
                }

                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                /// <param name="message">The message that describes the error.</param>
                protected WidgetException(string message)
                    : base(message)
                {
                }

                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                /// <param name="innerException">The exception that is the cause of this exception.</param>
                /// <param name="message">The message that describes the error.</param>
                protected WidgetException(string message, System.Exception innerException)
                    : base(message, innerException)
                {
                }
            }
            """);

    /// <summary>Verifies a concrete exception whose constructors are private cannot be constructed and is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConcreteExceptionWithPrivateConstructorsIsReportedAsync() =>
        VerifyAsync("""
            public class {|SST1488:WidgetException|} : System.Exception
            {
                private WidgetException(string message)
                    : base(message)
                {
                }
            }
            """);

    /// <summary>Verifies the constructors are matched by parameter type, not by parameter name.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConstructorsAreMatchedByTypeNotNameAsync() =>
        VerifyAsync("""
            public class WidgetException : System.Exception
            {
                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                public WidgetException()
                {
                }

                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                /// <param name="reason">The message that describes the error.</param>
                public WidgetException(string reason)
                    : base(reason)
                {
                }

                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                /// <param name="cause">The exception that is the cause of this exception.</param>
                /// <param name="reason">The message that describes the error.</param>
                public WidgetException(string reason, System.Exception cause)
                    : base(reason, cause)
                {
                }
            }
            """);

    /// <summary>Verifies the parameterless constructor can be waived by configuration.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ParameterlessConstructorCanBeWaivedAsync() =>
        VerifyWithConfigAsync(
            """
            public class WidgetException : System.Exception
            {
                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                /// <param name="message">The message that describes the error.</param>
                public WidgetException(string message)
                    : base(message)
                {
                }

                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                /// <param name="innerException">The exception that is the cause of this exception.</param>
                /// <param name="message">The message that describes the error.</param>
                public WidgetException(string message, System.Exception innerException)
                    : base(message, innerException)
                {
                }
            }
            """,
            "stylesharp.SST1488.require_parameterless = false");

    /// <summary>Verifies a non-public exception can be excluded by configuration.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonPublicExceptionCanBeExcludedAsync() =>
        VerifyWithConfigAsync(
            """
            internal class WidgetException : System.Exception
            {
            }
            """,
            "stylesharp.SST1488.include_non_public_types = false");

    /// <summary>Verifies a non-public exception is measured by default.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonPublicExceptionIsMeasuredByDefaultAsync() =>
        VerifyAsync("""
            internal class {|SST1488:WidgetException|} : System.Exception
            {
            }
            """);

    /// <summary>Verifies the fix adds every missing constructor, documented, forwarding to the base.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task FixAddsTheMissingConstructorsAsync()
    {
        const string Source = """
                              public class {|SST1488:WidgetException|} : System.Exception
                              {
                              }
                              """;
        const string FixedSource = """
                                   public class WidgetException : System.Exception
                                   {
                                       /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                       public WidgetException()
                                       {
                                       }

                                       /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                       /// <param name="message">The message that describes the error.</param>
                                       public WidgetException(string message)
                                           : base(message)
                                       {
                                       }

                                       /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                       /// <param name="message">The message that describes the error.</param>
                                       /// <param name="innerException">The exception that is the cause of this exception.</param>
                                       public WidgetException(string message, System.Exception innerException)
                                           : base(message, innerException)
                                       {
                                       }
                                   }
                                   """;
        await VerifyAsync(Source, FixedSource);
    }

    /// <summary>Verifies the fix declares protected constructors on an abstract exception.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task FixDeclaresProtectedConstructorsOnAnAbstractExceptionAsync()
    {
        const string Source = """
                              public abstract class {|SST1488:WidgetException|} : System.Exception
                              {
                              }
                              """;
        const string FixedSource = """
                                   public abstract class WidgetException : System.Exception
                                   {
                                       /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                       protected WidgetException()
                                       {
                                       }

                                       /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                       /// <param name="message">The message that describes the error.</param>
                                       protected WidgetException(string message)
                                           : base(message)
                                       {
                                       }

                                       /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                       /// <param name="message">The message that describes the error.</param>
                                       /// <param name="innerException">The exception that is the cause of this exception.</param>
                                       protected WidgetException(string message, System.Exception innerException)
                                           : base(message, innerException)
                                       {
                                       }
                                   }
                                   """;
        await VerifyAsync(Source, FixedSource);
    }

    /// <summary>Verifies the serialization constructor is reported on a framework that has obsoleted it.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task SerializationConstructorIsReportedOnAModernTargetAsync()
    {
        const string Source = """
                              using System.Runtime.Serialization;

                              public class WidgetException : System.Exception
                              {
                                  /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                  public WidgetException()
                                  {
                                  }

                                  /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                  /// <param name="message">The message that describes the error.</param>
                                  public WidgetException(string message)
                                      : base(message)
                                  {
                                  }

                                  /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                  /// <param name="innerException">The exception that is the cause of this exception.</param>
                                  /// <param name="message">The message that describes the error.</param>
                                  public WidgetException(string message, System.Exception innerException)
                                      : base(message, innerException)
                                  {
                                  }

                                  /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                  /// <param name="context">The streaming context.</param>
                                  /// <param name="info">The serialization payload.</param>
                                  protected {|SST1489:WidgetException|}(SerializationInfo info, StreamingContext context)
                                  {
                                  }
                              }
                              """;
        await VerifySerializationAsync(Source, ReferenceAssemblies.Net.Net80);
    }

    /// <summary>
    /// Verifies the serialization members are NOT reported on a framework that has not obsoleted them.
    /// This is the gate that keeps the rule off .NET Framework and netstandard2.0, where removing the
    /// members would break real serialization.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task SerializationConstructorIsCleanOnAFrameworkThatStillUsesItAsync()
    {
        const string Source = """
                              using System.Runtime.Serialization;

                              public class WidgetException : System.Exception
                              {
                                  /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                  public WidgetException()
                                  {
                                  }

                                  /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                  /// <param name="message">The message that describes the error.</param>
                                  public WidgetException(string message)
                                      : base(message)
                                  {
                                  }

                                  /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                  /// <param name="innerException">The exception that is the cause of this exception.</param>
                                  /// <param name="message">The message that describes the error.</param>
                                  public WidgetException(string message, System.Exception innerException)
                                      : base(message, innerException)
                                  {
                                  }

                                  /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                                  /// <param name="context">The streaming context.</param>
                                  /// <param name="info">The serialization payload.</param>
                                  protected WidgetException(SerializationInfo info, StreamingContext context)
                                      : base(info, context)
                                  {
                                  }
                              }
                              """;
        await VerifySerializationAsync(Source, ReferenceAssemblies.NetStandard.NetStandard20);
    }

    /// <summary>Verifies an exception whose base offers nothing to chain to is not reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// A derived type cannot conjure a base it does not have. <c>ApiException</c> is reported because its
    /// own base is <see cref="Exception"/>, which offers the standard constructors to chain to. The fixture
    /// beneath it is not: <c>ApiException</c> takes only a status code and a request, so there is no
    /// <c>: base(message)</c> to write and the standard constructors cannot be declared at all.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExceptionWhoseBaseHasNoChainableConstructorIsNotReportedAsync() =>
        VerifyAsync(
            """
            using System;

            public class {|SST1488:ApiException|} : Exception
            {
                public ApiException(int statusCode, Uri uri) => StatusCode = statusCode;

                public int StatusCode { get; }
            }

            public class FixtureException : ApiException
            {
                public FixtureException(int statusCode, Uri uri)
                    : base(statusCode, uri)
                {
                }
            }
            """);

    /// <summary>Verifies malformed diagnostic properties and stale locations produce neither an action nor batch edits.</summary>
    /// <param name="value">The serialized constructor flags, or null to omit the property.</param>
    /// <param name="targetClass">Whether the diagnostic still selects a class declaration.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, true)]
    [Arguments("invalid", true)]
    [Arguments("2147483648", true)]
    [Arguments("0", true)]
    [Arguments("7", false)]
    public async Task InvalidConstructorDiagnosticHasNoFixAsync(string? value, bool targetClass)
    {
        const string Source = "class WidgetException : System.Exception { int Value => 0; }";
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject(nameof(Test), LanguageNames.CSharp).AddDocument(TestDocumentName, Source);
        var root = (await document.GetSyntaxRootAsync())!;
        var declaration = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
        var location = targetClass ? declaration.Identifier.GetLocation() : declaration.Members[0].GetLocation();
        var properties = ImmutableDictionary<string, string?>.Empty;
        if (value is not null)
        {
            properties = properties.Add(ExceptionConstructorAnalyzer.MissingConstructorsKey, value);
        }

        var diagnostic = Diagnostic.Create(MaintainabilityRules.ExceptionStandardConstructors, location, properties);
        using var container = new ContainerConfiguration().WithPart<Sst1488ExceptionStandardConstructorsCodeFixProvider>().CreateContainer();
        var provider = container.GetExport<CodeFixProvider>();
        var actions = new List<CodeAction>();
        await provider.RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions).IsEmpty();
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<Sst1488ExceptionStandardConstructorsCodeFixProvider>(editor, diagnostic, CancellationToken.None);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(Source);
    }

    /// <summary>Verifies each missing constructor is inserted after existing constructors and before later members.</summary>
    /// <param name="missing">The constructor flag selected by the diagnostic.</param>
    /// <param name="parameterCount">The expected number of parameters on the new constructor.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("1", 0)]
    [Arguments("2", 1)]
    [Arguments("4", 2)]
    public async Task SelectedConstructorPreservesExistingMembersAsync(string missing, int parameterCount)
    {
        const int ExpectedConstructorCount = 2;
        const string Source = """
            class WidgetException : System.Exception
            {
                public WidgetException(int value) { Value = value; }
                public int Value { get; }
            }
            """;
        using var workspace = new AdhocWorkspace();
        var project = workspace.AddProject(nameof(Test), LanguageNames.CSharp).WithMetadataReferences(RuntimeMetadataReferences.Platform);
        var document = project.AddDocument(TestDocumentName, Source);
        var root = (await document.GetSyntaxRootAsync())!;
        var declaration = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
        var properties = ImmutableDictionary<string, string?>.Empty.Add(ExceptionConstructorAnalyzer.MissingConstructorsKey, missing);
        var diagnostic = Diagnostic.Create(MaintainabilityRules.ExceptionStandardConstructors, declaration.Identifier.GetLocation(), properties);
        using var container = new ContainerConfiguration().WithPart<Sst1488ExceptionStandardConstructorsCodeFixProvider>().CreateContainer();
        var provider = container.GetExport<CodeFixProvider>();
        var actions = new List<CodeAction>();
        await provider.RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions.Count).IsEqualTo(1);
        var operations = await actions[0].GetOperationsAsync(CancellationToken.None);
        var changedDocument = operations.OfType<ApplyChangesOperation>().Single().ChangedSolution.GetDocument(document.Id)!;
        var changedRoot = (await changedDocument.GetSyntaxRootAsync())!;
        var changedClass = changedRoot.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
        var constructors = changedClass.Members.OfType<ConstructorDeclarationSyntax>().ToArray();
        await Assert.That(constructors.Length).IsEqualTo(ExpectedConstructorCount);
        await Assert.That(constructors[0].ParameterList.Parameters[0].Type!.ToString()).IsEqualTo("int");
        await Assert.That(constructors[1].ParameterList.Parameters.Count).IsEqualTo(parameterCount);
        await Assert.That(constructors[1].Initializer?.ArgumentList.Arguments.Count ?? 0).IsEqualTo(parameterCount);
        await Assert.That(constructors[1].GetLeadingTrivia().ToFullString()).Contains("<summary>");
        await Assert.That(changedClass.Members.Last()).IsTypeOf<PropertyDeclarationSyntax>();
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<Sst1488ExceptionStandardConstructorsCodeFixProvider>(editor, diagnostic, CancellationToken.None);
        await Assert.That(editor.GetChangedRoot().NormalizeWhitespace().ToFullString()).IsEqualTo(changedRoot.NormalizeWhitespace().ToFullString());
    }

    /// <summary>Verifies a preceding batch edit that replaces the class leaves no constructor target.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BatchEditSkipsAReplacedClassAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject(nameof(Test), LanguageNames.CSharp).AddDocument(TestDocumentName, "class WidgetException { }");
        var root = (await document.GetSyntaxRootAsync())!;
        var declaration = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
        var properties = ImmutableDictionary<string, string?>.Empty.Add(ExceptionConstructorAnalyzer.MissingConstructorsKey, "7");
        var diagnostic = Diagnostic.Create(MaintainabilityRules.ExceptionStandardConstructors, declaration.Identifier.GetLocation(), properties);
        var editor = await DocumentEditor.CreateAsync(document);
        var replacement = Microsoft.CodeAnalysis.CSharp.SyntaxFactory.StructDeclaration("Replacement");
        editor.ReplaceNode(declaration, (current, _) => current.CopyAnnotationsTo(replacement));
        using var container = new ContainerConfiguration().WithPart<Sst1488ExceptionStandardConstructorsCodeFixProvider>().CreateContainer();
        BatchEditRegistration.Register<Sst1488ExceptionStandardConstructorsCodeFixProvider>(editor, diagnostic, CancellationToken.None);
        var changed = editor.GetChangedRoot().DescendantNodes().OfType<StructDeclarationSyntax>().Single();
        await Assert.That(changed.Identifier.ValueText).IsEqualTo("Replacement");
        await Assert.That(changed.Members).IsEmpty();
    }

    /// <summary>Verifies the current CRLF separator inserted before a property, including in an LF document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FixSeparatesNewConstructorsFromFollowingPropertyAsync()
    {
        const string Source = """
            public class {|SST1488:WidgetException|} : System.Exception
            {
                public int Value => 1;
            }
            """;
        const string FixedSource = $$"""
            public class WidgetException : System.Exception
            {
                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                public WidgetException()
                {
                }

                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                /// <param name="message">The message that describes the error.</param>
                public WidgetException(string message)
                    : base(message)
                {
                }

                /// <summary>Initializes a new instance of the <see cref="WidgetException"/> class.</summary>
                /// <param name="message">The message that describes the error.</param>
                /// <param name="innerException">The exception that is the cause of this exception.</param>
                public WidgetException(string message, System.Exception innerException)
                    : base(message, innerException)
                {
                }
            {{"\r"}}
                public int Value => 1;
            }
            """;
        await VerifyAsync(Source, FixedSource);
    }

    /// <summary>Runs an analyzer-and-fix verification against a modern target.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <param name="fixedSource">The expected fixed source, when the fix is exercised.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task VerifyAsync(string source, string? fixedSource = null)
    {
        var test = new VerifyConstructors.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = source, };

        if (fixedSource is not null)
        {
            test.FixedCode = fixedSource;
        }

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs an analyzer verification with one editorconfig setting applied.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <param name="setting">The editorconfig line to apply.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task VerifyWithConfigAsync(string source, string setting)
    {
        var test = new VerifyConstructors.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = source, };

        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", $"""
            root = true

            [*.cs]
            {setting}
            """));

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs the SST1489 verification against a chosen target framework.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <param name="referenceAssemblies">The framework whose obsoletion state decides the outcome.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task VerifySerializationAsync(string source, ReferenceAssemblies referenceAssemblies)
    {
        var test = new VerifySerialization.Test { ReferenceAssemblies = referenceAssemblies, TestCode = source, };

        await test.RunAsync(CancellationToken.None);
    }
}
