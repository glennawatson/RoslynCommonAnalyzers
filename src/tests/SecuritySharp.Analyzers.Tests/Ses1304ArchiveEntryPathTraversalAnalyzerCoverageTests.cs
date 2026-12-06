// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynCommon.Analyzers.Tests;
using AnalyzePathTraversal = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1304ArchiveEntryPathTraversalAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the sink and join binding checks of <see cref="Ses1304ArchiveEntryPathTraversalAnalyzer"/>.</summary>
public class Ses1304ArchiveEntryPathTraversalAnalyzerCoverageTests
{
    /// <summary>Look-alike sinks that share the names of the framework file-writing types.</summary>
    private const string LookAlikes = """


                                      namespace Mine
                                      {
                                          public static class Path
                                          {
                                              public static string Combine(string first, string second) => first + second;
                                          }

                                          public static class File
                                          {
                                              public static void WriteAllBytes(string path, byte[] bytes)
                                              {
                                              }
                                          }

                                          public sealed class FileStream
                                          {
                                              public FileStream(string path)
                                              {
                                              }
                                          }

                                          public sealed class Entry
                                          {
                                              public string Name => string.Empty;

                                              public void ExtractToFile(string path, bool overwrite)
                                              {
                                              }
                                          }
                                      }
                                      """;

    /// <summary>Verifies a Combine declared on a user type is not mistaken for Path.Combine.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserCombineIsSilentAsync() =>
        VerifyAsync(
            """
            using System.Formats.Tar;

            public class C
            {
                public void M(TarEntry entry, string destDir, byte[] bytes)
                {
                    System.IO.File.WriteAllBytes(Mine.Path.Combine(destDir, entry.Name), bytes);
                }
            }
            """ + LookAlikes);

    /// <summary>Verifies a user FileStream type is not mistaken for the framework one.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserFileStreamIsSilentAsync() =>
        VerifyAsync(
            """
            using System.Formats.Tar;
            using System.IO;

            public class C
            {
                public void M(TarEntry entry, string destDir)
                {
                    _ = new Mine.FileStream(Path.Combine(destDir, entry.Name));
                }
            }
            """ + LookAlikes);

    /// <summary>Verifies a user File type is not mistaken for the framework one.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserFileIsSilentAsync() =>
        VerifyAsync(
            """
            using System.Formats.Tar;
            using System.IO;

            public class C
            {
                public void M(TarEntry entry, string destDir, byte[] bytes)
                {
                    Mine.File.WriteAllBytes(Path.Combine(destDir, entry.Name), bytes);
                }
            }
            """ + LookAlikes);

    /// <summary>Verifies an ExtractToFile declared on a user type is not mistaken for the Tar one.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserExtractToFileIsSilentAsync() =>
        VerifyAsync(
            """
            using System.Formats.Tar;
            using System.IO;

            public class C
            {
                public void M(TarEntry entry, Mine.Entry other, string destDir)
                {
                    other.ExtractToFile(Path.Combine(destDir, entry.Name), true);
                }
            }
            """ + LookAlikes);

    /// <summary>Verifies sinks and joins typed mid-edit, which do not bind, are left alone.</summary>
    /// <param name="statement">The statement joining the entry name into a destination.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("_ = new FileStream(Path.Combine(destDir, entry.Name), 1, 2, 3, 4, 5, 6, 7);")]
    [Arguments("File.WriteAllBytes(Path.Combine(destDir, entry.Name, 1));")]
    [Arguments("File.WriteAllBytes(destDir + entry.Name);")]
    public async Task UnboundSinkOrJoinIsSilentAsync(string statement)
    {
        var test = new AnalyzePathTraversal.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = $$"""
                         using System.Formats.Tar;
                         using System.IO;

                         public class C
                         {
                             public void M(TarEntry entry, string destDir)
                             {
                                 {{statement}}
                             }
                         }
                         """,
            CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a framework with the Tar entry type but no file, stream or path types never reports.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MissingFileTypesAreSilentAsync()
    {
        const string Source = """
            namespace System
            {
                public class Object { }
                public class ValueType { }
                public abstract class Array { }
                public struct Void { }
                public struct Boolean { }
                public struct Byte { }
                public struct Int32 { }
                public sealed class String { }
            }

            namespace System.Formats.Tar
            {
                public class TarEntry
                {
                    public string Name => null;
                }
            }

            public class C
            {
                public void M(System.Formats.Tar.TarEntry entry, string destDir)
                {
                    _ = new Mine.FileStream(Mine.Path.Combine(destDir, entry.Name));
                    _ = new Mine.FileStream(destDir + entry.Name);
                    Mine.File.WriteAllBytes(destDir + entry.Name, null);
                }
            }
            """;
        var compilation = CSharpCompilation.Create("SourceCoreLibrary", [CSharpSyntaxTree.ParseText(Source + LookAlikes)]);
        var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(new Ses1304ArchiveEntryPathTraversalAnalyzer());

        var diagnostics = await compilation.WithAnalyzers(analyzers).GetAnalyzerDiagnosticsAsync(CancellationToken.None);

        await Assert.That(diagnostics).IsEmpty();
    }

    /// <summary>Runs an analyzer-only verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzePathTraversal.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
