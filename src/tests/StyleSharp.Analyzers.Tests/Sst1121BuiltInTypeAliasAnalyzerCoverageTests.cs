// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using VerifyTypeAlias = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1121BuiltInTypeAliasAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for member names that look like framework type names in <see cref="Sst1121BuiltInTypeAliasAnalyzer"/>.</summary>
public class Sst1121BuiltInTypeAliasAnalyzerCoverageTests
{
    /// <summary>Verifies a member that happens to be called Int32 is not mistaken for the type.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MemberNamedLikeTheTypeIsCleanAsync() => VerifyTypeAlias.VerifyAnalyzerAsync(
            """
            public class Holder
            {
                public int Int32;
            }

            public class C
            {
                public int Read(Holder holder) => holder.Int32;
            }
            """);

    /// <summary>Verifies a framework type name appearing as the left qualifier of a qualified name is evaluated on its own.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FrameworkTypeAsLeftSideOfQualifiedNameIsEvaluatedAsync() =>
        new VerifyTypeAlias.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                using System;

                public class C
                {
                    public {|SST1121:Int32|}.Missing Field;
                }
                """,
        }.RunAsync(CancellationToken.None);
}
