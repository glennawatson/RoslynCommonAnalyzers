// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using VerifyRedundantCode = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.RedundantCodeAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the literal kinds recognised as default values by <see cref="RedundantCodeAnalyzer"/> (SST1176).</summary>
public class RedundantCodeAnalyzerCoverageTests
{
    /// <summary>Verifies every literal spelling of a default value is reported and non-default values are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DefaultValueSpellingsAreReportedAsync() => VerifyRedundantCode.VerifyAnalyzerAsync(
            """
            public class C
            {
                public int A = {|SST1176:0|};

                public uint B = {|SST1176:0u|};

                public long L = {|SST1176:0L|};

                public ulong U = {|SST1176:0UL|};

                public double D = {|SST1176:0.0|};

                public float F = {|SST1176:0F|};

                public decimal M = {|SST1176:0M|};

                public char Nul = {|SST1176:'\0'|};

                public char Letter = 'a';

                public bool Flag = {|SST1176:false|};

                public bool Truth = true;

                public object Empty = {|SST1176:null|};

                public int Literal = {|SST1176:default|};

                public int Expression = {|SST1176:default(int)|};

                public int One = 1;

                public string Text = "";
            }
            """);

    /// <summary>Verifies a UTF-8 string literal is not treated as a default value.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task Utf8StringLiteralIsNotDefaultValueAsync() =>
        await Assert.That(RedundantCodeAnalyzer.IsDefaultValue(SyntaxFactory.ParseExpression("\"x\"u8"))).IsFalse();
}
