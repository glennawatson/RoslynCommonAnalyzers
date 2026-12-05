// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the call-shape check in <see cref="Psh1419PreferBuiltInTimeZoneAnalyzer"/>.</summary>
public class Psh1419PreferBuiltInTimeZoneAnalyzerCoverageTests
{
    /// <summary>Verifies only a single-argument call to the converter method has the rewritable shape.</summary>
    /// <param name="expression">The invocation to classify.</param>
    /// <param name="expected">Whether the shape is rewritable.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("TimeZoneConverter.TZConvert.GetTimeZoneInfo(id)", true)]
    [Arguments("GetTimeZoneInfo(id)", true)]
    [Arguments("TimeZoneConverter.TZConvert.GetTimeZoneInfo(id, other)", false)]
    [Arguments("TimeZoneConverter.TZConvert.GetTimeZoneInfo()", false)]
    [Arguments("TimeZoneConverter.TZConvert.IanaToWindows(id)", false)]
    public async Task OnlySingleArgumentGetTimeZoneInfoHasTheRewritableShapeAsync(string expression, bool expected)
    {
        var invocation = (InvocationExpressionSyntax)SyntaxFactory.ParseExpression(expression);

        var result = Psh1419PreferBuiltInTimeZoneAnalyzer.IsGetTimeZoneInfoInvocation(invocation);

        await Assert.That(result).IsEqualTo(expected);
    }
}
