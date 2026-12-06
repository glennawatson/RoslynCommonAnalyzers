// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.ExceptionConstructorAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the branches of <see cref="ExceptionConstructorAnalyzer"/> (SST1488 and SST1489).</summary>
public class ExceptionConstructorAnalyzerCoverageTests
{
    /// <summary>The three public constructors every exception is expected to declare.</summary>
    private const string PublicConstructors = """
                                              public WidgetException()
                                              {
                                              }

                                              public WidgetException(string message)
                                                  : base(message)
                                              {
                                              }

                                              public WidgetException(string message, System.Exception innerException)
                                                  : base(message, innerException)
                                              {
                                              }
                                              """;

    /// <summary>Verifies a non-exception base type is ignored.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task ProbeObsoletionReturnsFalseWhenExceptionSymbolIsNullAsync() =>
        await Assert.That(ExceptionConstructorAnalyzer.ProbeObsoletion(null)).IsFalse();

    /// <summary>Verifies a type whose base list names a non-exception base is ignored.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonExceptionBaseTypeIsCleanAsync() =>
        RunAsync("""
            public class Base
            {
            }

            public class Derived : Base
            {
            }
            """);

    /// <summary>Verifies an internal constructor does not serve callers of a publicly visible exception.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InternalConstructorsOnPublicExceptionAreReportedAsync() =>
        RunAsync("""
            public class {|SST1488:WidgetException|} : System.Exception
            {
                internal WidgetException()
                {
                }

                internal WidgetException(string message)
                    : base(message)
                {
                }

                internal WidgetException(string message, System.Exception innerException)
                    : base(message, innerException)
                {
                }
            }
            """);

    /// <summary>Verifies constructors with the wrong second parameter or too many parameters satisfy nothing.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConstructorsWithWrongShapeAreReportedAsync() =>
        RunAsync("""
            public class {|SST1488:WidgetException|} : System.Exception
            {
                public WidgetException(string message, string other)
                    : base(message)
                {
                }

                public WidgetException(string message, int first, int second)
                    : base(message)
                {
                }

                public WidgetException(int code)
                {
                }
            }
            """);

    /// <summary>Verifies an abstract exception with protected constructors is clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AbstractExceptionWithProtectedConstructorsIsCleanAsync() =>
        RunAsync("""
            public abstract class WidgetException : System.Exception
            {
                protected WidgetException()
                {
                }

                protected WidgetException(string message)
                    : base(message)
                {
                }

                protected WidgetException(string message, System.Exception innerException)
                    : base(message, innerException)
                {
                }
            }
            """);

    /// <summary>Verifies an abstract exception with private constructors is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AbstractExceptionWithPrivateConstructorIsReportedAsync() =>
        RunAsync("""
            public abstract class {|SST1488:WidgetException|} : System.Exception
            {
                private WidgetException()
                {
                }
            }
            """);

    /// <summary>Verifies an internal exception type is satisfied by internal constructors.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InternalExceptionWithInternalConstructorsIsCleanAsync() =>
        RunAsync("""
            internal class WidgetException : System.Exception
            {
                internal WidgetException()
                {
                }

                internal WidgetException(string message)
                    : base(message)
                {
                }

                internal WidgetException(string message, System.Exception innerException)
                    : base(message, innerException)
                {
                }
            }
            """);

    /// <summary>Verifies a public type nested in an internal type counts as not externally visible.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PublicExceptionNestedInInternalTypeAcceptsInternalConstructorsAsync() =>
        RunAsync("""
            internal class Outer
            {
                public class WidgetException : System.Exception
                {
                    internal WidgetException()
                    {
                    }

                    internal WidgetException(string message)
                        : base(message)
                    {
                    }

                    internal WidgetException(string message, System.Exception innerException)
                        : base(message, innerException)
                    {
                    }
                }
            }
            """);

    /// <summary>Verifies a protected type nested in a public type is externally visible.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ProtectedNestedExceptionWithInternalConstructorIsReportedAsync() =>
        RunAsync("""
            public class Outer
            {
                protected class {|SST1488:WidgetException|} : System.Exception
                {
                    internal WidgetException()
                    {
                    }
                }
            }
            """);

    /// <summary>Verifies a type that is not externally visible is skipped when non-public types are excluded.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PrivateNestedExceptionIsSkippedWhenNonPublicTypesAreExcludedAsync() =>
        RunAsync(
            """
            public class Outer
            {
                private class WidgetException : System.Exception
                {
                }
            }
            """,
            "stylesharp.SST1488.include_non_public_types = false");

    /// <summary>Verifies a serialization-shaped method that is not the constructor or an override is left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SerializationShapedOrdinaryMethodsAreCleanAsync() =>
        RunAsync($$"""
            using System.Runtime.Serialization;

            public class WidgetException : System.Exception
            {
            {{PublicConstructors}}

                public void Other(SerializationInfo info, StreamingContext context)
                {
                }

                public new void GetObjectData(SerializationInfo info, StreamingContext context)
                {
                }

                public void Unrelated(int value)
                {
                }
            }
            """);

    /// <summary>Verifies an override of the obsolete serialization method is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GetObjectDataOverrideIsReportedAsync() =>
        RunAsync($$"""
            using System.Runtime.Serialization;

            public class WidgetException : System.Exception
            {
            {{PublicConstructors}}

                public override void {|SST1489:GetObjectData|}(SerializationInfo info, StreamingContext context)
                {
                    base.GetObjectData(info, context);
                }
            }
            """);

    /// <summary>Runs the analyzer verifier against a modern framework.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <param name="setting">An optional editorconfig line to apply.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task RunAsync(string source, string? setting = null)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source };

        if (setting is not null)
        {
            test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", $"""
                root = true

                [*.cs]
                {setting}
                """));
        }

        await test.RunAsync(CancellationToken.None);
    }
}
