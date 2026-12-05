// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST2700 to SST2712 framework analyzers and their code fixes with generated programs.</summary>
public class FrameworksRulesSst2700ToSst2712FuzzTests
{
    /// <summary>The lines that bring the stub framework namespaces into scope for every program.</summary>
    private const string FrameworkUsings = "global using Microsoft.AspNetCore.Mvc;\nglobal using Microsoft.AspNetCore.Components;\nglobal using Microsoft.JSInterop;";

    /// <summary>Stand-ins for the ASP.NET Core, Blazor, and JS interop types these rules resolve by metadata name.</summary>
    private const string FrameworkStubs = """
        namespace Microsoft.AspNetCore.Mvc.Routing
        {
            [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
            public abstract class HttpMethodAttribute : Attribute
            {
                protected HttpMethodAttribute(string template)
                {
                    Template = template;
                }

                public string Template { get; }

                public string? Name { get; set; }
            }
        }

        namespace Microsoft.AspNetCore.Mvc
        {
            [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
            public class RouteAttribute : Attribute
            {
                public RouteAttribute(string template)
                {
                    Template = template;
                }

                public string Template { get; }

                public string? Name { get; set; }
            }

            public sealed class HttpGetAttribute : Routing.HttpMethodAttribute
            {
                public HttpGetAttribute() : base(string.Empty)
                {
                }

                public HttpGetAttribute(string template) : base(template)
                {
                }
            }

            public sealed class HttpPostAttribute : Routing.HttpMethodAttribute
            {
                public HttpPostAttribute(string template) : base(template)
                {
                }
            }
        }

        namespace Microsoft.JSInterop
        {
            [AttributeUsage(AttributeTargets.Method)]
            public sealed class JSInvokableAttribute : Attribute
            {
                public JSInvokableAttribute()
                {
                }

                public JSInvokableAttribute(string identifier)
                {
                }
            }
        }

        namespace Microsoft.AspNetCore.Components
        {
            public abstract class ComponentBase
            {
                protected virtual void OnInitialized()
                {
                }

                protected virtual Task OnInitializedAsync() => Task.CompletedTask;

                protected virtual void OnParametersSet()
                {
                }

                protected virtual Task OnParametersSetAsync() => Task.CompletedTask;

                protected virtual void OnAfterRender(bool firstRender)
                {
                }

                protected virtual Task OnAfterRenderAsync(bool firstRender) => Task.CompletedTask;
            }

            [AttributeUsage(AttributeTargets.Property)]
            public sealed class InjectAttribute : Attribute
            {
            }

            [AttributeUsage(AttributeTargets.Property)]
            public sealed class CascadingParameterAttribute : Attribute
            {
                public string? Name { get; set; }
            }
        }
        """;

    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst2700RouteTemplateBackslashAnalyzer),
            typeof(Sst2701JSInvokableMustBePublicAnalyzer),
            typeof(Sst2706StaThreadEntryPointAnalyzer),
            typeof(Sst2711AsyncVoidLifecycleOverrideAnalyzer),
            typeof(Sst2712SetterlessInjectedPropertyAnalyzer),
        ],
        [
            typeof(Sst2700RouteTemplateBackslashCodeFixProvider),
            typeof(Sst2701JSInvokableMustBePublicCodeFixProvider),
            typeof(Sst2706StaThreadEntryPointCodeFixProvider),
            typeof(Sst2711AsyncVoidLifecycleOverrideCodeFixProvider),
            typeof(Sst2712SetterlessInjectedPropertyCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2700 to SST2712.</summary>
    private static readonly string[] ClassMembers =
    [
        """"
        [HttpGet(@"api\products")]
        public void Get#()
        {
        }

        [Route("api\\items")]
        public void Route#()
        {
        }

        [HttpGet(template: "api\\named")]
        public void Named#()
        {
        }

        [Route("api/ok", Name = "back\\slash")]
        public void Fine#()
        {
        }

        [HttpGet("""api\raw""")]
        public void Raw#()
        {
        }

        [HttpPost("tab\t")]
        public void Tab#()
        {
        }

        [Route("/{id:int}\\x")]
        public void Constrained#()
        {
        }
        """",
        """
        [Route("api\\controller")]
        public class Controller#
        {
            [HttpGet("a\\b")]
            public void Action()
            {
            }

            [HttpPost("fine/path")]
            public void Other()
            {
            }
        }
        """,
        """
        [JSInvokable]
        private void Ping#()
        {
        }

        [JSInvokable("Name")]
        static void Static#()
        {
        }

        [JSInvokable]
        public void Public#()
        {
        }

        [JSInvokable]
        internal void Internal#()
        {
        }

        [JSInvokable]
        void Implicit#()
        {
        }

        [JSInvokable]
        private async Task Asynchronous#() => await Task.Delay(1);
        """,
        """
        public interface IJs#
        {
            void Call();
        }

        public sealed class Impl# : IJs#
        {
            [JSInvokable]
            void IJs#.Call()
            {
            }
        }
        """,
        """
        public class Counter# : ComponentBase
        {
            protected override async void OnInitialized() => await Task.Delay(1);

            protected override async void OnParametersSet()
            {
                await Task.Delay(1);
            }

            protected override async void OnAfterRender(bool firstRender)
            {
                await Task.Delay(1);
            }
        }
        """,
        """
        public class Good# : ComponentBase
        {
            protected override void OnInitialized()
            {
            }

            protected override Task OnInitializedAsync() => Task.CompletedTask;
        }

        public class Middle# : ComponentBase
        {
            protected override void OnInitialized()
            {
            }
        }

        public class Derived# : Middle#
        {
            protected override async void OnInitialized() => await Task.Delay(1);
        }

        public class Unrelated#
        {
            protected async void OnInitialized() => await Task.Delay(1);
        }
        """,
        """
        public class Widget# : ComponentBase
        {
            [CascadingParameter]
            public string Theme { get; } = "light";

            [Inject]
            public IDisposable Service => null!;

            [Inject]
            public IDisposable Body { get { return null!; } }

            [Inject]
            public IDisposable Settable { get; set; } = null!;

            [Inject]
            public IDisposable Private { get; private set; } = null!;

            [Inject]
            public static IDisposable Static { get; } = null!;

            [CascadingParameter(Name = "x")]
            public int Init { get; init; }

            [Inject]
            public IDisposable this[int index] => null!;
        }
        """,
        """
        public sealed class Plain#
        {
            [Inject]
            public string Text => "";

            [CascadingParameter]
            public int Number { get; }
        }
        """,
    ];

    /// <summary>Statements aimed at SST2700 to SST2712.</summary>
    private static readonly string[] Statements =
    [
        """
        var route# = "api\\path";
        a += route#.Length;
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(TopLevelSnippetProgramGen.ProgramWith(FrameworkUsings, FrameworkStubs, [], ClassMembers, Statements), Set, cancellationToken);
}
