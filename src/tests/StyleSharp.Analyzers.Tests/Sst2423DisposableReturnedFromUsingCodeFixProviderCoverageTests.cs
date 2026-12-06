// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyReturnedFromUsing = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.Sst2423DisposableReturnedFromUsingAnalyzer,
    StyleSharp.Analyzers.Sst2423DisposableReturnedFromUsingCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2423 code fix against diagnostics that no longer point at a using local.</summary>
public class Sst2423DisposableReturnedFromUsingCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2423";

    /// <summary>Checks the fix ignores diagnostics whose target is not a single using declaration local.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { object Fld; object M() { return [|Fld|]; } }")]
    [Arguments("class C { object M(object p) { return [|p|]; } }")]
    [Arguments("class C { object M() { var x = new object(); return [|x|]; } }")]
    [Arguments("class C { object M() { using object a = null, b = null; return [|a|]; } }")]
    [Arguments("class C { object M(object[] items) { foreach (var x in items) return [|x|]; return null; } }")]
    public Task NonUsingLocalIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2423DisposableReturnedFromUsingCodeFixProvider>(markedSource, DiagnosticId);

    /// <summary>Checks an <c>await using</c> declaration loses both keywords and keeps its indentation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AwaitUsingDeclarationIsFixedAsync() =>
        VerifyReturnedFromUsing.VerifyCodeFixAsync(
            """
            using System.IO;
            using System.Threading.Tasks;

            public sealed class C
            {
                public async Task<Stream> OpenAsync()
                {
                    await Task.Yield();
                    await using var stream = new MemoryStream();
                    return {|SST2423:stream|};
                }
            }
            """,
            """
            using System.IO;
            using System.Threading.Tasks;

            public sealed class C
            {
                public async Task<Stream> OpenAsync()
                {
                    await Task.Yield();
                    var stream = new MemoryStream();
                    return stream;
                }
            }
            """);
}
