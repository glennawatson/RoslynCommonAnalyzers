// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1496AbstractTypeWithoutAbstractMembersAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the override chain walk of <see cref="Sst1496AbstractTypeWithoutAbstractMembersAnalyzer"/> (SST1496).</summary>
public class Sst1496AbstractTypeWithoutAbstractMembersAnalyzerCoverageTests
{
    /// <summary>Verifies an abstract type that overrides every inherited abstract event is reported, and one that does not is not.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OverriddenAbstractEventNoLongerKeepsTypeAbstractAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public abstract class Base
            {
                public abstract event System.EventHandler Changed;
            }

            public abstract class {|SST1496:Complete|} : Base
            {
                public override event System.EventHandler Changed { add { } remove { } }
            }

            public abstract class Pending : Base
            {
            }
            """);
}
