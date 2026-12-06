// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynCommon.Analyzers.Tests;

using VerifyNative = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2317NativeResourceWithoutSafeHandleAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2317 release call detection shapes.</summary>
public class Sst2317NativeResourceWithoutSafeHandleAnalyzerCoverageTests
{
    /// <summary>Checks a this-qualified native field passed to a release call is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ThisQualifiedReleaseIsReportedAsync() =>
        RunAsync("""
            using System;

            public class Owner : IDisposable
            {
                private IntPtr {|SST2317:_handle|};

                public void Dispose()
                {
                    Release(this._handle);
                }

                private static void Release(IntPtr handle)
                {
                }
            }
            """);

    /// <summary>Checks a disposal path that only calls a member on the field or assigns it is not a release.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonArgumentUsesAreCleanAsync() =>
        RunAsync("""
            using System;

            public class Owner : IDisposable
            {
                private IntPtr _handle;

                public void Dispose()
                {
                    var value = _handle.ToInt64();
                    _handle = IntPtr.Zero;
                    Console.WriteLine(value);
                }
            }
            """);

    /// <summary>Checks compilations missing <c>IDisposable</c> or <c>SafeHandle</c> stay silent.</summary>
    /// <param name="includeDisposable">Whether to declare a stub <c>System.IDisposable</c> interface.</param>
    /// <returns>The verification task.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task MissingDisposableOrSafeHandleIsCleanAsync(bool includeDisposable)
    {
        var disposable = includeDisposable ? "public interface IDisposable { void Dispose(); }" : string.Empty;
        var baseList = includeDisposable ? " : System.IDisposable" : string.Empty;
        var source = $$"""
            namespace System { public class Object { } public struct Void { } {{disposable}} }
            unsafe struct S { }
            class Owner{{baseList}}
            {
                private unsafe S* _p;
                public unsafe void Dispose() => Free(_p);
                private static unsafe void Free(S* p) { }
            }
            """;
        var compilation = CSharpCompilation.Create(
            nameof(MissingDisposableOrSafeHandleIsCleanAsync),
            [CSharpSyntaxTree.ParseText(source)],
            options: new(Microsoft.CodeAnalysis.OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));
        var diagnostics = await compilation.WithAnalyzers([new Sst2317NativeResourceWithoutSafeHandleAnalyzer()]).GetAnalyzerDiagnosticsAsync(CancellationToken.None);
        await Assert.That(diagnostics).IsEmpty();
    }

    /// <summary>Runs the verifier against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyNative.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, };

        await test.RunAsync(CancellationToken.None);
    }
}
