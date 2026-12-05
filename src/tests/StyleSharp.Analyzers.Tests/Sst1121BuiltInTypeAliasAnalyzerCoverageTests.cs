// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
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
}
