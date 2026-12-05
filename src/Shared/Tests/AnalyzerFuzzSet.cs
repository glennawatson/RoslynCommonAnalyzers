// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

namespace RoslynCommon.Analyzers.Tests;

/// <summary>The analyzers and code fixes a fuzz run exercises, and the options that switch every rule on.</summary>
/// <param name="Analyzers">The analyzers.</param>
/// <param name="Fixers">The code fixes.</param>
/// <param name="ForcedOn">Every supported diagnostic id mapped to a warning, so rules that are off by default still run.</param>
internal sealed record AnalyzerFuzzSet(
    ImmutableArray<DiagnosticAnalyzer> Analyzers,
    ImmutableArray<CodeFixProvider> Fixers,
    ImmutableDictionary<string, ReportDiagnostic> ForcedOn);
