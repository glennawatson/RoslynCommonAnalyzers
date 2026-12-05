// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using VerifyEmptyFinally = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.Sst2466EmptyFinallyClauseAnalyzer,
    StyleSharp.Analyzers.Sst2466EmptyFinallyClauseCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2466 code fix for a try statement that is an embedded statement.</summary>
public class Sst2466EmptyFinallyClauseCodeFixProviderCoverageTests
{
    /// <summary>Verifies an embedded try with no catch is replaced by its block.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task EmbeddedTryWithNoCatchBecomesItsBlockAsync()
    {
        const string Source = """
                              using System;

                              internal class C
                              {
                                  public void M(bool flag)
                                  {
                                      if (flag)
                                          try
                                          {
                                              Console.WriteLine(1);
                                          }
                                          {|SST2466:finally|}
                                          {
                                          }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   using System;

                                   internal class C
                                   {
                                       public void M(bool flag)
                                       {
                                           if (flag)
                                               {
                                                   Console.WriteLine(1);
                                               }
                                       }
                                   }
                                   """;
        await VerifyEmptyFinally.VerifyCodeFixAsync(Source, FixedSource);
    }
}
