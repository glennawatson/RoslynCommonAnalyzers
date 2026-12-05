// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.CompilerServices;

using CsCheck;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace RoslynCommon.Analyzers.Tests;

/// <summary>
/// Runs every analyzer and code fix of a package over one program and fails on an analyzer crash, a
/// diagnostic outside the file, or a code fix that turns a compiling program into one that does not compile.
/// </summary>
internal static class AnalyzerFuzzHarness
{
    /// <summary>The number of programs sampled when <c>CsCheck_Iter</c> is not set.</summary>
    private const long DefaultIterations = 24;

    /// <summary>
    /// The empty solution every program is added to. A solution is an immutable snapshot, so one is shared: a new
    /// workspace per program rebuilt the MEF language services each time.
    /// </summary>
    private static readonly Solution EmptySolution = new AdhocWorkspace().CurrentSolution;

    /// <summary>Gets the number of programs each fuzz test samples, overridable with the <c>CsCheck_Iter</c> variable.</summary>
    internal static long Iterations { get; } =
        long.TryParse(Environment.GetEnvironmentVariable("CsCheck_Iter"), out var iterations) && iterations > 0 ? iterations : DefaultIterations;

    /// <summary>Instantiates every exported analyzer and code fix in the given assemblies.</summary>
    /// <param name="analyzerAssembly">The assembly holding the analyzers.</param>
    /// <param name="codeFixAssembly">The assembly holding the code fixes.</param>
    /// <returns>The analyzers, code fixes, and options forcing every rule on.</returns>
    internal static AnalyzerFuzzSet Discover(Assembly analyzerAssembly, Assembly codeFixAssembly)
    {
        var analyzers = ImmutableArray.CreateBuilder<DiagnosticAnalyzer>();
        var forcedOn = ImmutableDictionary.CreateBuilder<string, ReportDiagnostic>(StringComparer.Ordinal);
        foreach (var type in analyzerAssembly.GetTypes())
        {
            if (type.IsAbstract || type.GetCustomAttribute<DiagnosticAnalyzerAttribute>() is null)
            {
                continue;
            }

            var analyzer = (DiagnosticAnalyzer)Activator.CreateInstance(type)!;
            analyzers.Add(analyzer);
            foreach (var descriptor in analyzer.SupportedDiagnostics)
            {
                forcedOn[descriptor.Id] = ReportDiagnostic.Warn;
            }
        }

        var fixers = ImmutableArray.CreateBuilder<CodeFixProvider>();
        foreach (var type in codeFixAssembly.GetTypes())
        {
            if (!type.IsAbstract && type.GetCustomAttribute<ExportCodeFixProviderAttribute>() is not null)
            {
                fixers.Add((CodeFixProvider)Activator.CreateInstance(type)!);
            }
        }

        return new(analyzers.ToImmutable(), fixers.ToImmutable(), forcedOn.ToImmutable());
    }

    /// <summary>Builds the set for a chosen group of analyzers and code fixes, with every rule they report switched on.</summary>
    /// <param name="analyzerTypes">The analyzer types under test.</param>
    /// <param name="fixerTypes">The code fix types under test.</param>
    /// <returns>The analyzers, code fixes, and options forcing their rules on.</returns>
    /// <remarks>Takes types, as <see cref="Discover"/> does, because a code fix is a shared export the caller should not construct.</remarks>
    internal static AnalyzerFuzzSet For(Type[] analyzerTypes, Type[] fixerTypes)
    {
        var analyzers = ImmutableArray.CreateBuilder<DiagnosticAnalyzer>(analyzerTypes.Length);
        var forcedOn = ImmutableDictionary.CreateBuilder<string, ReportDiagnostic>(StringComparer.Ordinal);
        foreach (var type in analyzerTypes)
        {
            var analyzer = (DiagnosticAnalyzer)Activator.CreateInstance(type)!;
            analyzers.Add(analyzer);
            foreach (var descriptor in analyzer.SupportedDiagnostics)
            {
                forcedOn[descriptor.Id] = ReportDiagnostic.Warn;
            }
        }

        var fixers = ImmutableArray.CreateBuilder<CodeFixProvider>(fixerTypes.Length);
        foreach (var type in fixerTypes)
        {
            fixers.Add((CodeFixProvider)Activator.CreateInstance(type)!);
        }

        return new(analyzers.MoveToImmutable(), fixers.MoveToImmutable(), forcedOn.ToImmutable());
    }

