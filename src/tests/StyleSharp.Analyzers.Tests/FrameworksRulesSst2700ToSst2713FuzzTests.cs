// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the framework analyzers SST2700 to SST2713 and their code fixes with generated programs.</summary>
/// <remarks>
/// The compilation references only the .NET platform assemblies, so ASP.NET Core and Blazor types do not exist.
/// The snippets declare look-alike types with the same simple names, which drives every syntactic filter and
/// the paths that bind to a type with the wrong identity.
/// </remarks>
public class FrameworksRulesSst2700ToSst2713FuzzTests
{
    /// <summary>The framework analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst2700RouteTemplateBackslashAnalyzer),
            typeof(Sst2703RouteConstraintTypeMismatchAnalyzer),
            typeof(Sst2704ApiActionMissingHttpVerbAnalyzer),
            typeof(Sst2705BoundModelUnderpostingAnalyzer),
            typeof(Sst2706StaThreadEntryPointAnalyzer),
            typeof(Sst2709StateHasChangedInDisposeAnalyzer),
            typeof(Sst2710TimerStateHasChangedAnalyzer),
            typeof(Sst2711AsyncVoidLifecycleOverrideAnalyzer),
            typeof(Sst2712SetterlessInjectedPropertyAnalyzer),
            typeof(Sst2713UnstoredDotNetObjectReferenceAnalyzer),
        ],
        [
            typeof(Sst2700RouteTemplateBackslashCodeFixProvider),
            typeof(Sst2706StaThreadEntryPointCodeFixProvider),
            typeof(Sst2711AsyncVoidLifecycleOverrideCodeFixProvider),
            typeof(Sst2712SetterlessInjectedPropertyCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2700 to SST2713.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        [AttributeUsage(AttributeTargets.All)]
        public sealed class Route#Attribute : Attribute
        {
            public Route#Attribute(string template)
            {
                Template = template;
            }

            public string Template { get; }
        }

        [AttributeUsage(AttributeTargets.All)]
        public sealed class HttpGet#Attribute : Attribute
        {
            public HttpGet#Attribute(string template = "")
            {
                Template = template;
            }

            public string Template { get; }
        }

        [Route#("api\\items")]
        public int BackslashRoute#() => 1;

        [Route#("api/items/{id:int}")]
        public int GoodRoute#(int id) => id;

        [HttpGet#("items\\{id}\\details")]
        public int BackslashVerb#(int id) => id;

        [HttpGet#]
        public int NoTemplate#() => 2;

        [Route#(@"verbatim\path")]
        public int VerbatimBackslash#() => 3;

        [Route#("escaped\\" + "concatenated")]
        public int ConcatenatedRoute#() => 4;
        """,
        """
        [AttributeUsage(AttributeTargets.All)]
        public sealed class Route#Attribute : Attribute
        {
            public Route#Attribute(string template)
            {
                Template = template;
            }

            public string Template { get; }
        }

        [AttributeUsage(AttributeTargets.All)]
        public sealed class HttpGet#Attribute : Attribute
        {
            public HttpGet#Attribute(string template = "")
            {
                Template = template;
            }

            public string Template { get; }
        }

        [Route#("api/{id:int}")]
        public string IntConstraintOnString#(string id) => id;

        [Route#("api/{id:guid}")]
        public int GuidConstraintOnInt#(int id) => id;

        [Route#("api/{id:bool}/{flag:bool?}")]
        public int BoolConstraint#(bool id, bool? flag) => 1;

        [HttpGet#("api/{id:long}/{name:alpha}")]
        public int LongConstraint#(int id, string name) => id;

        [HttpGet#("api/{id:datetime}")]
        public int DateConstraint#(DateTime id) => 1;

        [HttpGet#("api/{id:min(1)}/{code:regex(^\\d+$)}")]
        public int ParameterisedConstraint#(int id, string code) => id;

        [HttpGet#("api/{*path}")]
        public string CatchAll#(string path) => path;

        [HttpGet#("api/{id?}")]
        public int OptionalSegment#(int? id) => id ?? 0;

        [HttpGet#("api/{id:int}/{id2:decimal}/{id3:double}/{id4:float}")]
        public int ManyConstraints#(int id, decimal id2, double id3, float id4) => id;

        [HttpGet#("api/{{literal}}/{id}")]
        public int EscapedBraces#(int id) => id;

        [HttpGet#("api/{missing:int}")]
        public int MissingParameter#(int other) => other;
        """,
        """
        [AttributeUsage(AttributeTargets.All)]
        public sealed class ApiController#Attribute : Attribute
        {
        }

        [AttributeUsage(AttributeTargets.All)]
        public sealed class HttpPost#Attribute : Attribute
        {
            public HttpPost#Attribute(string template = "")
            {
                Template = template;
            }

            public string Template { get; }
        }

        [AttributeUsage(AttributeTargets.All)]
        public sealed class NonAction#Attribute : Attribute
        {
        }

        [AttributeUsage(AttributeTargets.All)]
        public sealed class FromQuery#Attribute : Attribute
        {
        }

        [AttributeUsage(AttributeTargets.All)]
        public sealed class Required#Attribute : Attribute
        {
        }

        public class ControllerBase#
        {
        }

        public sealed class Item#Model
        {
            public int Id { get; set; }

            [Required#]
            public string Name { get; set; } = "";

            public List<int> Values { get; set; } = new();

            public Item#Model? Parent { get; set; }

            public int ReadOnly { get; }

            public Dictionary<string, string> Extras { get; set; } = new();
        }

        [ApiController#]
        public sealed class Items#Controller : ControllerBase#
        {
            public int NoVerb(int id) => id;

            [HttpPost#]
            public int Post(Item#Model model) => model.Id;

            [HttpPost#("many")]
            public int PostMany(List<Item#Model> models) => models.Count;

            [NonAction#]
            public int Helper(Item#Model model) => model.Id;

            public int Query([FromQuery#] int page) => page;

            public static int StaticHelper() => 1;

            private int PrivateHelper() => 2;

            public int Overloaded(int id) => id;

            public int Overloaded(string id) => id.Length;
        }

        public sealed class Plain#Controller : ControllerBase#
        {
            public int Action(Item#Model model) => model.Id;
        }
        """,
        """
        public sealed class Program#
        {
            [STAThread]
            public static void Main()
            {
            }
        }

        public sealed class MtaProgram#
        {
            [MTAThread]
            public static void Main(string[] args)
            {
            }
        }

        public sealed class BareProgram#
        {
            public static void Main()
            {
            }
        }

        public sealed class AsyncProgram#
        {
            public static async Task<int> Main(string[] args)
            {
                await Task.Yield();
                return args.Length;
            }
        }

        public sealed class InstanceMain#
        {
            public void Main()
            {
            }
        }

        public sealed class OverloadedMain#
        {
            public static void Main()
            {
            }

            public static void Main(int value)
            {
            }
        }
        """,
        """
        public class ComponentBase#
        {
            public void StateHasChanged()
            {
            }

            public Task InvokeAsync(Action work)
            {
                work();
                return Task.CompletedTask;
            }

            protected virtual void OnInitialized()
            {
            }

            protected virtual Task OnInitializedAsync() => Task.CompletedTask;

            protected virtual void OnParametersSet()
            {
            }

            protected virtual void OnAfterRender(bool firstRender)
            {
            }
        }

        public sealed class DisposingState#Component : ComponentBase#, IDisposable
        {
            public void Dispose()
            {
                StateHasChanged();
            }
        }

        public sealed class DisposingAsyncState#Component : ComponentBase#, IAsyncDisposable
        {
            public ValueTask DisposeAsync()
            {
                StateHasChanged();
                return default;
            }
        }

        public sealed class DisposingInvoke#Component : ComponentBase#, IDisposable
        {
            public void Dispose()
            {
                _ = InvokeAsync(StateHasChanged);
                this.StateHasChanged();
            }
        }

        public sealed class DisposingNothing#Component : ComponentBase#, IDisposable
        {
            public void Dispose()
            {
            }
        }

        public sealed class DisposingExpression#Component : ComponentBase#, IDisposable
        {
            public void Dispose() => StateHasChanged();
        }
        """,
        """
        public class ComponentBase#
        {
            public void StateHasChanged()
            {
            }

            protected virtual void OnInitialized()
            {
            }

            protected virtual Task OnInitializedAsync() => Task.CompletedTask;

            protected virtual void OnParametersSet()
            {
            }

            protected virtual void OnAfterRender(bool firstRender)
            {
            }
        }

        public sealed class AsyncVoid#Component : ComponentBase#
        {
            protected override async void OnInitialized()
            {
                await Task.Yield();
                StateHasChanged();
            }

            protected override async void OnParametersSet()
            {
                await Task.Yield();
            }

            protected override async void OnAfterRender(bool firstRender)
            {
                await Task.Delay(1);
            }
        }

        public sealed class SyncOverride#Component : ComponentBase#
        {
            protected override void OnInitialized() => StateHasChanged();

            protected override Task OnInitializedAsync() => Task.CompletedTask;

            protected override void OnParametersSet()
            {
            }
        }

        public sealed class AsyncVoidPlain#
        {
            public async void OnInitialized()
            {
                await Task.Yield();
            }
        }
        """,
        """
        [AttributeUsage(AttributeTargets.Property)]
        public sealed class InjectAttribute : Attribute
        {
        }

        [AttributeUsage(AttributeTargets.Property)]
        public sealed class CascadingParameterAttribute : Attribute
        {
        }

        public class ComponentBase#
        {
        }

        public sealed class Injected#Component : ComponentBase#
        {
            [Inject]
            public IDisposable? Service { get; }

            [Inject]
            public IDisposable? Settable { get; set; }

            [Inject]
            private IDisposable? PrivateService { get; }

            [Inject]
            public IDisposable? InitOnly { get; init; }

            [Inject]
            public IDisposable? Computed => null;

            [CascadingParameter]
            public string? Cascaded { get; }

            [Inject]
            public static IDisposable? StaticService { get; }

            public IDisposable? NotInjected { get; }
        }
        """,
        """
        public sealed class DotNetObjectReference
        {
            public static DotNetObjectReference Create<T>(T value)
                where T : class => new DotNetObjectReference();
        }

        public void UnstoredReference#()
        {
            DotNetObjectReference.Create(this);
            _ = DotNetObjectReference.Create(this);
            var kept# = DotNetObjectReference.Create(this);
            Consume#(DotNetObjectReference.Create(this));
            Consume#(kept#);
        }

        public DotNetObjectReference StoredReference# = DotNetObjectReference.Create(new object());

        public DotNetObjectReference ReturnedReference#() => DotNetObjectReference.Create(this);

        private static void Consume#(object value)
        {
        }
        """,
        """
        public sealed class Timer#Component
        {
            private readonly System.Timers.Timer _elapsed = new System.Timers.Timer(1000);
            private System.Threading.Timer? _threading;

            public void StateHasChanged()
            {
            }

            public Task InvokeAsync(Action work)
            {
                work();
                return Task.CompletedTask;
            }

            public void Start()
            {
                _elapsed.Elapsed += (sender, args) => StateHasChanged();
                _elapsed.Elapsed += (sender, args) => InvokeAsync(StateHasChanged);
                _elapsed.Elapsed += (sender, args) => InvokeAsync(() => StateHasChanged());
                _elapsed.Elapsed += OnTick;
                _elapsed.Elapsed += delegate { StateHasChanged(); };
                _elapsed.Elapsed += OnTickAsync;
                _threading = new System.Threading.Timer(_ => StateHasChanged(), null, 0, 1000);
                _threading = new System.Threading.Timer(OnState, null, 0, 1000);
                _threading = new System.Threading.Timer(_ => InvokeAsync(StateHasChanged), null, 0, 1000);
            }

            public void StartTargetTyped()
            {
                System.Threading.Timer timer = new(_ => StateHasChanged(), null, 0, 1000);
                timer.Dispose();
            }

            private void OnTick(object? sender, System.Timers.ElapsedEventArgs args) => StateHasChanged();

            private void OnTickAsync(object? sender, System.Timers.ElapsedEventArgs args)
            {
                InvokeAsync(() =>
                {
                    StateHasChanged();
                });
            }

            private void OnState(object? state)
            {
                StateHasChanged();
            }
        }
        """,
        """
        public sealed class EventSource#
        {
            public event EventHandler? Changed;

            public void Raise() => Changed?.Invoke(this, EventArgs.Empty);
        }

        public class ComponentBase#
        {
            public void StateHasChanged()
            {
            }

            protected virtual void OnInitialized()
            {
            }

            protected virtual void OnAfterRender(bool firstRender)
            {
            }
        }

        public sealed class Subscribing#Component : ComponentBase#, IDisposable
        {
            private readonly EventSource# _source = new EventSource#();

            protected override void OnInitialized()
            {
                _source.Changed += OnChanged;
            }

            protected override void OnAfterRender(bool firstRender)
            {
                _source.Changed += (sender, args) => StateHasChanged();
            }

            public void Dispose()
            {
                _source.Changed -= OnChanged;
            }

            private void OnChanged(object? sender, EventArgs args) => StateHasChanged();
        }
        """,
    ];

    /// <summary>Statements aimed at SST2700 to SST2713.</summary>
    private static readonly string[] Statements =
    [
        """
        var route# = "api\\items/{id:int}";
        a += route#.Length;
        """,
        """
        var timer# = new System.Threading.Timer(_ => a++, null, 0, 1000);
        timer#.Dispose();
        """,
        """
        using var elapsed# = new System.Timers.Timer(1000);
        elapsed#.Elapsed += (sender#, args#) => a++;
        """,
        """
        System.Threading.Timer targetTyped# = new(_ => a++, null, 0, 1000);
        targetTyped#.Dispose();
        """,
        """
        var thread# = new Thread(() => a++);
        thread#.SetApartmentState(ApartmentState.STA);
        """,
        """
        var dispatched# = Task.Run(() => a++);
        a += dispatched#.IsCompleted ? 1 : 0;
        """,
        """
        Func<int, int> local# = value# => value# + 1;
        a = local#(a);
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
