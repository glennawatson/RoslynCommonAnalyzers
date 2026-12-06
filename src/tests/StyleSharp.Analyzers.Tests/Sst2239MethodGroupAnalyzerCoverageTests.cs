// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2239MethodGroupAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the return conversion check of <see cref="Sst2239MethodGroupAnalyzer"/> (SST2239).</summary>
public class Sst2239MethodGroupAnalyzerCoverageTests
{
    /// <summary>Verifies a lambda whose forwarded method returns a value type that would be boxed by the delegate is left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BoxingReturnConversionIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public Func<int, object> Create() => value => Echo(value);

                public Func<int, (int, int)> NamedTupleIdentity() => {|SST2239:value => Pair(value)|};

                private static int Echo(int value) => value;

                private static (int First, int Second) Pair(int value) => (value, value);
            }
            """);
}
