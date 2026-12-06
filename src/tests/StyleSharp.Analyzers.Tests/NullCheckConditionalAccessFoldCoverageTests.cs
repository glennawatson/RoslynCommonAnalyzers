// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2285FoldNullCheckIntoConditionalAccessAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the shape and language gates behind <see cref="Sst2285FoldNullCheckIntoConditionalAccessAnalyzer"/> (SST2285).</summary>
public class NullCheckConditionalAccessFoldCoverageTests
{
    /// <summary>Verifies a guarded member read is left alone before C# 6 has conditional access.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task GuardOnCSharp5IsCleanAsync()
    {
        var test = new Verify.Test
        {
            TestCode = """
                public class C
                {
                    public bool M(string text)
                    {
                        return text != null && text.Length > 0;
                    }
                }
                """,
        };

        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.CSharp5));
        });

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a right operand that is a bare identifier or not built on the guarded value is left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UseNotBuiltOnTheGuardedValueIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                private static bool _flag;

                public bool M(object value) => value != null && _flag;

                public bool Other(string text, string other) => text != null && other.Length > 0;
            }
            """);

    /// <summary>Verifies a boolean member read through a call or a Value property on a non-nullable type is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GuardedReadThroughCallOrValuePropertyIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class Box
            {
                public bool Value => true;

                public int[] Items => new[] { 1 };

                public object Self => this;
            }

            public class C
            {
                public bool ValueProperty(Box box) => {|SST2285:box != null && box.Value|};

                public bool ThroughCall(string text) => {|SST2285:text != null && text.Trim().Length > 0|};

                public bool ThroughElement(Box box) => {|SST2285:box != null && box.Items[0] > 0|};

                public bool RightMentionsReceiver(Box box) => box != null && box.Self == box;
            }
            """);

    /// <summary>Verifies a method-group member access with a null natural type is left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TypelessMemberUseIsCleanAsync() =>
        new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                public class C
                {
                    public void M(string text)
                    {
                        _ = text != null && text.Trim;
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
