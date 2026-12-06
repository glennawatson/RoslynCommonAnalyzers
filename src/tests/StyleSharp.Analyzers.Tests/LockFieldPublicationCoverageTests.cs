// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using VerifyLockTarget = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    StyleSharp.Analyzers.LockTargetAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the publish-once lock field analysis, covering the write shapes that disqualify a field.</summary>
public class LockFieldPublicationCoverageTests
{
    /// <summary>A lockable reference type that defines increment and decrement so the operators can be applied to a field.</summary>
    private const string GateType = """
        sealed class Gate
        {
            public static Gate operator ++(Gate gate) => gate;

            public static Gate operator --(Gate gate) => gate;
        }
        """;

    /// <summary>Verifies an increment or decrement of the field in another partial declaration counts as a write.</summary>
    /// <param name="otherUse">A use of the field in the other file.</param>
    /// <param name="cancellationToken">The test cancellation token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("_gate++;")]
    [Arguments("++_gate;")]
    [Arguments("_gate--;")]
    [Arguments("--_gate;")]
    public async Task OperatorWriteInPartialDeclarationDisqualifiesPublishOnceAsync(string otherUse, CancellationToken cancellationToken)
    {
        var test = new VerifyLockTarget.Test
        {
            TestCode = $$"""
                using System.Threading;

                partial class C
                {
                    private Gate _gate;
                    void Initialize() => LazyInitializer.EnsureInitialized(ref _gate);
                    void Use() { lock ({|SST1904:_gate|}) { } }
                }

                {{GateType}}
                """,
        };
        test.TestState.Sources.Add(("Other.cs", $$"""
            partial class C
            {
                void Other() { {{otherUse}} }
            }
            """));

        await test.RunAsync(cancellationToken);
    }

    /// <summary>Verifies an increment of the field in a type with a single declaration counts as a write.</summary>
    /// <param name="cancellationToken">The test cancellation token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OperatorWriteInSingleDeclarationDisqualifiesPublishOnceAsync(CancellationToken cancellationToken)
    {
        var test = new VerifyLockTarget.Test
        {
            TestCode = $$"""
                using System.Threading;

                class C
                {
                    private Gate _gate;
                    void Initialize() => LazyInitializer.EnsureInitialized(ref _gate);
                    void Bump() { _gate++; }
                    void Use() { lock ({|SST1904:_gate|}) { } }
                }

                {{GateType}}
                """,
        };

        await test.RunAsync(cancellationToken);
    }

    /// <summary>Verifies reads that reach the field through a null-conditional access are not writes.</summary>
    /// <param name="otherUse">A read of the field in the other file.</param>
    /// <param name="cancellationToken">The test cancellation token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("C other = this; _ = other?._gate;")]
    [Arguments("_ = _gate?.ToString();")]
    [Arguments("_ = (_gate);")]
    [Arguments("_ = _gate is null;")]
    public async Task NullConditionalReadIsNotAWriteAsync(string otherUse, CancellationToken cancellationToken)
    {
        var test = new VerifyLockTarget.Test
        {
            TestCode = """
                using System.Threading;

                partial class C
                {
                    private object _gate;
                    void Initialize() => LazyInitializer.EnsureInitialized(ref _gate);
                    void Use() { lock (_gate) { } }
                }
                """,
        };
        test.TestState.Sources.Add(("Other.cs", $$"""
            partial class C
            {
                void Other() { {{otherUse}} }
            }
            """));

        await test.RunAsync(cancellationToken);
    }

    /// <summary>Verifies non-write unary operators, non-Volatile ref helpers, and unresolved field writes are handled.</summary>
    /// <param name="cancellationToken">The test cancellation token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NonVolatileRefCallAndUnresolvedReceiverAreHandledAsync(CancellationToken cancellationToken)
    {
        var test = new VerifyLockTarget.Test
        {
            CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None,
            TestCode = """
                using System.Runtime.CompilerServices;
                using System.Threading;

                class C
                {
                    private object _gate;
                    void Initialize()
                    {
                        LazyInitializer.EnsureInitialized(ref _gate);
                        _ = !_gate;
                        missing._gate = null;
                        _ = Unsafe.IsNullRef(in _gate);
                    }

                    void Use() { lock ({|SST1904:_gate|}) { } }
                }
                """,
        };

        await test.RunAsync(cancellationToken);
    }
}
