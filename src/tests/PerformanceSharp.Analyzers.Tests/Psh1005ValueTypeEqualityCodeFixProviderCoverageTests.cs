// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1005ValueTypeEqualityCodeFixProvider"/> declaration selection.</summary>
public class Psh1005ValueTypeEqualityCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any struct registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetOutsideStructIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1005ValueTypeEqualityCodeFixProvider>(Source, Source, includeBatch: false);
    }

    /// <summary>Verifies a struct that already declares Equals registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StructWithEqualsMemberIsIgnoredAsync()
    {
        const string Source = "struct S { public int A; public override bool Equals(object o) => true; public override int GetHashCode() => 0; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1005ValueTypeEqualityCodeFixProvider>(Source, "struct S", includeBatch: false);
    }

    /// <summary>Verifies a struct holding a pointer field registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StructWithPointerFieldIsIgnoredAsync()
    {
        const string Source = "unsafe struct S { public int* P; }";
        var setup = new StaleDiagnosticSetup { AllowUnsafe = true };
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1005ValueTypeEqualityCodeFixProvider>(Source, "struct S", setup, includeBatch: false);
    }
}
