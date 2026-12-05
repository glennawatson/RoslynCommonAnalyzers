// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;
using AnalyzeUpload = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1305UploadFilenameInPathAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for sink-named calls on unrelated types in <see cref="Ses1305UploadFilenameInPathAnalyzer"/>.</summary>
public class Ses1305UploadFilenameInPathAnalyzerCoverageTests
{
    /// <summary>An inline <c>IFormFile</c> marker so the rule activates against the .NET 9 reference set.</summary>
    private const string FormFileStub = """

        namespace Microsoft.AspNetCore.Http
        {
            public interface IFormFile
            {
                string FileName { get; }
            }
        }
        """;

    /// <summary>Verifies sink-named methods on types other than the file-system types are not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SinkNamedMethodsOnOtherTypesAreNotReportedAsync()
    {
        const string Source =
            """
            using Microsoft.AspNetCore.Http;

            public static class Helper
            {
                public static void Copy(string source, string destination) { }

                public static void Create(string name) { }

                public static void Combine(string name) { }
            }

            public class C
            {
                public void M(IFormFile file)
                {
                    Helper.Copy(file.FileName, "target");
                    Helper.Create(file.FileName);
                    Helper.Combine(file.FileName);
                }
            }
            """;
        var test = new AnalyzeUpload.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = Source + FormFileStub };

        await test.RunAsync(CancellationToken.None);
    }
}
