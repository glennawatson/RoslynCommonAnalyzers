// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the wording, list intersection and nonce grammar of <see cref="ContentSecurityPolicyParser"/>.</summary>
public class ContentSecurityPolicyParserCoverageTests
{
    /// <summary>The number of independent permissions the parser describes.</summary>
    private const int PermissionCount = (int)ContentSecurityPolicyParser.Permission.Count;

    /// <summary>Verifies the base64 and base64url data characters, checked at each range edge.</summary>
    /// <param name="character">The character to classify.</param>
    /// <param name="expected">Whether it is a base64 data character.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments('A', true)]
    [Arguments('Z', true)]
    [Arguments('a', true)]
    [Arguments('z', true)]
    [Arguments('0', true)]
    [Arguments('9', true)]
    [Arguments('+', true)]
    [Arguments('/', true)]
    [Arguments('-', true)]
    [Arguments('_', true)]
    [Arguments('@', false)]
    [Arguments('[', false)]
    [Arguments('`', false)]
    [Arguments('{', false)]
    [Arguments(':', false)]
    [Arguments('=', false)]
    [Arguments('*', false)]
    [Arguments(',', false)]
    public async Task Base64CharactersAreClassifiedAsync(char character, bool expected) =>
        await Assert.That(ContentSecurityPolicyParser.IsBase64Character(character)).IsEqualTo(expected);

    /// <summary>Verifies every permission has distinct enforced and report-only wording.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task EveryPermissionHasEnforcedAndReportOnlyWordingAsync()
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < PermissionCount; index++)
        {
            var permission = (ContentSecurityPolicyParser.Permission)index;
            var enforced = ContentSecurityPolicyParser.DescribePermission(permission, reportOnly: false);
            var reportOnly = ContentSecurityPolicyParser.DescribePermission(permission, reportOnly: true);

            await Assert.That(reportOnly).Contains("(report-only policy)");
            await Assert.That(enforced).DoesNotContain("report-only");
            await Assert.That(seen.Add(enforced)).IsTrue();
            await Assert.That(seen.Add(reportOnly)).IsTrue();
        }
    }

    /// <summary>Verifies a policy list that restricts every permission in its first policy reports nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ListThatRestrictsEveryPermissionIsCleanAsync()
    {
        var violation = ContentSecurityPolicyParser.FindViolation(
            "script-src 'self'; style-src 'self'; object-src 'self'; base-uri 'self', script-src 'unsafe-inline'");

        await Assert.That(violation).IsNull();
    }

    /// <summary>Verifies a policy list names the directive that supplies the surviving permission.</summary>
    /// <param name="directive">The permissive directive, which is also the expected directive name.</param>
    /// <param name="sources">The permissive directive's source list.</param>
    /// <param name="otherPolicy">The second policy in the list, which restricts a different permission.</param>
    /// <param name="permission">The expected permission, as its underlying value.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    /// <remarks>The policy is joined from parts so the test data is not itself a permissive policy literal for SES1515.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("style-src-elem", "'unsafe-inline'", "script-src 'self'", (int)ContentSecurityPolicyParser.Permission.StyleInline)]
    [Arguments("script-src-attr", "'unsafe-inline'", "style-src 'self'", (int)ContentSecurityPolicyParser.Permission.ScriptAttributes)]
    [Arguments("style-src-attr", "'unsafe-inline'", "script-src 'self'", (int)ContentSecurityPolicyParser.Permission.StyleAttributes)]
    [Arguments("object-src", "*", "script-src 'self'", (int)ContentSecurityPolicyParser.Permission.ObjectHosts)]
    [Arguments("base-uri", "*", "script-src 'self'", (int)ContentSecurityPolicyParser.Permission.BaseHosts)]
    public async Task ListNamesTheSupplyingDirectiveAsync(string directive, string sources, string otherPolicy, int permission)
    {
        var violation = ContentSecurityPolicyParser.FindViolation($"{directive} {sources}, {otherPolicy}");

        await Assert.That(violation).IsNotNull();
        await Assert.That(violation!.Value.Directive).IsEqualTo(directive);
        await Assert.That((int)violation.Value.Permission).IsEqualTo(permission);
    }

    /// <summary>Verifies the nonce and hash grammar decides whether unsafe-inline is overridden.</summary>
    /// <param name="source">The source token placed after unsafe-inline.</param>
    /// <param name="overridden">Whether the token is a valid nonce or hash that overrides unsafe-inline.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("'nonce-abcdef'", true)]
    [Arguments("'NONCE-abcdef'", true)]
    [Arguments("'sha256-abcdefgh'", true)]
    [Arguments("'sha384-abcdefgh'", true)]
    [Arguments("'sha512-abcdefgh'", true)]
    [Arguments("'nonce-a+b/c-d_e'", true)]
    [Arguments("'nonce-abcd=='", true)]
    [Arguments("'foo-abcdefg'", false)]
    [Arguments("'nonce-ab!defg'", false)]
    [Arguments("'nonce-abc==='", false)]
    [Arguments("'nonce-ab=cdef'", false)]
    [Arguments("'nonce-======'", false)]
    [Arguments("'nonce-'", false)]
    [Arguments("nonce-abcdefgh", false)]
    [Arguments("'nonce-abcdef", false)]
    public async Task NonceGrammarDecidesOverrideAsync(string source, bool overridden)
    {
        var violation = ContentSecurityPolicyParser.FindViolation($"script-src 'unsafe-inline' {source}");

        await Assert.That(violation is null).IsEqualTo(overridden);
    }
}
