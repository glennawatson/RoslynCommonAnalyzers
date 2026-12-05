// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the PSH1600 to PSH1603 Blazor analyzers with generated programs.</summary>
/// <remarks>
/// The fuzz compilation references only the .NET platform assemblies, so the Blazor types these rules look for
/// are absent. The snippets use stand-in types of the same shape, which keeps the syntactic gates and the
/// silent-when-absent path under test.
/// </remarks>
public class BlazorRulesPsh1600ToPsh1603FuzzTests
{
    /// <summary>The analyzers under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Psh1600RenderLoopDelegateAllocationAnalyzer),
            typeof(Psh1601JsInteropInLoopAnalyzer),
            typeof(Psh1602UnconditionalStateHasChangedAnalyzer),
            typeof(Psh1603RenderLoopParameterAllocationAnalyzer),
        ],
        []);

    /// <summary>Class members aimed at PSH1600 to PSH1603.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public sealed class Builder#
        {
            public void AddAttribute(int sequence, string name, object? value)
            {
            }

            public void AddContent(int sequence, string? text)
            {
            }
        }

        public sealed class Component#
        {
            private readonly List<string> _items = new();

            public void BuildRenderTree(Builder# builder)
            {
                foreach (var item in _items)
                {
                    builder.AddAttribute(0, "onclick", new Action(() => Console.WriteLine(item)));
                }

                for (var i = 0; i < 3; i++)
                {
                    var copy = i;
                    builder.AddAttribute(1, "onclick", (Action)(() => Console.WriteLine(copy)));
                    builder.AddAttribute(2, "onclick", (Action)(() => Console.WriteLine("constant")));
                    builder.AddAttribute(3, "onclick", (Action)delegate { Console.WriteLine(i); });
                }

                builder.AddContent(4, "done");
            }
        }
        """,
        """
        public sealed class Builder#
        {
            public void AddComponentParameter(int sequence, string name, object? value)
            {
            }
        }

        public sealed class Component#
        {
            private readonly List<string> _items = new();

            public void BuildRenderTree(Builder# builder)
            {
                foreach (var item in _items)
                {
                    builder.AddComponentParameter(0, "Value", new object());
                    builder.AddComponentParameter(1, "Items", new[] { item });
                    builder.AddComponentParameter(2, "Query", _items.Select(x => x).ToList());
                    builder.AddComponentParameter(3, "Callback", new Action(() => { }));
                    builder.AddComponentParameter(4, "Text", item);
                    builder.AddComponentParameter(5, "Array", new int[3]);
                    builder.AddComponentParameter(6, "Joined", "a" + item);
                }

                builder.AddComponentParameter(7, "Outside", new object());
            }
        }
        """,
        """
        public interface IJSRuntime#
        {
            ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args);

            ValueTask InvokeVoidAsync(string identifier, object?[]? args);
        }

        public sealed class Interop#
        {
            private readonly IJSRuntime# _js;

            public Interop#(IJSRuntime# js)
            {
                _js = js;
            }

            public async Task Loop(int[] values)
            {
                foreach (var value in values)
                {
                    await _js.InvokeVoidAsync("log", new object?[] { value });
                }

                for (var i = 0; i < values.Length; i++)
                {
                    _ = await _js.InvokeAsync<int>("get", null);
                }

                var index = 0;
                while (index < values.Length)
                {
                    await _js.InvokeVoidAsync("step", null);
                    index++;
                }
            }

            public async Task Single()
            {
                await _js.InvokeVoidAsync("log", null);
            }

            public async Task Batch(int[] values)
            {
                var all = new object?[values.Length];
                await _js.InvokeVoidAsync("logAll", all);
            }
        }
        """,
        """
        public class ComponentBase#
        {
            protected virtual void OnAfterRender(bool firstRender)
            {
            }

            protected virtual Task OnAfterRenderAsync(bool firstRender) => Task.CompletedTask;

            protected void StateHasChanged()
            {
            }
        }

        public class Unconditional# : ComponentBase#
        {
            protected override void OnAfterRender(bool firstRender)
            {
                StateHasChanged();
            }
        }

        public class Guarded# : ComponentBase#
        {
            protected override void OnAfterRender(bool firstRender)
            {
                if (firstRender)
                {
                    StateHasChanged();
                }
            }
        }

        public class Expression# : ComponentBase#
        {
            protected override void OnAfterRender(bool firstRender) => this.StateHasChanged();
        }
        """,
        """
        public class ComponentBase#
        {
            protected virtual Task OnAfterRenderAsync(bool firstRender) => Task.CompletedTask;

            protected void StateHasChanged()
            {
            }
        }

        public class AsyncUnconditional# : ComponentBase#
        {
            protected override async Task OnAfterRenderAsync(bool firstRender)
            {
                await Task.Yield();
                StateHasChanged();
            }
        }

        public class AsyncGuarded# : ComponentBase#
        {
            protected override Task OnAfterRenderAsync(bool firstRender)
            {
                if (!firstRender)
                {
                    return Task.CompletedTask;
                }

                StateHasChanged();
                return Task.CompletedTask;
            }
        }

        public class AsyncExpression# : ComponentBase#
        {
            protected override Task OnAfterRenderAsync(bool firstRender)
            {
                this.StateHasChanged();
                return base.OnAfterRenderAsync(firstRender);
            }
        }
        """,
    ];

    /// <summary>Statements aimed at PSH1600 to PSH1603.</summary>
    private static readonly string[] Statements =
    [
        """
        var handlers# = new List<Action>();
        foreach (var x# in xs)
        {
            handlers#.Add(() => a += x#);
        }
        """,
        """
        for (var i# = 0; i# < xs.Length; i#++)
        {
            var copy# = i#;
            Func<int> read# = () => copy# + xs.Length;
            a += read#();
        }
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
