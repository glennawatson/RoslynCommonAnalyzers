// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1401SealAttributeTypesAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the base-type walk in <see cref="Psh1401SealAttributeTypesAnalyzer"/>.</summary>
public class Psh1401SealAttributeTypesAnalyzerCoverageTests
{
    /// <summary>Verifies a class whose base chain never reaches <c>System.Attribute</c> is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ClassDerivingFromNonAttributeBaseIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class Base
            {
            }

            public class Derived : Base
            {
            }
            """);

    /// <summary>Verifies a class that derives from an attribute through an intermediate attribute is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ClassDerivingFromAttributeThroughIntermediateIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public abstract class BaseAttribute : System.Attribute
            {
            }

            public class {|PSH1401:MarkerAttribute|} : BaseAttribute
            {
            }
            """);
}
