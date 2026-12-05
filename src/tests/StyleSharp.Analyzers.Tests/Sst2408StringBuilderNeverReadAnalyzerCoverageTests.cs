// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyBuilderNeverRead = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2408StringBuilderNeverReadAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers lookalike builder types in <see cref="Sst2408StringBuilderNeverReadAnalyzer"/>.</summary>
public class Sst2408StringBuilderNeverReadAnalyzerCoverageTests
{
    /// <summary>Source declaring builder types in lookalike namespaces and calling each of them.</summary>
    private const string Source = """
            namespace Foo
            {
                public class StringBuilder
                {
                    public void Append(string value)
                    {
                    }
                }
            }

            namespace Text
            {
                public class StringBuilder
                {
                    public void Append(string value)
                    {
                    }
                }
            }

            namespace Other.Text
            {
                public class StringBuilder
                {
                    public void Append(string value)
                    {
                    }
                }
            }

            namespace Mine.System.Text
            {
                public class StringBuilder
                {
                    public void Append(string value)
                    {
                    }
                }
            }

            public class C
            {
                public void M()
                {
                    var a = new Foo.StringBuilder();
                    a.Append("x");
                    var b = new Text.StringBuilder();
                    b.Append("x");
                    var c = new Other.Text.StringBuilder();
                    c.Append("x");
                    var d = new Mine.System.Text.StringBuilder();
                    d.Append("x");
                }
            }
            """;

    /// <summary>Verifies types that share the builder's name but not its namespace are left alone.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task LookalikeBuilderTypesAreCleanAsync()
    {
        var test = new VerifyBuilderNeverRead.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
