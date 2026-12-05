// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyStaticWrite = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2402StaticFieldWrittenInConstructorAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers assignment target shapes in <see cref="Sst2402StaticFieldWrittenInConstructorAnalyzer"/>.</summary>
public class Sst2402StaticFieldWrittenInConstructorAnalyzerCoverageTests
{
    /// <summary>Verifies targets that cannot be a static field are ignored, and a conditional write is still reported.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task NonStaticTargetsAreIgnoredAsync()
    {
        const string Source = """
            public class C
            {
                public static int X;
                public static int Y;
                [System.ThreadStatic]
                public static int T;
                public int Inst;
                public int[] Items = new int[1];

                public C(bool flag)
                {
                    this.Inst = 1;
                    Items[0] = 2;
                    T = 3;
                    var X = 1;
                    X = 2;
                    System.Console.WriteLine(X);
                    if (flag)
                    {
                        {|SST2402:Y|} = 1;
                    }
                }
            }
            """;
        var test = new VerifyStaticWrite.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