    /// <summary>
    /// Samples generated programs and checks each one with <see cref="VerifyAsync"/>. Every fuzz test goes through
    /// here, so the sampling settings (the iteration count, and CsCheck's <c>CsCheck_Seed</c> replay) are shared.
    /// </summary>
    /// <param name="programs">The program generator.</param>
    /// <param name="set">The analyzers and code fixes under test.</param>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that completes when every sampled program has been checked.</returns>
    /// <remarks>
    /// Each test samples on one thread. TUnit already runs the fuzz classes in parallel, one per core, and CsCheck's
    /// default of a thread per core inside every class held roughly classes times cores compilations (and their
    /// fixed solutions) at once, about 2 GB, without checking any more programs.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task CheckAsync(Gen<string> programs, AnalyzerFuzzSet set, CancellationToken cancellationToken) =>
        programs.SampleAsync(source => VerifyAsync(source, set, cancellationToken), iter: Iterations, threads: 1);

    /// <summary>Analyzes one program and applies every offered code fix, failing with every defect found.</summary>
    /// <param name="source">A program that compiles without errors.</param>
    /// <param name="set">The analyzers and code fixes under test.</param>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that completes when the program has been checked.</returns>
    /// <exception cref="InvalidOperationException">The program does not compile, an analyzer threw, or a code fix broke the program.</exception>
    internal static async Task VerifyAsync(string source, AnalyzerFuzzSet set, CancellationToken cancellationToken)
    {
        var document = CreateDocument(source, set);
        var compilation = (await document.Project.GetCompilationAsync(cancellationToken).ConfigureAwait(false))!;
        var diagnostics = await AnalyzeAsync(compilation, set.Analyzers, source, cancellationToken).ConfigureAwait(false);
        var failures = new List<string>();
        foreach (var diagnostic in diagnostics)
        {
            if (diagnostic.Location.IsInSource && diagnostic.Location.SourceSpan.End > source.Length)
            {
                failures.Add($"{diagnostic.Id} reported outside the file at {diagnostic.Location.SourceSpan}");
            }
        }

        foreach (var (fixer, diagnostic) in FirstFixablePerId(diagnostics, set.Fixers))
        {
            failures.AddRange(await FixAsync(document, diagnostic, fixer, cancellationToken).ConfigureAwait(false));
        }

        if (failures.Count > 0)
        {
            throw new InvalidOperationException($"{string.Join("\n", failures)}\nProgram:\n{source}");
        }
    }

