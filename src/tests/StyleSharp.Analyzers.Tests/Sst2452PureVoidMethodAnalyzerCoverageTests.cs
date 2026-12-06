// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyPureVoid = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2452PureVoidMethodAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2452 return type and attribute binding shapes.</summary>
public class Sst2452PureVoidMethodAnalyzerCoverageTests
{
    /// <summary>Checks a fully qualified bare task return type is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task QualifiedTaskReturnTypeIsReportedAsync() =>
        VerifyPureVoid.VerifyAnalyzerAsync("""
            using System.Diagnostics.Contracts;

            class C
            {
                [{|SST2452:Pure|}]
                public System.Threading.Tasks.Task M() => System.Threading.Tasks.Task.CompletedTask;
            }
            """);

    /// <summary>Checks an alias-qualified task type that is not the runtime task is clean.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AliasQualifiedLookalikeTaskIsCleanAsync() =>
        VerifyPureVoid.VerifyAnalyzerAsync("""
            using System.Diagnostics.Contracts;

            public class Task
            {
            }

            class C
            {
                [Pure]
                public global::Task M() => new Task();
            }
            """);

    /// <summary>Checks a generic task, which carries a result, is clean.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GenericTaskReturnTypeIsCleanAsync() =>
        VerifyPureVoid.VerifyAnalyzerAsync("""
            using System.Diagnostics.Contracts;

            class C
            {
                [Pure]
                public System.Threading.Tasks.Task<int> M() => System.Threading.Tasks.Task.FromResult(1);
            }
            """);

    /// <summary>Checks pure attributes declared outside System.Diagnostics.Contracts are ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LookalikePureAttributesAreCleanAsync() =>
        VerifyPureVoid.VerifyAnalyzerAsync("""
            namespace Contracts
            {
                public sealed class PureAttribute : System.Attribute
                {
                }
            }

            namespace Foo.Contracts
            {
                public sealed class PureAttribute : System.Attribute
                {
                }
            }

            namespace Foo.Diagnostics.Contracts
            {
                public sealed class PureAttribute : System.Attribute
                {
                }
            }

            namespace Outer.System.Diagnostics.Contracts
            {
                public sealed class PureAttribute : global::System.Attribute
                {
                }
            }

            class C
            {
                [global::Contracts.Pure]
                public void First()
                {
                }

                [global::Foo.Contracts.Pure]
                public void Second()
                {
                }

                [global::Foo.Diagnostics.Contracts.Pure]
                public void Third()
                {
                }

                [global::Outer.System.Diagnostics.Contracts.Pure]
                public void Fourth()
                {
                }
            }
            """);

    /// <summary>Checks a pure void method with a ref parameter is clean and with an out parameter is clean.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ResultCarryingParametersAreCleanAsync() =>
        VerifyPureVoid.VerifyAnalyzerAsync("""
            using System.Diagnostics.Contracts;

            class C
            {
                [Pure]
                public void WithRef(ref int value)
                {
                    value = 1;
                }

                [Pure]
                public void WithOut(out int value)
                {
                    value = 1;
                }
            }

            class Generic<Task>
            {
                [Pure]
                public Task ReturnsTypeParameterNamedTask() => default;
            }
            """);

    /// <summary>Checks an unbound <c>[Pure]</c> attribute under error recovery is ignored.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task UnboundPureAttributeIsCleanAsync()
    {
        const string Source = """
            class C
            {
                [Pure]
                public void M()
                {
                }
            }
            """;
        var test = new VerifyPureVoid.Test { CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
