// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeSystemPrompt = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1601NonConstantSystemPromptAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the gating and argument lookup of <see cref="Ses1601NonConstantSystemPromptAnalyzer"/>.</summary>
public class Ses1601NonConstantSystemPromptAnalyzerCoverageTests
{
    /// <summary>Semantic Kernel stubs that include the author role.</summary>
    private const string FullStubs = """

                                     namespace Microsoft.SemanticKernel.ChatCompletion
                                     {
                                         public readonly struct AuthorRole
                                         {
                                             public static AuthorRole System => default;

                                             public static AuthorRole User => default;
                                         }

                                         public class ChatHistory
                                         {
                                             public void AddSystemMessage(string content)
                                             {
                                             }

                                             public void AddMessage(AuthorRole authorRole, string content)
                                             {
                                             }
                                         }
                                     }
                                     """;

    /// <summary>Semantic Kernel stubs that omit the author role.</summary>
    private const string HistoryOnlyStubs = """

                                            namespace Microsoft.SemanticKernel.ChatCompletion
                                            {
                                                public class ChatHistory
                                                {
                                                    public void AddSystemMessage(string content)
                                                    {
                                                    }
                                                }
                                            }
                                            """;

    /// <summary>Verifies a system message added with reordered named arguments is reported on its content.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NamedArgumentsInReverseOrderAreReportedAsync() =>
        RunAsync(
            """
            using Microsoft.SemanticKernel.ChatCompletion;

            public class C
            {
                public void M(ChatHistory history, string userData) => history.AddMessage(content: {|SES1601:userData|}, authorRole: AuthorRole.System);
            }
            """ + FullStubs);

    /// <summary>Verifies a non-system role with non-constant content is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonSystemRoleIsSilentAsync() =>
        RunAsync(
            """
            using Microsoft.SemanticKernel.ChatCompletion;

            public class C
            {
                public void M(ChatHistory history, string userData) => history.AddMessage(AuthorRole.User, userData);
            }
            """ + FullStubs);

    /// <summary>Verifies a system role taken from a variable rather than the System member is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RoleFromVariableIsSilentAsync() =>
        RunAsync(
            """
            using Microsoft.SemanticKernel.ChatCompletion;

            public class C
            {
                public void M(ChatHistory history, AuthorRole role, string userData) => history.AddMessage(role, userData);
            }
            """ + FullStubs);

    /// <summary>Verifies a chat history with no author role type available is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ChatHistoryWithoutAuthorRoleIsSilentAsync() =>
        RunAsync(
            """
            using Microsoft.SemanticKernel.ChatCompletion;

            public class C
            {
                public void M(ChatHistory history, string userData) => history.AddSystemMessage(userData);
            }
            """ + HistoryOnlyStubs);

    /// <summary>Runs an analyzer-only verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The complete source to analyse.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new AnalyzeSystemPrompt.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
