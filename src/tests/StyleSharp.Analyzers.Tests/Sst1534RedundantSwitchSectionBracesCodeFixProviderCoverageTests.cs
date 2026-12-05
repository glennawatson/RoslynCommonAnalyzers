// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1534 code fix when a diagnostic no longer matches a braced switch section.</summary>
public class Sst1534RedundantSwitchSectionBracesCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic on something that is not a switch section, or a section it cannot unwrap.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M(int x) { switch (x) { case 1: break; } } }", "case 1:")]
    [Arguments("class C { void M(int x) { switch (x) { case 1: M(x); break; } } }", "case 1:")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1534RedundantSwitchSectionBracesCodeFixProvider>("SST1534", source, target);

    /// <summary>Verifies the fix declines a braced section whose block holds a preprocessor directive.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DirectiveInsideBlockIsDeclinedAsync()
    {
        const string Source = """
                              class C
                              {
                                  void M(int x)
                                  {
                                      switch (x)
                                      {
                                          case 1:
                                          {
                              #if DEBUG
                                              M(x);
                              #endif
                                              break;
                                          }
                                      }
                                  }
                              }
                              """;
        await Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1534RedundantSwitchSectionBracesCodeFixProvider>("SST1534", Source, "case 1:");
    }
}