    /// <summary>Builds the one-document project the program is analyzed in.</summary>
    /// <param name="source">The program text.</param>
    /// <param name="set">The set whose diagnostic ids are all forced on.</param>
    /// <returns>The document.</returns>
    private static Document CreateDocument(string source, AnalyzerFuzzSet set)
    {
        // Built on an immutable solution snapshot: registering the project with the workspace (AddProject and
        // AddDocument) publishes each change through SetCurrentSolution, which the trace showed as half the setup.
        var projectId = ProjectId.CreateNewId();
        var documentId = DocumentId.CreateNewId(projectId);
        var solution = EmptySolution.AddProject(ProjectInfo.Create(
            projectId,
            VersionStamp.Create(),
            "Fuzz",
            "Fuzz",
            LanguageNames.CSharp,
            compilationOptions: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable,
                specificDiagnosticOptions: set.ForcedOn),
            parseOptions: new CSharpParseOptions(LanguageVersion.Latest, DocumentationMode.Diagnose),
            metadataReferences: RuntimeMetadataReferences.Platform))
            .AddDocument(documentId, "Fuzz.cs", SourceText.From(source));
        return solution.GetDocument(documentId)!;
    }

    /// <summary>Checks that the program compiles and runs the analyzers over it, failing on any analyzer exception.</summary>
    /// <param name="compilation">The compilation.</param>
    /// <param name="analyzers">The analyzers.</param>
    /// <param name="source">The program text, for the failure message.</param>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>The analyzer diagnostics.</returns>
    /// <exception cref="InvalidOperationException">The program does not compile, or an analyzer threw.</exception>
    /// <remarks>
    /// The compiler and analyzer diagnostics come from one pass: asking the compilation for its errors first and
    /// then running the analyzers would bind every method body twice, which was the largest single cost of a run.
    /// </remarks>
    private static async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(Compilation compilation, ImmutableArray<DiagnosticAnalyzer> analyzers, string source, CancellationToken cancellationToken)
    {
        var crashes = new ConcurrentQueue<string>();
        var options = new CompilationWithAnalyzersOptions(
            new([]),
            (exception, analyzer, _) => crashes.Enqueue($"{analyzer.GetType().Name}: {exception}"),
            concurrentAnalysis: true,
            logAnalyzerExecutionTime: false);
        var all = await compilation.WithAnalyzers(analyzers, options).GetAllDiagnosticsAsync(cancellationToken).ConfigureAwait(false);
        var errors = new List<Diagnostic>();
        var analyzerDiagnostics = ImmutableArray.CreateBuilder<Diagnostic>(all.Length);
        foreach (var diagnostic in all)
        {
            if (IsCompilerDiagnostic(diagnostic))
            {
                if (diagnostic.Severity == DiagnosticSeverity.Error)
                {
                    errors.Add(diagnostic);
                }

                continue;
            }

            if (diagnostic.Id == "AD0001")
            {
                crashes.Enqueue(diagnostic.ToString());
            }

            analyzerDiagnostics.Add(diagnostic);
        }

        if (errors.Count > 0)
        {
            throw new InvalidOperationException($"The generator produced a program that does not compile:\n{string.Join("\n", errors)}\n{source}");
        }

        return crashes.IsEmpty
            ? analyzerDiagnostics.ToImmutable()
            : throw new InvalidOperationException($"Analyzer threw:\n{string.Join("\n", crashes)}");
    }

    /// <summary>Returns whether a diagnostic came from the compiler rather than an analyzer.</summary>
    /// <param name="diagnostic">The diagnostic.</param>
    /// <returns><see langword="true"/> when the descriptor carries the compiler tag.</returns>
    private static bool IsCompilerDiagnostic(Diagnostic diagnostic)
    {
        foreach (var tag in diagnostic.Descriptor.CustomTags)
        {
            if (tag == WellKnownDiagnosticTags.Compiler)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Pairs each code fix with the first in-source diagnostic of every id it can fix.</summary>
    /// <param name="diagnostics">The analyzer diagnostics.</param>
    /// <param name="fixers">The code fixes.</param>
    /// <returns>The fixer and diagnostic pairs to try.</returns>
    private static List<(CodeFixProvider Fixer, Diagnostic Diagnostic)> FirstFixablePerId(ImmutableArray<Diagnostic> diagnostics, ImmutableArray<CodeFixProvider> fixers)
    {
        var firstById = new Dictionary<string, Diagnostic>(StringComparer.Ordinal);
        foreach (var diagnostic in diagnostics)
        {
            if (diagnostic.Location.IsInSource)
            {
                _ = firstById.TryAdd(diagnostic.Id, diagnostic);
            }
        }

        var pairs = new List<(CodeFixProvider Fixer, Diagnostic Diagnostic)>();
        foreach (var fixer in fixers)
        {
            foreach (var id in fixer.FixableDiagnosticIds)
            {
                if (firstById.TryGetValue(id, out var diagnostic))
                {
                    pairs.Add((fixer, diagnostic));
                }
            }
        }

        return pairs;
    }

    /// <summary>Applies every action one fixer registers for one diagnostic.</summary>
    /// <param name="document">The analyzed document.</param>
    /// <param name="diagnostic">The diagnostic to fix.</param>
    /// <param name="fixer">The code fix.</param>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>One message per failure.</returns>
    private static async Task<List<string>> FixAsync(Document document, Diagnostic diagnostic, CodeFixProvider fixer, CancellationToken cancellationToken)
    {
        var where = $"{fixer.GetType().Name} for {diagnostic.Id} at {diagnostic.Location.GetLineSpan().StartLinePosition}";
        var actions = new List<CodeAction>();
        try
        {
            await fixer.RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), cancellationToken)).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return [$"{where} threw while registering: {exception}"];
        }

        var failures = new List<string>();
        foreach (var action in actions)
        {
            failures.AddRange(await ApplyActionAsync(document, action, $"{where} '{action.Title}'", cancellationToken).ConfigureAwait(false));
        }

        return failures;
    }

    /// <summary>Applies one code action and reports whether the result still compiles.</summary>
    /// <param name="document">The analyzed document.</param>
    /// <param name="action">The code action.</param>
    /// <param name="where">The fixer, diagnostic, and title, for the failure message.</param>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>One message per failure.</returns>
    private static async Task<List<string>> ApplyActionAsync(Document document, CodeAction action, string where, CancellationToken cancellationToken)
    {
        ImmutableArray<CodeActionOperation> operations;
        try
        {
            operations = await action.GetOperationsAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return [$"{where} threw while applying: {exception}"];
        }

        var failures = new List<string>();
        foreach (var operation in operations)
        {
            if (operation is not ApplyChangesOperation { ChangedSolution: var solution }
                || solution.GetDocument(document.Id) is not { } changed
                || await changed.Project.GetCompilationAsync(cancellationToken).ConfigureAwait(false) is not { } compilation)
            {
                continue;
            }

            var errors = Errors(compilation);
            if (errors.Count == 0)
            {
                continue;
            }

            var text = await changed.GetTextAsync(cancellationToken).ConfigureAwait(false);
            failures.Add($"{where} broke the build:\n{string.Join("\n", errors)}\nFixed program:\n{text}");
        }

        return failures;
    }

    /// <summary>Gets the compile errors of a compilation.</summary>
    /// <param name="compilation">The compilation.</param>
    /// <returns>The error diagnostics.</returns>
    private static List<Diagnostic> Errors(Compilation compilation)
    {
        var errors = new List<Diagnostic>();
        foreach (var diagnostic in compilation.GetDiagnostics())
        {
            if (diagnostic.Severity == DiagnosticSeverity.Error)
            {
                errors.Add(diagnostic);
            }
        }

        return errors;
    }
}
