// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1488 code fix when the diagnostic names no missing constructor.</summary>
public class Sst1488ExceptionStandardConstructorsCodeFixProviderCoverageTests
{
    /// <summary>The identifier of the rule the code fix handles.</summary>
    private const string RuleId = "SST1488";

    /// <summary>The exception type the stale diagnostics point at.</summary>
    private const string Source = "class MyException : System.Exception { }";

    /// <summary>Verifies a diagnostic with no missing-constructor property gets no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticWithoutMissingConstructorsIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1488ExceptionStandardConstructorsCodeFixProvider>(
            RuleId,
            Source,
            "class MyException : System.Exception { }");

    /// <summary>Verifies a diagnostic whose missing-constructor set is empty gets no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EmptyMissingConstructorSetIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixWithPropertiesAsync<Sst1488ExceptionStandardConstructorsCodeFixProvider>(
            RuleId,
            Source,
            "class MyException : System.Exception { }",
            ExceptionConstructorAnalyzer.MissingConstructorsKey,
            "0");

    /// <summary>Verifies a diagnostic that is not on a class declaration gets no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOffClassDeclarationIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixWithPropertiesAsync<Sst1488ExceptionStandardConstructorsCodeFixProvider>(
            RuleId,
            "using System;",
            "System",
            ExceptionConstructorAnalyzer.MissingConstructorsKey,
            "1");
}
