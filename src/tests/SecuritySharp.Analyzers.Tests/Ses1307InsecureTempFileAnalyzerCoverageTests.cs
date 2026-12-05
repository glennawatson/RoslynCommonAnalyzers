// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;
using AnalyzeTempFile = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1307InsecureTempFileAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the already-resolved path-type read of <see cref="Ses1307InsecureTempFileAnalyzer"/>.</summary>
public class Ses1307InsecureTempFileAnalyzerCoverageTests
{
    /// <summary>Verifies many calls in one compilation are all reported, so later calls read the cached path type.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task EveryCallInTheCompilationIsReportedAsync()
    {
        const string Source =
            """
            using System.IO;

            public class C
            {
                public string A() => {|SES1307:Path.GetTempFileName()|};

                public string B() => {|SES1307:Path.GetTempFileName()|};

                public string D() => {|SES1307:Path.GetTempFileName()|};

                public string E() => {|SES1307:Path.GetTempFileName()|};

                public string F() => {|SES1307:Path.GetTempFileName()|};

                public string G() => {|SES1307:Path.GetTempFileName()|};
            }

            public class D2
            {
                public string A() => {|SES1307:Path.GetTempFileName()|};

                public string B() => {|SES1307:Path.GetTempFileName()|};

                public string D() => {|SES1307:Path.GetTempFileName()|};

                public string E() => {|SES1307:Path.GetTempFileName()|};
            }
            """;
        var test = new AnalyzeTempFile.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = Source };

        await test.RunAsync(CancellationToken.None);
    }
}
