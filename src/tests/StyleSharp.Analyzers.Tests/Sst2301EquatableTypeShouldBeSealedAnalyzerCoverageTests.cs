// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifySealed = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2301EquatableTypeShouldBeSealedAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2301 interface identity check.</summary>
public class Sst2301EquatableTypeShouldBeSealedAnalyzerCoverageTests
{
    /// <summary>Checks look-alike equality interfaces outside the global System namespace are ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LookalikeEquatableInterfacesAreCleanAsync() =>
        VerifySealed.VerifyAnalyzerAsync("""
            namespace Mine
            {
                public interface IEquatable<T>
                {
                }

                public class First : IEquatable<First>
                {
                }
            }

            namespace Outer.System
            {
                public interface IEquatable<T>
                {
                }

                public class Second : IEquatable<Second>
                {
                }
            }
            """);

    /// <summary>Checks a non-generic interface that shares the name is ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonGenericInterfaceWithSameNameIsCleanAsync() =>
        VerifySealed.VerifyAnalyzerAsync("""
            namespace Mine
            {
                public interface IEquatable
                {
                }

                public class Third : IEquatable
                {
                }
            }
            """);
}
