// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2331 code fix when every enum member already has a value.</summary>
public class Sst2331ImplicitEnumValueCodeFixProviderCoverageTests
{
    /// <summary>Checks applying the fix to an enum whose members are all explicit leaves the source unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExplicitEnumIsLeftUnchangedAsync() => StaleDiagnosticCodeFixProbe.AssertAppliedUnchangedAsync<Sst2331ImplicitEnumValueCodeFixProvider>(
            "enum [|E|] { A = 1, B = 2 }",
            "SST2331");
}
