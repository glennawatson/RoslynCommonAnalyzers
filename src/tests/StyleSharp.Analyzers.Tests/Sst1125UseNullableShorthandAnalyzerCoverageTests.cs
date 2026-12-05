// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyNullableShorthand = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1125UseNullableShorthandAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for lookalike and verbatim names in <see cref="Sst1125UseNullableShorthandAnalyzer"/>.</summary>
public class Sst1125UseNullableShorthandAnalyzerCoverageTests
{
    /// <summary>Verifies a user-defined generic type named Nullable is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserDefinedNullableIsCleanAsync() => VerifyNullableShorthand.VerifyAnalyzerAsync(
            """
            public class Nullable<T>
            {
            }

            public class C
            {
                public Nullable<int> Value;
            }
            """);

    /// <summary>Verifies a verbatim identifier spelling of the framework type is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task VerbatimNullableIsReportedAsync() => VerifyNullableShorthand.VerifyAnalyzerAsync(
            """
            using System;

            public class C
            {
                public {|SST1125:@Nullable<int>|} Value;
            }
            """);
}
