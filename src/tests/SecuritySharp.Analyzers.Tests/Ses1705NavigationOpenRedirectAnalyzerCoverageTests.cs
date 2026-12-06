// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeNavigation = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1705NavigationOpenRedirectAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the constant URL classification of <see cref="Ses1705NavigationOpenRedirectAnalyzer"/>.</summary>
public class Ses1705NavigationOpenRedirectAnalyzerCoverageTests
{
    /// <summary>The navigation manager stub the rule gates on.</summary>
    private const string NavigationStub = """


                                          namespace Microsoft.AspNetCore.Components
                                          {
                                              public abstract class NavigationManager
                                              {
                                                  public void NavigateTo(string uri)
                                                  {
                                                  }
                                              }
                                          }
                                          """;

    /// <summary>Verifies only ASCII letters start a URI scheme, checked at each range edge.</summary>
    /// <param name="value">The character to test.</param>
    /// <param name="expected">Whether it may start a scheme.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments('a', true)]
    [Arguments('z', true)]
    [Arguments('A', true)]
    [Arguments('Z', true)]
    [Arguments('`', false)]
    [Arguments('{', false)]
    [Arguments('@', false)]
    [Arguments('[', false)]
    public async Task OnlyLettersStartASchemeAsync(char value, bool expected) =>
        await Assert.That(Ses1705NavigationOpenRedirectAnalyzer.IsSchemeFirstChar(value)).IsEqualTo(expected);

    /// <summary>Verifies the characters allowed inside a URI scheme, checked at each range edge.</summary>
    /// <param name="value">The character to test.</param>
    /// <param name="expected">Whether it may appear in a scheme.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments('a', true)]
    [Arguments('0', true)]
    [Arguments('9', true)]
    [Arguments('+', true)]
    [Arguments('-', true)]
    [Arguments('.', true)]
    [Arguments('/', false)]
    [Arguments(':', false)]
    [Arguments(',', false)]
    [Arguments('*', false)]
    public async Task SchemeCharactersAreLettersDigitsAndThreeSymbolsAsync(char value, bool expected) =>
        await Assert.That(Ses1705NavigationOpenRedirectAnalyzer.IsSchemeChar(value)).IsEqualTo(expected);

    /// <summary>Verifies constants that cannot leave the origin are left alone.</summary>
    /// <param name="url">The constant target text, as it appears inside a string literal.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("")]
    [Arguments("/home")]
    [Arguments("path/with:colon")]
    [Arguments("1abc:x")]
    [Arguments("plain")]
    [Arguments("a b:c")]
    [Arguments("#fragment")]
    public Task SameOriginConstantIsSilentAsync(string url) =>
        VerifyAsync(
            $$"""
            using Microsoft.AspNetCore.Components;

            public class Page : NavigationManager
            {
                public void Go() => NavigateTo("{{url}}");
            }
            """);

    /// <summary>Verifies constants that leave the origin are reported.</summary>
    /// <param name="url">The constant target text, as it appears inside a string literal.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("https://example.com")]
    [Arguments("//example.com")]
    [Arguments("javascript:alert(1)")]
    [Arguments("a+b-c.d:x")]
    public Task OffOriginConstantIsReportedAsync(string url) =>
        VerifyAsync(
            $$"""
            using Microsoft.AspNetCore.Components;

            public class Page : NavigationManager
            {
                public void Go() => NavigateTo({|SES1705:"{{url}}"|});
            }
            """);

    /// <summary>Verifies a parenthesized call to an unlisted validator is still reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ParenthesizedUnlistedCallIsReportedAsync() =>
        VerifyAsync(
            """
            using Microsoft.AspNetCore.Components;

            public class Page : NavigationManager
            {
                public void Go(string target) => NavigateTo({|SES1705:(Clean(target))|});

                private static string Clean(string value) => value;
            }
            """);

    /// <summary>Runs an analyzer-only verification with the stub appended.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeNavigation.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source + NavigationStub };

        await test.RunAsync(CancellationToken.None);
    }
}
