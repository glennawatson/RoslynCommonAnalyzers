// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynCommon.Analyzers.Tests;

using VerifyForwardProvider = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2804ForwardTimeProviderToDelayAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2804 provider selection and delay overload filtering.</summary>
public class Sst2804ForwardTimeProviderToDelayAnalyzerCoverageTests
{
    /// <summary>A method with two providers, so no single provider can be chosen.</summary>
    private const string TwoProvidersSource = """
        using System;
        using System.Threading.Tasks;

        class C
        {
            Task Wait(TimeSpan delay, TimeProvider first, TimeProvider second) => Task.Delay(delay);
        }
        """;

    /// <summary>A method whose provider parameter is nullable.</summary>
    private const string NullableProviderSource = """
        #nullable enable
        using System;
        using System.Threading.Tasks;

        class C
        {
            Task Wait(TimeSpan delay, TimeProvider? time) => Task.Delay(delay);
        }
        """;

    /// <summary>A method that calls a delay method declared on an unrelated type.</summary>
    private const string UnrelatedDelaySource = """
        using System;
        using System.Threading.Tasks;

        static class Other
        {
            public static Task Delay(TimeSpan delay) => Task.CompletedTask;
        }

        class C
        {
            Task Wait(TimeSpan delay, TimeProvider time) => Other.Delay(delay);
        }
        """;

    /// <summary>A method that calls the millisecond delay overload, which has no provider form.</summary>
    private const string MillisecondDelaySource = """
        using System;
        using System.Threading.Tasks;

        class C
        {
            Task Wait(int milliseconds, TimeProvider time) => Task.Delay(milliseconds);
        }
        """;

    /// <summary>A field initializer that has no provider in scope.</summary>
    private const string FieldInitializerSource = """
        using System;
        using System.Threading.Tasks;

        class C
        {
            static readonly Task Pending = Task.Delay(TimeSpan.Zero);
        }
        """;

    /// <summary>A method whose only provider parameter is an out parameter, which carries no provider in.</summary>
    private const string OutParameterSource = """
        using System;
        using System.Threading.Tasks;

        class C
        {
            Task Wait(TimeSpan delay, out TimeProvider time)
            {
                time = TimeProvider.System;
                return Task.Delay(delay);
            }
        }
        """;

    /// <summary>Overload shapes and custom TimeProvider/Task shapes that must remain clean.</summary>
    private const string CustomOverloadsAndProvidersSource = """
        using System;
        using System.Threading;
        using System.Threading.Tasks;

        namespace System
        {
            public static class Outer
            {
                public sealed class TimeProvider
                {
                }
            }
        }

        namespace Custom
        {
            public sealed class TimeProvider
            {
            }
        }

        namespace System.Threading.Tasks
        {
            public sealed class CustomTaskHost
            {
                public void Delay(TimeSpan delay)
                {
                }
            }
        }

        class C
        {
            Task AlreadyForwarded(TimeSpan delay, TimeProvider time, CancellationToken token)
            {
                _ = Task.Delay(delay, time);
                return Task.Delay(delay, time, token);
            }

            Task NestedProvider(TimeSpan delay, System.Outer.TimeProvider nested) => Task.Delay(delay);

            Task CustomProvider(TimeSpan delay, Custom.TimeProvider custom) => Task.Delay(delay);

            void InstanceDelay(TimeSpan delay, TimeProvider time, CustomTaskHost host) => host.Delay(delay);
        }
        """;

    /// <summary>Checks sources that must not be reported.</summary>
    /// <param name="source">The source expected to produce no diagnostics.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments(TwoProvidersSource)]
    [Arguments(NullableProviderSource)]
    [Arguments(UnrelatedDelaySource)]
    [Arguments(MillisecondDelaySource)]
    [Arguments(FieldInitializerSource)]
    [Arguments(OutParameterSource)]
    [Arguments(CustomOverloadsAndProvidersSource)]
    public Task UnmatchedShapesAreCleanAsync(string source, CancellationToken cancellationToken) =>
        new VerifyForwardProvider.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(cancellationToken);

    /// <summary>Checks a runtime whose <c>Task.Delay</c> has no <c>TimeProvider</c> overload stays clean.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task TaskWithoutTimeProviderOverloadIsCleanAsync()
    {
        const string Source = """
            namespace System
            {
                public struct TimeSpan { }
                public abstract class TimeProvider { }
            }

            namespace System.Threading
            {
                public struct CancellationToken { }
            }

            namespace System.Threading.Tasks
            {
                public class Task
                {
                    public int Flag;
                    public static Task Delay() => new Task();
                    public static Task Delay(System.TimeSpan delay) => new Task();
                    public static Task Delay(System.TimeSpan delay, int wrongSecond) => new Task();
                    public static Task Delay(int wrongFirst, System.TimeProvider provider) => new Task();
                    public static Task Delay(System.TimeSpan delay, System.TimeProvider provider, int wrongThird) => new Task();
                    private static Task Delay(System.TimeSpan delay, System.TimeProvider provider, bool hidden) => new Task();
                }
            }

            class C
            {
                System.Threading.Tasks.Task Wait(System.TimeSpan delay, System.TimeProvider time) =>
                    System.Threading.Tasks.Task.Delay(delay);
            }
            """;
        var tree = CSharpSyntaxTree.ParseText(Source);
        var compilation = CSharpCompilation.Create(
            nameof(TaskWithoutTimeProviderOverloadIsCleanAsync),
            [tree],
            [RuntimeMetadataReferences.CoreLibrary]);
        var diagnostics = await compilation
            .WithAnalyzers([new Sst2804ForwardTimeProviderToDelayAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(CancellationToken.None);
        await Assert.That(diagnostics).IsEmpty();
    }
}
