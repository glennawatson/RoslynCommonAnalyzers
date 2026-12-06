// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1492SelfAssignmentGuardAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the property setter checks of <see cref="Sst1492SelfAssignmentGuardAnalyzer"/> (SST1492).</summary>
public class Sst1492SelfAssignmentGuardAnalyzerCoverageTests
{
    /// <summary>Verifies a guard around a get-only property assignment is left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GetOnlyPropertyGuardIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public C(int value)
                {
                    if (Number != value)
                    {
                        Number = value;
                    }
                }

                public int Number { get; }
            }
            """);

    /// <summary>Verifies a guard around a property whose setter comes from metadata is left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MetadataPropertyGuardIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System.Collections.Generic;

            public class C
            {
                public void M(List<int> list, int value)
                {
                    if (list.Capacity != value)
                    {
                        list.Capacity = value;
                    }
                }
            }
            """);

    /// <summary>Verifies the inverted guard with an empty then-branch is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InvertedGuardIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                private int _field;

                public void M(int value)
                {
                    if ({|SST1492:_field == value|})
                    {
                    }
                    else
                    {
                        _field = value;
                    }

                    if (_field == value)
                        Touch();
                    else
                        _field = value;
                }

                private static void Touch()
                {
                }
            }
            """);
}
