// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyExceptionDescription = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1665ExceptionDescriptionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1665 cref that does not end in a plain type name.</summary>
public class Sst1665ExceptionDescriptionAnalyzerCoverageTests
{
    /// <summary>Checks an empty exception element whose cref names an operator is reported under the operator's name.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OperatorCrefIsReportedAsync() =>
        VerifyExceptionDescription.VerifyAnalyzerAsync("""
            public class C
            {
                /// <summary>Adds two values.</summary>
                /// {|SST1665:<exception cref="operator +(C, C)"/>|}
                public static C operator +(C left, C right) => left;

                /// <summary>Blank cref is ignored.</summary>
                /// <exception cref=""/>
                public void BlankCref()
                {
                }
            }
            """);
}
