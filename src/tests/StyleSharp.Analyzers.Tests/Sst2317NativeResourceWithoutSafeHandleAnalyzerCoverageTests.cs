// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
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

    /// <summary>Runs the verifier against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyNative.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, };

        await test.RunAsync(CancellationToken.None);
    }
}
