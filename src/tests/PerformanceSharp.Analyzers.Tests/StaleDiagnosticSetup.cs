// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Options that shape the document a <see cref="StaleDiagnosticCodeFixRunner"/> run uses.</summary>
internal sealed class StaleDiagnosticSetup
{
    /// <summary>Gets the language version the document is parsed with.</summary>
    public LanguageVersion LanguageVersion { get; init; } = LanguageVersion.Preview;

    /// <summary>Gets a value indicating whether the nullable context is enabled.</summary>
    public bool Nullable { get; init; }

    /// <summary>Gets a value indicating whether unsafe code is allowed.</summary>
    public bool AllowUnsafe { get; init; }

    /// <summary>Gets the zero-based occurrence of the target text the diagnostic points at.</summary>
    public int Occurrence { get; init; }

    /// <summary>Gets the diagnostic id to report, or null for the provider's first fixable id.</summary>
    public string? DiagnosticId { get; init; }

    /// <summary>Gets the properties attached to the diagnostic, or null for none.</summary>
    public ImmutableDictionary<string, string?>? Properties { get; init; }

    /// <summary>Gets the project's metadata references, or null for the platform assemblies.</summary>
    public ImmutableArray<MetadataReference>? References { get; init; }
}
