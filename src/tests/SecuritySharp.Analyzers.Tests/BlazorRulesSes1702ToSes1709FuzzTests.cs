// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Fuzzes the SES1702 to SES1709 Blazor analyzers with generated programs.</summary>
/// <remarks>
/// The fuzz compilation references only the .NET platform, so the ASP.NET Core and Blazor types these rules look
/// for are absent. The snippets use look-alike types with the same member names, which exercises the early exits
/// and the shapes the rules must ignore.
/// </remarks>
public class BlazorRulesSes1702ToSes1709FuzzTests
{
    /// <summary>The analyzers under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Ses1702JsInteropScriptEvaluationAnalyzer),
            typeof(Ses1703NonRoutableComponentAuthorizationAnalyzer),
            typeof(Ses1704InteractiveComponentHttpContextAnalyzer),
            typeof(Ses1705NavigationOpenRedirectAnalyzer),
            typeof(Ses1706UnboundedBrowserFileReadAnalyzer),
            typeof(Ses1707WebAssemblySecretDisclosureAnalyzer),
            typeof(Ses1708CircuitDetailedErrorsAnalyzer),
            typeof(Ses1709SerializeAllClaimsAnalyzer),
        ],
        []);

    /// <summary>Class members aimed at SES1702 to SES1709.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public interface IJSRuntime#
        {
            ValueTask InvokeVoidAsync(string identifier, params object?[]? args);

            ValueTask<T> InvokeAsync<T>(string identifier, params object?[]? args);
        }

        public ValueTask Evaluate#(IJSRuntime# js, string data) => js.InvokeVoidAsync("eval", "app.render(" + data + ")");

        public ValueTask WriteDocument#(IJSRuntime# js, string html) => js.InvokeVoidAsync("document.write", html);

        public ValueTask WriteLine#(IJSRuntime# js, string html) => js.InvokeVoidAsync("document.writeln", html);

        public ValueTask<string> Construct#(IJSRuntime# js, string code) => js.InvokeAsync<string>("Function", code);

        public ValueTask TimerWithString#(IJSRuntime# js, string code) => js.InvokeVoidAsync("setTimeout", code, 100);

        public ValueTask TimerWithObject#(IJSRuntime# js, object callback) => js.InvokeVoidAsync("setInterval", callback, 100);

        public ValueTask TimerWithoutArgument#(IJSRuntime# js) => js.InvokeVoidAsync("setTimeout");

        public ValueTask NamedFunction#(IJSRuntime# js, string data) => js.InvokeVoidAsync("app.render", data);

        public ValueTask DynamicName#(IJSRuntime# js, string name) => js.InvokeVoidAsync(name, "data");

        public ValueTask CaseDiffers#(IJSRuntime# js) => js.InvokeVoidAsync("Eval", "1");
        """,
        """
        private const string EvalName# = "eval";

        public interface IJSObjectReference#
        {
            ValueTask InvokeVoidAsync(string identifier, params object?[]? args);
        }

        public sealed class JsModule# : IJSObjectReference#
        {
            public ValueTask InvokeVoidAsync(string identifier, params object?[]? args) => ValueTask.CompletedTask;
        }

        public ValueTask ConstName#(IJSObjectReference# module) => module.InvokeVoidAsync(EvalName#, "1");

        public ValueTask ImplementationCall#(JsModule# module) => module.InvokeVoidAsync("eval", "1");
        """,
        """
        public class ComponentBase#
        {
        }

        public sealed class Authorize#Attribute : Attribute
        {
        }

        public sealed class Route#Attribute : Attribute
        {
            public Route#Attribute(string template)
            {
            }
        }

        [Authorize#]
        public class AccountPanel# : ComponentBase#
        {
        }

        [Authorize#]
        [Route#("/account")]
        public class AccountPage# : ComponentBase#
        {
        }

        [Authorize#]
        public abstract class AbstractPanel# : ComponentBase#
        {
        }

        [Authorize#]
        public class NotAComponent#
        {
        }

        public partial class Split#
        {
        }
        """,
        """
        public class ComponentBase#
        {
        }

        public interface IHttpContextAccessor#
        {
        }

        public sealed class HttpContext#
        {
        }

        public sealed class Inject#Attribute : Attribute
        {
        }

        public sealed class CascadingParameter#Attribute : Attribute
        {
        }

        public abstract class RenderModeAttribute# : Attribute
        {
        }

        public sealed class ServerMode#Attribute : RenderModeAttribute#
        {
        }

        [ServerMode#]
        public class Dashboard# : ComponentBase#
        {
            [Inject#]
            public IHttpContextAccessor# Accessor { get; set; } = default!;

            [CascadingParameter#]
            public HttpContext# Context { get; set; } = default!;

            [Inject#]
            public IHttpContextAccessor# AccessorField = default!;
        }

        public class StaticDashboard# : ComponentBase#
        {
            [Inject#]
            public IHttpContextAccessor# Accessor { get; set; } = default!;
        }

        [ServerMode#]
        public class ConstructedDashboard# : ComponentBase#
        {
            public ConstructedDashboard#(IHttpContextAccessor# accessor)
            {
            }
        }
        """,
        """
        public sealed class NavigationManager#
        {
            public void NavigateTo(string uri, bool forceLoad = false)
            {
            }
        }

        private static string EnsureLocal#(string url) => url.StartsWith('/') ? url : "/";

        public void NavigateConstant#(NavigationManager# navigation) => navigation.NavigateTo("/home");

        public void NavigateFragment#(NavigationManager# navigation) => navigation.NavigateTo("?tab=1");

        public void NavigateAbsolute#(NavigationManager# navigation) => navigation.NavigateTo("https://example.test/path");

        public void NavigateProtocolRelative#(NavigationManager# navigation) => navigation.NavigateTo("//example.test");

        public void NavigateBackslashes#(NavigationManager# navigation) => navigation.NavigateTo("/\\example.test");

        public void NavigateValue#(NavigationManager# navigation, string returnUrl) => navigation.NavigateTo(returnUrl);

        public void NavigateValidated#(NavigationManager# navigation, string returnUrl) => navigation.NavigateTo(EnsureLocal#(returnUrl), forceLoad: true);

        public void NavigateStoredValidation#(NavigationManager# navigation, string returnUrl)
        {
            var safe = EnsureLocal#(returnUrl);
            navigation.NavigateTo(safe);
        }

        public void NavigateInterpolated#(NavigationManager# navigation, string page) => navigation.NavigateTo($"/pages/{page}");
        """,
        """
        public interface IBrowserFile#
        {
            long Size { get; }

            Stream OpenReadStream(long maxAllowedSize = 512000, CancellationToken cancellationToken = default);
        }

        public Stream OpenUnbounded#(IBrowserFile# file) => file.OpenReadStream(long.MaxValue);

        public Stream OpenBySize#(IBrowserFile# file) => file.OpenReadStream(file.Size);

        public Stream OpenLarge#(IBrowserFile# file) => file.OpenReadStream(1024L * 1024 * 1024);

        public Stream OpenBounded#(IBrowserFile# file) => file.OpenReadStream(10 * 1024 * 1024);

        public Stream OpenDefault#(IBrowserFile# file) => file.OpenReadStream();

        public Stream OpenNamedLimit#(IBrowserFile# file) => file.OpenReadStream(maxAllowedSize: 4096);

        public Stream OpenToken#(IBrowserFile# file, CancellationToken token) => file.OpenReadStream(cancellationToken: token);

        public Stream OpenDynamic#(IBrowserFile# file, long limit) => file.OpenReadStream(limit);
        """,
        """
        public string ApiKey# => "AKIA2E4RJKL7MNPQ6XYZ";

        private const string GitHubToken# = "ghp_1234567890abcdefghijklmnopqrstuvwxyz";

        public string Connection# => "Server=db;User Id=app;Password=Sup3rS3cretValue;";

        public string Placeholder# => "<your-key>";

        public string Ordinary# => "Hello, world";

        public string PrivateKey# => "-----BEGIN PRIVATE KEY-----\nMIIBVgIBADANBgkqhkiG9w0BAQEFAASC\n-----END PRIVATE KEY-----";
        """,
        """
        public sealed class CircuitOptions#
        {
            public bool DetailedErrors { get; set; }
        }

        public void EnableDetailedErrors#(CircuitOptions# options) => options.DetailedErrors = true;

        public CircuitOptions# EnableInInitializer#() => new CircuitOptions# { DetailedErrors = true };

        public void DisableDetailedErrors#(CircuitOptions# options) => options.DetailedErrors = false;

        public void EnvironmentDetailedErrors#(CircuitOptions# options, bool isDevelopment) => options.DetailedErrors = isDevelopment;

        public void GuardedDetailedErrors#(CircuitOptions# options, bool isDevelopment)
        {
            if (isDevelopment)
            {
                options.DetailedErrors = true;
            }
        }
        """,
        """
        public sealed class AuthenticationStateSerializationOptions#
        {
            public bool SerializeAllClaims { get; set; }
        }

        public void SerializeAll#(AuthenticationStateSerializationOptions# options) => options.SerializeAllClaims = true;

        public AuthenticationStateSerializationOptions# SerializeInInitializer#() => new AuthenticationStateSerializationOptions# { SerializeAllClaims = true };

        public void SerializeNone#(AuthenticationStateSerializationOptions# options) => options.SerializeAllClaims = false;

        public void SerializeDynamic#(AuthenticationStateSerializationOptions# options, bool all) => options.SerializeAllClaims = all;
        """,
    ];

    /// <summary>Statements aimed at SES1702 to SES1709.</summary>
    private static readonly string[] Statements =
    [
        "var script# = \"eval\";\nvar call# = script# + s;",
        "var limit# = long.MaxValue;\nusing var stream# = new MemoryStream();\nstream#.SetLength(Math.Min(limit#, 8));",
        "var target# = s.StartsWith(\"//\") ? \"/\" : s;",
        "var options# = new { DetailedErrors = true, SerializeAllClaims = true };",
        "var secret# = \"AKIA2E4RJKL7MNPQ6XYZ\";",
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
