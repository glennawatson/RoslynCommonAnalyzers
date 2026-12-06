// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyUsage = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2336MissingAttributeUsageAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2336 classes that have a base list but are not attributes.</summary>
public class Sst2336MissingAttributeUsageAnalyzerCoverageTests
{
    /// <summary>Checks classes deriving from non-attribute bases are ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonAttributeDerivedClassesAreCleanAsync() =>
        VerifyUsage.VerifyAnalyzerAsync("""
            using System;

            public class Base
            {
            }

            public class Derived : Base
            {
            }

            public class Failure : Exception
            {
            }

            public class Reader : IDisposable
            {
                public void Dispose()
                {
                }
            }

            [Obsolete]
            public sealed class {|SST2336:MarkedWithoutUsageAttribute|} : Attribute
            {
            }
            """);
}
