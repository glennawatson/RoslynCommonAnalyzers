// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Fuzzes the SES1504 to SES1513 web hardening analyzers with generated programs.</summary>
/// <remarks>
/// The fuzz compilation references only the .NET platform, so the ASP.NET Core types most of these rules look for
/// are absent. The snippets use look-alike types with the same member names, which exercises the early exits and
/// the shapes the rules must ignore. SES1509 and SES1516 work on the regular expression types in the platform and fire for real.
/// </remarks>
public class WebHardeningRulesSes1504ToSes1513FuzzTests
{
    /// <summary>The analyzers under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Ses1504SameSiteNoneWithoutSecureAnalyzer),
            typeof(Ses1505RequestBodySizeLimitRemovalAnalyzer),
            typeof(Ses1507ConflictingAnonymousAuthorizationAnalyzer),
            typeof(RegexMatchTimeoutAnalyzer),
            typeof(Ses1510NonConstantControllerRedirectAnalyzer),
            typeof(Ses1511ForwardedHeadersTrustBoundaryRemovalAnalyzer),
            typeof(Ses1512SensitiveFrameworkDiagnosticsAnalyzer),
            typeof(Ses1513DiscardedAuthorizationResultAnalyzer),
        ],
        []);

    /// <summary>Class members aimed at SES1504 to SES1513.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public enum SameSiteMode#
        {
            Unspecified,
            None,
            Lax,
            Strict,
        }

        public enum CookieSecurePolicy#
        {
            SameAsRequest,
            Always,
            None,
        }

        public sealed class CookieOptions#
        {
            public SameSiteMode# SameSite { get; set; }

            public bool Secure { get; set; }
        }

        public sealed class CookieBuilder#
        {
            public SameSiteMode# SameSite { get; set; }

            public CookieSecurePolicy# SecurePolicy { get; set; }
        }

        public CookieOptions# InsecureCookie#() => new CookieOptions# { SameSite = SameSiteMode#.None };

        public CookieOptions# ExplicitlyInsecureCookie#() => new CookieOptions# { SameSite = SameSiteMode#.None, Secure = false };

        public CookieOptions# SecureCookie#() => new CookieOptions# { SameSite = SameSiteMode#.None, Secure = true };

        public CookieOptions# DynamicCookie#(bool secure) => new CookieOptions# { SameSite = SameSiteMode#.None, Secure = secure };

        public CookieOptions# LaxCookie#() => new CookieOptions# { SameSite = SameSiteMode#.Lax };

        public CookieBuilder# InsecureBuilder#() => new CookieBuilder# { SameSite = SameSiteMode#.None };

        public CookieBuilder# NoPolicyBuilder#() => new CookieBuilder# { SameSite = SameSiteMode#.None, SecurePolicy = CookieSecurePolicy#.None };

        public CookieBuilder# AlwaysBuilder#() => new CookieBuilder# { SameSite = SameSiteMode#.None, SecurePolicy = CookieSecurePolicy#.Always };

        public CookieBuilder# SameAsRequestBuilder#() => new CookieBuilder# { SameSite = SameSiteMode#.None, SecurePolicy = CookieSecurePolicy#.SameAsRequest };
        """,
        """
        public sealed class DisableRequestSizeLimit#Attribute : Attribute
        {
        }

        public sealed class KestrelServerLimits#
        {
            public long? MaxRequestBodySize { get; set; }
        }

        public interface IHttpMaxRequestBodySizeFeature#
        {
            long? MaxRequestBodySize { get; set; }
        }

        [DisableRequestSizeLimit#]
        public void UnlimitedAction#()
        {
        }

        public void RemoveLimit#(KestrelServerLimits# limits) => limits.MaxRequestBodySize = null;

        public void RemoveFeatureLimit#(IHttpMaxRequestBodySizeFeature# feature) => feature.MaxRequestBodySize = null;

        public KestrelServerLimits# RemoveInInitializer#() => new KestrelServerLimits# { MaxRequestBodySize = null };

        public void SetLimit#(KestrelServerLimits# limits) => limits.MaxRequestBodySize = 1024;
        """,
        """
        public sealed class Authorize#Attribute : Attribute
        {
            public string? Policy { get; set; }
        }

        public sealed class AllowAnonymous#Attribute : Attribute
        {
        }

        [Authorize#]
        [AllowAnonymous#]
        public void ConflictingAction#()
        {
        }

        [Authorize#(Policy = "Admin")]
        public void AuthorizedAction#()
        {
        }

        [AllowAnonymous#]
        public void AnonymousAction#()
        {
        }

        [Authorize#]
        public class SecuredController#
        {
            [AllowAnonymous#]
            public void Login()
            {
            }

            public void Index()
            {
            }
        }

        [Authorize#]
        [AllowAnonymous#]
        public class ConflictingController#
        {
        }
        """,
        """
        public System.Text.RegularExpressions.Regex Nested#() => new("(a+)+");

        public System.Text.RegularExpressions.Regex NestedStar#() => new("(.*)*");

        public System.Text.RegularExpressions.Regex Alternation#() => new("(a|aa)+");

        public System.Text.RegularExpressions.Regex WithOptions#() => new("(a+)+", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        public System.Text.RegularExpressions.Regex WithTimeout#() =>
            new("(a+)+", System.Text.RegularExpressions.RegexOptions.None, TimeSpan.FromSeconds(1));

        public System.Text.RegularExpressions.Regex NonBacktracking#() =>
            new("(a+)+", System.Text.RegularExpressions.RegexOptions.NonBacktracking);

        public System.Text.RegularExpressions.Regex Bounded#() => new("(a+){2,3}");

        public System.Text.RegularExpressions.Regex Simple#() => new(@"(abc)+");

        public System.Text.RegularExpressions.Regex Digits#() => new(@"(\d{4})+");

        public System.Text.RegularExpressions.Regex Dynamic#(string pattern) => new(pattern);

        public System.Text.RegularExpressions.Regex DynamicOptions#(System.Text.RegularExpressions.RegexOptions options) => new("(a+)+", options);
        """,
        """
        public bool StaticIsMatch#(string input) => System.Text.RegularExpressions.Regex.IsMatch(input, "(a+)+");

        public System.Text.RegularExpressions.Match StaticMatch#(string input) => System.Text.RegularExpressions.Regex.Match(input, "(x*)*");

        public System.Text.RegularExpressions.MatchCollection StaticMatches#(string input) => System.Text.RegularExpressions.Regex.Matches(input, "(a|aa)+");

        public string StaticReplace#(string input) => System.Text.RegularExpressions.Regex.Replace(input, "(a+)+", "b");

        public string[] StaticSplit#(string input) => System.Text.RegularExpressions.Regex.Split(input, "(a+)+");

        public int StaticCount#(string input) => System.Text.RegularExpressions.Regex.Count(input, "(a+)+");

        public bool StaticTimeout#(string input) =>
            System.Text.RegularExpressions.Regex.IsMatch(input, "(a+)+", System.Text.RegularExpressions.RegexOptions.None, TimeSpan.FromSeconds(1));

        public bool StaticOptions#(string input) =>
            System.Text.RegularExpressions.Regex.IsMatch(input, "(a+)+", System.Text.RegularExpressions.RegexOptions.NonBacktracking);

        public bool StaticSafe#(string input) => System.Text.RegularExpressions.Regex.IsMatch(input, "a+");

        public bool StaticDynamic#(string input, string pattern) => System.Text.RegularExpressions.Regex.IsMatch(input, pattern);

        public int EnumerateSimple#(string input)
        {
            var count = 0;
            foreach (var match in System.Text.RegularExpressions.Regex.EnumerateMatches(input, @"\d+"))
            {
                count += match.Length;
            }

            return count;
        }

        public System.Text.RegularExpressions.Regex Glob#(string glob) =>
            new($"^{System.Text.RegularExpressions.Regex.Escape(glob)}$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        """,
        """
        public abstract class ControllerBase#
        {
            public string Redirect(string url) => url;

            public string RedirectToAction(string action) => action;

            public string LocalRedirect(string url) => url;
        }

        public sealed class AccountController# : ControllerBase#
        {
            public string Login(string returnUrl) => Redirect(returnUrl);

            public string LoginConstant() => Redirect("/home");

            public string LoginLocal(string returnUrl) => LocalRedirect(returnUrl);

            public string LoginAction(string action) => RedirectToAction(action);

            public string LoginInterpolated(string page) => Redirect($"/pages/{page}");
        }
        """,
        """
        public sealed class ForwardedHeadersOptions#
        {
            public List<string> KnownProxies { get; } = [];

            public List<string> KnownNetworks { get; } = [];

            public int? ForwardLimit { get; set; }
        }

        public void ClearProxies#(ForwardedHeadersOptions# options)
        {
            options.KnownProxies.Clear();
            options.KnownNetworks.Clear();
        }

        public void RemoveLimit#(ForwardedHeadersOptions# options) => options.ForwardLimit = null;

        public void AddProxy#(ForwardedHeadersOptions# options) => options.KnownProxies.Add("10.0.0.1");
        """,
        """
        public sealed class DeveloperExceptionPageOptions#
        {
            public bool ShowDetails { get; set; }
        }

        public sealed class ApplicationBuilder#
        {
            public ApplicationBuilder# UseDeveloperExceptionPage() => this;

            public ApplicationBuilder# UseExceptionHandler(string path) => this;
        }

        public void ShowDetails#(DeveloperExceptionPageOptions# options) => options.ShowDetails = true;

        public ApplicationBuilder# DeveloperPage#(ApplicationBuilder# app) => app.UseDeveloperExceptionPage();

        public ApplicationBuilder# HandlerPage#(ApplicationBuilder# app) => app.UseExceptionHandler("/error");
        """,
        """
        public sealed class AuthorizationResult#
        {
            public bool Succeeded { get; init; }
        }

        public sealed class AuthorizationService#
        {
            public Task<AuthorizationResult#> AuthorizeAsync(object user, string policy) => Task.FromResult(new AuthorizationResult#());
        }

        public async Task DiscardedResult#(AuthorizationService# service, object user)
        {
            await service.AuthorizeAsync(user, "Admin");
        }

        public Task DiscardedTask#(AuthorizationService# service, object user) => service.AuthorizeAsync(user, "Admin");

        public async Task<bool> CheckedResult#(AuthorizationService# service, object user)
        {
            var result = await service.AuthorizeAsync(user, "Admin");
            return result.Succeeded;
        }

        public async Task AssignedDiscard#(AuthorizationService# service, object user)
        {
            _ = await service.AuthorizeAsync(user, "Admin");
        }
        """,
    ];

    /// <summary>Statements aimed at SES1504 to SES1513.</summary>
    private static readonly string[] Statements =
    [
        "var regex# = new System.Text.RegularExpressions.Regex(\"(a+)+\");",
        "var regexTimeout# = new System.Text.RegularExpressions.Regex(\"(a+)+\", System.Text.RegularExpressions.RegexOptions.None, TimeSpan.FromMilliseconds(500));",
        "var matches# = System.Text.RegularExpressions.Regex.IsMatch(s, \"(.+)+$\");",
        "var safe# = System.Text.RegularExpressions.Regex.IsMatch(s, \"^[a-z]+$\");",
        "var cookie# = new KeyValuePair<string, string>(\"SameSite\", \"None\");",
        "var rooted# = s.StartsWith('/') ? s : \"/\" + s;",
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
