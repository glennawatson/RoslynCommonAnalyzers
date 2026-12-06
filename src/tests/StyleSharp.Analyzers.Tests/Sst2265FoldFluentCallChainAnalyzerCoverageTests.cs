// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyFluentChain = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2265FoldFluentCallChainAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for member-access receivers in <see cref="Sst2265FoldFluentCallChainAnalyzer"/>.</summary>
public class Sst2265FoldFluentCallChainAnalyzerCoverageTests
{
    /// <summary>Verifies a run of fluent calls on a member-access receiver is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MemberAccessReceiverRunIsReportedAsync() => VerifyFluentChain.VerifyAnalyzerAsync(
            """
            using System.Text;

            internal class Holder
            {
                public StringBuilder Sb = new StringBuilder();
            }

            internal class C
            {
                public void M(Holder holder)
                {
                    {|SST2265:holder.Sb|}.Append("a");
                    holder.Sb.Append("b");
                }
            }
            """);

    /// <summary>Verifies a receiver that is a call result is not treated as pure.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InvocationReceiverIsCleanAsync() => VerifyFluentChain.VerifyAnalyzerAsync(
            """
            using System.Text;

            internal class C
            {
                public StringBuilder Get() => new StringBuilder();

                public void M()
                {
                    Get().Append("a");
                    Get().Append("b");
                }
            }
            """);

    /// <summary>Verifies a pointer member-access receiver is not treated as a pure dot-access chain.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PointerMemberAccessReceiverIsCleanAsync() =>
        new VerifyFluentChain.Test
        {
            CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None,
            TestCode = """
                using System.Text;

                internal struct NativeHolder
                {
                    public StringBuilder Builder;
                }

                internal class C
                {
                    public unsafe void M(NativeHolder* holder)
                    {
                        holder->Builder.Append("a");
                        holder->Builder.Append("b");
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
