// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyUnionNaming = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1315UnionMemberNamingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for marker resolution and name filtering in <see cref="Sst1315UnionMemberNamingAnalyzer"/>.</summary>
public class Sst1315UnionMemberNamingAnalyzerCoverageTests
{
    /// <summary>The union marker the rule resolves by metadata name, declared in source so the test needs no new framework.</summary>
    private const string Marker = """
                                  namespace System.Runtime.CompilerServices
                                  {
                                      public interface IUnion
                                      {
                                      }
                                  }
                                  """;

    /// <summary>Verifies a union type with a badly cased name is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnionWithBadNameIsReportedAsync() => VerifyUnionNaming.VerifyAnalyzerAsync(
            $$"""
            {{Marker}}

            public class {|SST1315:badName|} : System.Runtime.CompilerServices.IUnion
            {
            }
            """);

    /// <summary>Verifies a union type whose name is only underscores is ignored.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnderscoreOnlyNameIsIgnoredAsync() => VerifyUnionNaming.VerifyAnalyzerAsync(
            $$"""
            {{Marker}}

            public class _ : System.Runtime.CompilerServices.IUnion
            {
            }
            """);

    /// <summary>Verifies a type implementing an unrelated interface named IUnion is ignored when no marker exists.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LookalikeInterfaceWithoutMarkerIsCleanAsync() => VerifyUnionNaming.VerifyAnalyzerAsync(
            """
            public interface IUnion
            {
            }

            public interface badInterface : IUnion
            {
            }

            public class badName : IUnion
            {
            }
            """);

    /// <summary>Verifies a type implementing an unrelated interface named IUnion is ignored when the real marker exists.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LookalikeInterfaceWithMarkerIsCleanAsync() => VerifyUnionNaming.VerifyAnalyzerAsync(
            $$"""
            {{Marker}}

            public interface IUnion
            {
            }

            public interface badInterface : IUnion
            {
            }

            public class badName : IUnion
            {
            }
            """);
}
