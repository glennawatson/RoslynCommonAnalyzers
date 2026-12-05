// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyLogger = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2601LoggerMemberNamingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the logger member naming rule (SST2601) where the type only looks like a logger.</summary>
public class Sst2601LoggerMemberNamingAnalyzerCoverageTests
{
    /// <summary>Verifies a property whose type is named like the logger but is another type is not checked.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PropertyOfLookAlikeLoggerTypeIsCleanAsync() =>
        VerifyLogger.VerifyAnalyzerAsync(LoggingTestSource.Wrap(
            """
            namespace Mine
            {
                public interface ILogger { }

                public sealed class C
                {
                    private ILogger badName { get; } = default!;
                }
            }
            """));

    /// <summary>Verifies a property of the real logger type with a wrong name is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PrivateInstancePropertyWithWrongNameIsReportedAsync() =>
        VerifyLogger.VerifyAnalyzerAsync(LoggingTestSource.Wrap(
            """
            public sealed class C
            {
                private ILogger {|SST2601:badName|} { get; } = default!;
            }
            """));
}
