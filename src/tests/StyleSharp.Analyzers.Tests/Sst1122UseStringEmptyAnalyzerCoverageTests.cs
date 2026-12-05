// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyStringEmpty = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1122UseStringEmptyAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the literal spellings handled by <see cref="Sst1122UseStringEmptyAnalyzer"/>.</summary>
public class Sst1122UseStringEmptyAnalyzerCoverageTests
{
    /// <summary>Verifies the verbatim empty literal is reported and other string literals are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task VerbatimEmptyLiteralIsReportedAsync() => VerifyStringEmpty.VerifyAnalyzerAsync(
            """
            public class C
            {
                public string Verbatim() => {|SST1122:@""|};

                public string Plain() => {|SST1122:""|};

                public string Short() => "a";

                public string Long() => "ab";

                public string VerbatimText() => @"a";
            }
            """);
}
