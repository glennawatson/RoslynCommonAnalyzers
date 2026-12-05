// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyInheritDoc = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1648InheritDocAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1648 type-level inheritance checks.</summary>
public class Sst1648InheritDocAnalyzerCoverageTests
{
    /// <summary>Checks types that do have something to inherit from are clean.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TypesWithBasesAreCleanAsync() =>
        VerifyInheritDoc.VerifyAnalyzerAsync("""
            using System;

            /// <summary>The base.</summary>
            public class Base
            {
            }

            /// <inheritdoc/>
            public class Derived : Base
            {
            }

            /// <inheritdoc/>
            public struct Disposable : IDisposable
            {
                /// <inheritdoc/>
                public void Dispose()
                {
                }
            }
            """);

    /// <summary>Checks types with nothing to inherit from are reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TypesWithoutBasesAreReportedAsync() =>
        VerifyInheritDoc.VerifyAnalyzerAsync("""
            /// <inheritdoc/>
            public class {|SST1648:Plain|}
            {
            }

            /// <inheritdoc/>
            public interface {|SST1648:IPlain|}
            {
            }

            /// <inheritdoc/>
            public struct {|SST1648:PlainStruct|}
            {
            }
            """);
}
