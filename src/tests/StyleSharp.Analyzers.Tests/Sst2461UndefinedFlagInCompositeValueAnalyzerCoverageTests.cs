// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyComposite = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2461UndefinedFlagInCompositeValueAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2461 unsigned underlying type handling.</summary>
public class Sst2461UndefinedFlagInCompositeValueAnalyzerCoverageTests
{
    /// <summary>Checks a ulong flags enum reports a composite value that sets an undeclared bit.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnsignedLongCompositeWithUndeclaredBitIsReportedAsync() =>
        VerifyComposite.VerifyAnalyzerAsync("""
            using System;

            [Flags]
            public enum Wide : ulong
            {
                None = 0,
                First = 1,
                Second = 2,
                {|SST2461:Mixed|} = 7,
            }
            """);

    /// <summary>Checks a ulong flags enum whose composite uses only declared bits is clean.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnsignedLongCompositeOfDeclaredBitsIsCleanAsync() =>
        VerifyComposite.VerifyAnalyzerAsync("""
            using System;

            [Flags]
            public enum Wide : ulong
            {
                None = 0,
                First = 1,
                Second = 2,
                Both = 3,
            }
            """);

    /// <summary>Checks an enum member without a resolved constant value is skipped under error recovery.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task UnresolvedEnumConstantIsSkippedAsync()
    {
        const string Source = """
            using System;

            [Flags]
            public enum Broken
            {
                First = 1,
                MissingValue = UnknownSymbol,
            }
            """;
        var test = new VerifyComposite.Test { CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
