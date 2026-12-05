// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyReturnedFromUsing = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.Sst2423DisposableReturnedFromUsingAnalyzer,
    StyleSharp.Analyzers.Sst2423DisposableReturnedFromUsingCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Unit tests for SST2423 (a disposable owned by a using is returned out of scope).</summary>
public class Sst2423DisposableReturnedFromUsingAnalyzerUnitTest
{
    /// <summary>A custom disposable used by every case.</summary>
    private const string Resource = """

        public sealed class Res : System.IDisposable
        {
            public string Name => string.Empty;

            public void Dispose()
            {
            }
        }
        """;

    /// <summary>A returned using declaration to be fixed.</summary>
    private const string ReturnedUsingSource = """
        public sealed class C
        {
            public Res M()
            {
                using var r = new Res();
                return {|SST2423:r|};
            }
        }
        """ + Resource;

    /// <summary>The method after the fix.</summary>
    private const string ReturnedUsingFixed = """
        public sealed class C
        {
            public Res M()
            {
                var r = new Res();
                return r;
            }
        }
        """ + Resource;

    /// <summary>Verifies returning a using-declaration local is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UsingDeclarationReturnReportedAsync() =>
        VerifyReturnedFromUsing.VerifyAnalyzerAsync(
            """
            public sealed class C
            {
                public Res M()
                {
                    using var r = new Res();
                    return {|SST2423:r|};
                }
            }
            """ + Resource);

    /// <summary>Verifies returning a using-statement local is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UsingStatementReturnReportedAsync() =>
        VerifyReturnedFromUsing.VerifyAnalyzerAsync(
            """
            public sealed class C
            {
                public Res M()
                {
                    using (var r = new Res())
                    {
                        return {|SST2423:r|};
                    }
                }
            }
            """ + Resource);

    /// <summary>Verifies a using local returned inside a tuple is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UsingLocalInTupleReportedAsync() =>
        VerifyReturnedFromUsing.VerifyAnalyzerAsync(
            """
            public sealed class C
            {
                public (Res, int) M()
                {
                    using var r = new Res();
                    return ({|SST2423:r|}, 1);
                }
            }
            """ + Resource);

    /// <summary>Verifies a using local yielded out of an iterator is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UsingLocalYieldReturnedReportedAsync() =>
        VerifyReturnedFromUsing.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public sealed class C
            {
                public IEnumerable<Res> M()
                {
                    using var r = new Res();
                    yield return {|SST2423:r|};
                }
            }
            """ + Resource);

    /// <summary>Verifies returning a member of the local, rather than the local, is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ReturningAMemberIsCleanAsync() =>
        VerifyReturnedFromUsing.VerifyAnalyzerAsync(
            """
            public sealed class C
            {
                public string M()
                {
                    using var r = new Res();
                    return r.Name;
                }
            }
            """ + Resource);

    /// <summary>Verifies a callback that returns a captured using local is not reported; it exits the callback, not the scope.</summary>
    /// <param name="callback">The callback expression or local function passed to <c>Use</c>.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("() => { _ = r.Name; return r; }")]
    [Arguments("delegate { return r; }")]
    [Arguments("Borrow")]
    public Task CallbackReturningCapturedLocalIsCleanAsync(string callback) =>
        VerifyReturnedFromUsing.VerifyAnalyzerAsync(
            $$"""
            public sealed class C
            {
                public int M()
                {
                    using var r = new Res();
                    Use({{callback}});
                    return 0;

                    Res Borrow()
                    {
                        return r;
                    }
                }

                private static void Use(System.Func<Res> borrow) => _ = borrow().Name;
            }
            """ + Resource);

    /// <summary>Verifies a using local declared and returned inside the same lambda is still reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UsingLocalReturnedFromItsOwnLambdaIsReportedAsync() =>
        VerifyReturnedFromUsing.VerifyAnalyzerAsync(
            """
            public sealed class C
            {
                public System.Func<Res> M() => () =>
                {
                    using var r = new Res();
                    return {|SST2423:r|};
                };
            }
            """ + Resource);

    /// <summary>Verifies returning a different object is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ReturningADifferentObjectIsCleanAsync() =>
        VerifyReturnedFromUsing.VerifyAnalyzerAsync(
            """
            public sealed class C
            {
                public Res M()
                {
                    using var r = new Res();
                    r.Dispose();
                    return new Res();
                }
            }
            """ + Resource);

    /// <summary>Verifies the fix drops the using to transfer ownership to the caller.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UsingDeclarationFixedByTransferringOwnershipAsync() =>
        VerifyReturnedFromUsing.VerifyCodeFixAsync(ReturnedUsingSource, ReturnedUsingFixed);
}
