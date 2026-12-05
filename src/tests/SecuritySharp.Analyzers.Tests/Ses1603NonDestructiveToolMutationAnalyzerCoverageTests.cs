// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeTool = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1603NonDestructiveToolMutationAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the safety-hint and sink matching of <see cref="Ses1603NonDestructiveToolMutationAnalyzer"/>.</summary>
public class Ses1603NonDestructiveToolMutationAnalyzerCoverageTests
{
    /// <summary>The model-tool attribute stub with settable hints.</summary>
    private const string McpStub = """


                                   namespace ModelContextProtocol.Server
                                   {
                                       using System;

                                       [AttributeUsage(AttributeTargets.Method)]
                                       public sealed class McpServerToolAttribute : Attribute
                                       {
                                           public bool ReadOnly { get; set; }

                                           public bool Destructive { get; set; }
                                       }
                                   }
                                   """;

    /// <summary>The Entity Framework stub carrying every bulk-mutation extension name the rule knows.</summary>
    private const string EntityFrameworkStub = """


                                               namespace Microsoft.EntityFrameworkCore
                                               {
                                                   public class DbContext
                                                   {
                                                   }

                                                   public static class BulkExtensions
                                                   {
                                                       public static int ExecuteSqlRawAsync(this DbContext context, string sql) => 0;

                                                       public static int ExecuteSqlInterpolated(this DbContext context, string sql) => 0;

                                                       public static int ExecuteSqlInterpolatedAsync(this DbContext context, string sql) => 0;

                                                       public static int ExecuteDelete(this DbContext context) => 0;

                                                       public static int ExecuteDeleteAsync(this DbContext context) => 0;

                                                       public static int ExecuteUpdate(this DbContext context) => 0;

                                                       public static int ExecuteUpdateAsync(this DbContext context) => 0;
                                                   }
                                               }

                                               namespace Elsewhere
                                               {
                                                   public static class OtherExtensions
                                                   {
                                                       public static int ExecuteDelete(this Microsoft.EntityFrameworkCore.DbContext context) => 0;
                                                   }
                                               }
                                               """;

    /// <summary>Verifies a hint that is a constant but not a promise leaves the tool unchecked.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonLiteralFalseReadOnlyHintIsSilentAsync() =>
        VerifyAsync(
            """
            using System.IO;
            using ModelContextProtocol.Server;

            public class Tools
            {
                [McpServerTool(ReadOnly = default(bool))]
                public void Cleanup(string path) => File.Delete(path);
            }
            """);

    /// <summary>Verifies every Entity Framework bulk-mutation extension is treated as destructive.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EveryBulkMutationExtensionIsReportedAsync() =>
        VerifyAsync(
            """
            using Microsoft.EntityFrameworkCore;
            using ModelContextProtocol.Server;

            public class Tools
            {
                [McpServerTool(ReadOnly = true)]
                public void A(DbContext c) => {|SES1603:c.ExecuteSqlRawAsync("x")|};

                [McpServerTool(ReadOnly = true)]
                public void B(DbContext c) => {|SES1603:c.ExecuteSqlInterpolated("x")|};

                [McpServerTool(ReadOnly = true)]
                public void C(DbContext c) => {|SES1603:c.ExecuteSqlInterpolatedAsync("x")|};

                [McpServerTool(ReadOnly = true)]
                public void D(DbContext c) => {|SES1603:c.ExecuteDelete()|};

                [McpServerTool(ReadOnly = true)]
                public void E(DbContext c) => {|SES1603:c.ExecuteDeleteAsync()|};

                [McpServerTool(ReadOnly = true)]
                public void F(DbContext c) => {|SES1603:c.ExecuteUpdate()|};

                [McpServerTool(ReadOnly = true)]
                public void G(DbContext c) => {|SES1603:c.ExecuteUpdateAsync()|};
            }
            """);

    /// <summary>Verifies same-named extensions outside the Entity Framework namespace are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LookAlikeExtensionsOutsideEntityFrameworkAreSilentAsync() =>
        VerifyAsync(
            """
            using Elsewhere;
            using ModelContextProtocol.Server;

            public class Tools
            {
                [McpServerTool(ReadOnly = true)]
                public void A(Microsoft.EntityFrameworkCore.DbContext c) => c.ExecuteDelete();

                [McpServerTool(ReadOnly = true)]
                public void B(Microsoft.EntityFrameworkCore.DbContext c) => c.ExecuteUpdate();
            }

            public static class GlobalExtensions
            {
                public static int ExecuteUpdate(this Microsoft.EntityFrameworkCore.DbContext context) => 0;
            }
            """);

    /// <summary>Runs an analyzer-only verification with the stubs appended.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeTool.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source + McpStub + EntityFrameworkStub, };

        await test.RunAsync(CancellationToken.None);
    }
}
