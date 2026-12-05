// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyLogger = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.LoggerCallAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the placeholder location fallback in <see cref="LoggerCallAnalyzer"/>.</summary>
public class LoggerCallAnalyzerCoverageTests
{
    /// <summary>Verifies a raw string template reports the whole literal because its placeholder cannot be mapped.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RawStringTemplateReportsWholeLiteralAsync() => VerifyLogger.VerifyAnalyzerAsync(LoggingTestSource.Wrap(""""
            class C
            {
                void M(ILogger logger)
                {
                    logger.LogInformation({|SST2441:"""{}"""|}, 1);
                }
            }
            """"));
}
