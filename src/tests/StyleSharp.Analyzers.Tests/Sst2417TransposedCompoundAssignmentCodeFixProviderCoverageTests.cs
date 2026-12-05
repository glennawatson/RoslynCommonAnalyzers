// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using VerifyFix = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.Sst2417TransposedCompoundAssignmentAnalyzer,
    StyleSharp.Analyzers.Sst2417TransposedCompoundAssignmentCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the subtraction reading of <see cref="Sst2417TransposedCompoundAssignmentCodeFixProvider"/>.</summary>
public class Sst2417TransposedCompoundAssignmentCodeFixProviderCoverageTests
{
    /// <summary>The compound-operator fix's equivalence key.</summary>
    private const string CompoundKey = "Sst2417TransposedCompoundAssignmentCodeFixProvider.Compound";

    /// <summary>The unary-value fix's equivalence key.</summary>
    private const string UnaryKey = "Sst2417TransposedCompoundAssignmentCodeFixProvider.Unary";

    /// <summary>The source whose transposed <c>=-</c> assignment is reported.</summary>
    private const string TransposedMinusSource = """
        public sealed class C
        {
            public void M(int x)
            {
                x {|SST2417:=-|} 1;
            }
        }
        """;

    /// <summary>Verifies the compound reading closes the gap into '-='.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CompoundFixClosesTheGapIntoSubtractionAsync()
    {
        var test = new VerifyFix.Test
        {
            CodeActionEquivalenceKey = CompoundKey,
            TestCode = TransposedMinusSource,
            FixedCode = """
                public sealed class C
                {
                    public void M(int x)
                    {
                        x -= 1;
                    }
                }
                """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies the unary reading opens the gap into '= -'.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnaryFixOpensTheGapAroundTheMinusAsync()
    {
        var test = new VerifyFix.Test
        {
            CodeActionEquivalenceKey = UnaryKey,
            TestCode = TransposedMinusSource,
            FixedCode = """
                public sealed class C
                {
                    public void M(int x)
                    {
                        x = -1;
                    }
                }
                """,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
