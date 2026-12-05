// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2431 code fix against a diagnostic that does not point at an expression.</summary>
public class Sst2431ToStringReturnsNullCodeFixProviderCoverageTests
{
    /// <summary>Checks the fix ignores a diagnostic whose node is not an expression.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonExpressionTargetIsIgnoredAsync() => StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2431ToStringReturnsNullCodeFixProvider>("[|class C|] { }", "SST2431");
}
