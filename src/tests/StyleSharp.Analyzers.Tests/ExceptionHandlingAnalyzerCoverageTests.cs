// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.ExceptionHandlingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the function-boundary branches of <see cref="ExceptionHandlingAnalyzer"/> (SST1429 and SST1430).</summary>
public class ExceptionHandlingAnalyzerCoverageTests
{
    /// <summary>Verifies a throw of the caught variable inside a lambda is not treated as a rethrow.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ThrowInsideLambdaInsideCatchIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public Action M(Exception other)
                {
                    try
                    {
                        return null;
                    }
                    catch (Exception ex)
                    {
                        return () => throw ex;
                    }
                }

                public void N()
                {
                    try
                    {
                    }
                    catch (Exception ex)
                    {
                        Action action = () =>
                        {
                            throw ex;
                        };
                        action();
                    }
                }
            }
            """);

    /// <summary>Verifies a throw of the caught variable inside a local function is not treated as a rethrow.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ThrowInsideLocalFunctionInsideCatchIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public void M()
                {
                    try
                    {
                    }
                    catch (Exception ex)
                    {
                        void Rethrow()
                        {
                            throw ex;
                        }

                        Rethrow();
                    }
                }
            }
            """);

    /// <summary>Verifies a throw of an identifier outside any catch clause is clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ThrowOutsideCatchIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public void M(Exception ex)
                {
                    throw ex;
                }
            }
            """);

    /// <summary>Verifies a throw of the caught variable directly inside the catch is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ThrowOfCaughtVariableIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public void M()
                {
                    try
                    {
                    }
                    catch (Exception ex)
                    {
                        {|SST1430:throw ex;|}
                    }
                }
            }
            """);

    /// <summary>Verifies unnamed catch declarations and shadowed inner-block locals do not report SST1430.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnnamedCatchAndShadowedInnerBlockThrowAreCleanAsync() =>
        new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                using System;

                public class C
                {
                    public void M(Exception other)
                    {
                        try
                        {
                        }
                        catch (InvalidOperationException)
                        {
                            throw other;
                        }

                        try
                        {
                        }
                        catch (Exception ex)
                        {
                            {
                                Exception ex = other;
                                throw ex;
                            }
                        }
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
