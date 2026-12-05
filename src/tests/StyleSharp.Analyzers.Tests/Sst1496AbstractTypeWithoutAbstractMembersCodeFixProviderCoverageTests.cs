// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1496 code fix when the reported class cannot be rewritten.</summary>
public class Sst1496AbstractTypeWithoutAbstractMembersCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix offers nothing for a diagnostic outside a class, on a non-abstract class, or on a partial class.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("using System;", "System")]
    [Arguments("class C { }", "class C")]
    [Arguments("abstract partial class C { }", "abstract partial class C")]
    public Task StaleDiagnosticRegistersNoFixAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoRegistrationAsync<Sst1496AbstractTypeWithoutAbstractMembersCodeFixProvider>("SST1496", source, target);
}
