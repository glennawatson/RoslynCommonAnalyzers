// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1440PrivateMemberUsageAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the single-candidate nameof overload group handling of <see cref="Sst1440PrivateMemberUsageAnalyzer"/> (SST1440).</summary>
public class Sst1440PrivateMemberUsageAnalyzerCoverageTests
{
    /// <summary>Verifies a nameof over an overload group keeps the one private overload wherever it sits in the group.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NameofOverGroupWithOnePrivateOverloadKeepsItAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;
            using System.Collections.Generic;
            using NUnit.Framework;

            public class First
            {
                private static IEnumerable<int> Source() => new[] { 1, 2, 3 };

                public static IEnumerable<int> Source(int count) => new[] { count };

                [TestCaseSource(nameof(Source))]
                public void Case(int value) { }
            }

            public class Second
            {
                public static IEnumerable<int> Source(int count) => new[] { count };

                private static IEnumerable<int> Source() => new[] { 1, 2, 3 };

                [TestCaseSource(nameof(Source))]
                public void Case(int value) { }
            }

            namespace NUnit.Framework
            {
                [AttributeUsage(AttributeTargets.Method)]
                public sealed class TestCaseSourceAttribute : Attribute
                {
                    public TestCaseSourceAttribute(string name) { }
                }
            }
            """);

    /// <summary>Verifies unbound method groups in non-nameof shapes do not count as nameof references.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonNameofMethodGroupsDoNotKeepPrivateOverloadsAsync() =>
        new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                public class Holder
                {
                    private void {|SST1440:Source|}() { }

                    private void {|SST1440:Other|}() { }

                    public void Source(int x) { }

                    public int this[int index] => index;

                    public void Probe()
                    {
                        _ = Source;
                        _ = this[Source];
                        Accept(Source, 1);
                        _ = new Box(Source);
                        this.Accept(Source);
                        Accept(Source);
                    }

                    public void Accept(int value) { _ = value; }

                    public void Accept(int first, int second) { _ = first + second; }
                }

                public sealed class Box
                {
                    public Box(int value) { _ = value; }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
