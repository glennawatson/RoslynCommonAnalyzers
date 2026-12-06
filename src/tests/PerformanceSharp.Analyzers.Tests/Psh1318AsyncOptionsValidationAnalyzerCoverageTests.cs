// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1318AsyncOptionsValidationAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the type and body gates in <see cref="Psh1318AsyncOptionsValidationAnalyzer"/>.</summary>
public class Psh1318AsyncOptionsValidationAnalyzerCoverageTests
{
    /// <summary>Stand-in options-validation interfaces, which live outside the base class library.</summary>
    private const string OptionsApi = """
        #nullable enable
        using Microsoft.Extensions.Options;
        using System.Threading.Tasks;

        namespace Microsoft.Extensions.Options
        {
            public class ValidateOptionsResult
            {
                public static readonly ValidateOptionsResult Success = new ValidateOptionsResult();
            }

            public interface IValidateOptions<TOptions>
                where TOptions : class
            {
                ValidateOptionsResult Validate(string? name, TOptions options);
            }

            public interface IAsyncValidateOptions<TOptions>
                where TOptions : class
            {
                ValueTask<ValidateOptionsResult> ValidateAsync(string? name, TOptions options);
            }
        }

        public class MyOptions
        {
        }

        public class ResultHolder
        {
            public bool Result => true;
        }


        """;

    /// <summary>Verifies a blocking <c>Validate</c> method is left alone when the options interfaces are not referenced.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ValidateWithoutOptionsInterfacesIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Threading.Tasks;

            public class Validator
            {
                public void Validate()
                {
                    Task.Delay(1).Wait();
                }
            }
            """);

    /// <summary>Verifies a <c>Validate</c> method on a type that does not implement the options interface is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ValidateOnUnrelatedTypeIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            OptionsApi + """
            public class Unrelated
            {
                public void Validate()
                {
                    Task.Delay(1).Wait();
                }
            }
            """);

    /// <summary>Verifies a validator that never blocks is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonBlockingValidatorIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            OptionsApi + """
            public class MyValidator : IValidateOptions<MyOptions>
            {
                public ValidateOptionsResult Validate(string? name, MyOptions options) => ValidateOptionsResult.Success;
            }
            """);

    /// <summary>Verifies a validator whose member named like a wait is not a task wait is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ResultPropertyOnNonTaskIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            OptionsApi + """
            public class MyValidator : IValidateOptions<MyOptions>
            {
                public ValidateOptionsResult Validate(string? name, MyOptions options)
                {
                    var holder = new ResultHolder();
                    return holder.Result ? ValidateOptionsResult.Success : ValidateOptionsResult.Success;
                }
            }
            """);

    /// <summary>Verifies the blocking wait names match exactly, including names of the same length that are not waits.</summary>
    /// <param name="name">The method name.</param>
    /// <param name="expected">Whether the name is a blocking wait.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("GetResult", true)]
    [Arguments("Wait", true)]
    [Arguments("WaitAll", true)]
    [Arguments("WaitAny", true)]
    [Arguments("RunSynchronously", true)]
    [Arguments("", false)]
    [Arguments("Wail", false)]
    [Arguments("Bait", false)]
    [Arguments("WaitOne", false)]
    [Arguments("WaitAlL", false)]
    [Arguments("WaitAnY", false)]
    [Arguments("GetResulT", false)]
    [Arguments("SetResult", false)]
    [Arguments("RunSynchronouslY", false)]
    [Arguments("Run", false)]
    public async Task BlockingWaitNamesMatchExactlyAsync(string name, bool expected) =>
        await Assert.That(Psh1318AsyncOptionsValidationAnalyzer.IsBlockingWaitMethodName(name)).IsEqualTo(expected);
}
