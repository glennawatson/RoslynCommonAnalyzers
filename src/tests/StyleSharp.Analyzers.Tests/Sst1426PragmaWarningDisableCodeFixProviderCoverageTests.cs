// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1426 code fix when a reported directive cannot move onto one member.</summary>
public class Sst1426PragmaWarningDisableCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix registers nothing for a directive it cannot turn into one member attribute.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("#pragma warning disable CS0168\nclass C { }\n#pragma warning restore CS0168\n", "#pragma warning disable CS0168")]
    [Arguments("#pragma warning disable SST1234\nclass C { }\n", "#pragma warning disable SST1234")]
    [Arguments("#pragma warning disable SST1234\nclass A { }\nclass B { }\n#pragma warning restore SST1234\n", "#pragma warning disable SST1234")]
    [Arguments("class A { }\n#pragma warning disable SST1234\n#pragma warning restore SST1234\n", "#pragma warning disable SST1234")]
    public Task StaleDiagnosticRegistersNoFixAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoRegistrationAsync<Sst1426PragmaWarningDisableCodeFixProvider>("SST1426", source, target);
}
