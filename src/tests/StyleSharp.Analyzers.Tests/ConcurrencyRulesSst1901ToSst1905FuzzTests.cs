// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the lock target and async void analyzers from SST1901 to SST1905 with generated programs.</summary>
public class ConcurrencyRulesSst1901ToSst1905FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [typeof(LockTargetAnalyzer), typeof(Sst1905AsyncVoidAnalyzer)],
        []);

    /// <summary>Class members aimed at SST1901 to SST1905.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public readonly object Gate# = new();
        private int _count#;

        public void PublicGate#()
        {
            lock (Gate#) { _count#++; }
        }
        """,
        """
        public object Gate# = new();

        public void PublicMutableGate#()
        {
            lock (Gate#) { }
        }
        """,
        """
        private object _gate# = new();

        public void MutableGate#()
        {
            lock (_gate#) { }
        }
        """,
        """
        private readonly object _gate# = new();

        public void ReadonlyGate#()
        {
            lock (_gate#) { }
        }
        """,
        """
        private static readonly object s_gate# = new();

        public static void StaticGate#()
        {
            lock (s_gate#) { }
        }
        """,
        """
        private static object s_mutable# = new();

        public static void StaticMutableGate#()
        {
            lock (s_mutable#) { }
        }
        """,
        """
        private readonly Lock _lock# = new();

        public void Typed#()
        {
            lock (_lock#) { }
        }
        """,
        """
        private object? _lazy#;

        public void Lazy#()
        {
            lock (_lazy# ??= new object()) { }
        }
        """,
        """
        public void LockThis#()
        {
            lock (this) { }
        }
        """,
        """
        public void LockTypeof#()
        {
            lock (typeof(string)) { }
        }
        """,
        """
        public void LockGetType#()
        {
            lock (GetType()) { }
        }
        """,
        """
        public void LockString#()
        {
            lock ("literal") { }
        }
        """,
        """
        private string _text# = "x";

        public void LockStringField#()
        {
            lock (_text#) { }
        }
        """,
        """
        public void LockLocal#()
        {
            object gate = new();
            lock (gate) { }
        }
        """,
        """
        public void LockNewObject#()
        {
            lock (new object()) { }
        }
        """,
        """
        public void LockBoxed#()
        {
            object boxed = 1;
            lock (boxed) { }
        }
        """,
        """
        public void LockParameter#(object gate)
        {
            lock (gate) { }
        }
        """,
        """
        public void LockArray#(int[] items)
        {
            lock (items) { }
        }
        """,
        """
        private readonly List<int> _items# = new();

        public void LockCollection#()
        {
            lock (_items#) { _items#.Add(1); }
        }
        """,
        """
        public object Gate# => this;

        public void LockProperty#()
        {
            lock (Gate#) { }
        }
        """,
        """
        private object Create#() => new object();

        public void LockCall#()
        {
            lock (Create#()) { }
        }
        """,
        """
        public void LockNested#()
        {
            var first = new object();
            var second = new object();
            lock (first)
            {
                lock (second) { }
            }
        }
        """,
        """
        private readonly object _gate# = new();

        public int LockReturn#()
        {
            lock (_gate#)
            {
                return 1;
            }
        }
        """,
        """
        private readonly object _gate# = new();

        public async Task LockAsync#()
        {
            lock (_gate#) { }
            await Task.Yield();
        }
        """,
        """
        private static readonly object s_gate# = new();

        public void LockStaticFromInstance#()
        {
            lock (s_gate#) { }
        }
        """,
        """
        public object Alias# { get; } = new();

        public void LockAutoProperty#()
        {
            lock (Alias#) { }
        }
        """,
        """
        public void LockNullable#(object? gate)
        {
            lock (gate!) { }
        }
        """,
        """
        public void LockTypeParameter#<T>(T gate) where T : class
        {
            lock (gate) { }
        }
        """,
        """
        public sealed class Nested#
        {
            private readonly object _gate = new();

            public void Run()
            {
                lock (_gate) { }
                lock (this) { }
            }
        }
        """,
        """
        public async void Run#()
        {
            await Task.Yield();
        }
        """,
        """
        private async void OnChanged#(object? sender, EventArgs e)
        {
            await Task.Yield();
        }
        """,
        """
        public event EventHandler? Changed#;

        public void Subscribe#()
        {
            Changed# += async (sender, e) => await Task.Yield();
            Changed# += HandleAsync#;
        }

        private async void HandleAsync#(object? sender, EventArgs e) => await Task.Yield();
        """,
        """
        public async void TryCatch#()
        {
            try
            {
                await Task.Yield();
            }
            catch (Exception)
            {
                Console.WriteLine("failed");
            }
        }
        """,
        """
        public async void NoAwait#()
        {
            Console.WriteLine("no await");
        }
        """,
        """
        public async void ExpressionBody#() => await Task.Yield();
        """,
        """
        public static async void Static#()
        {
            await Task.Yield();
        }
        """,
        """
        public async Task Fine#()
        {
            await Task.Yield();
        }
        """,
        """
        public async ValueTask FineValue#()
        {
            await Task.Yield();
        }
        """,
        """
        public async Task<int> FineResult#()
        {
            await Task.Yield();
            return 1;
        }
        """,
        """
        public void NotAsync#()
        {
            Console.WriteLine(1);
        }
        """,
        """
        public void AsyncLambda#()
        {
            Action action = async () => await Task.Yield();
            action();
        }
        """,
        """
        public void AsyncLambdaWithParameter#()
        {
            Action<int> action = async value => { await Task.Yield(); Console.WriteLine(value); };
            action(1);
        }
        """,
        """
        public void AsyncDelegate#()
        {
            Action action = async delegate { await Task.Yield(); };
            action();
        }
        """,
        """
        public void AsyncLambdaTask#()
        {
            Func<Task> action = async () => await Task.Yield();
            Task.Run(async () => await Task.Yield());
            Task.Run(action);
        }
        """,
        """
        public void AsyncLocalFunctionVoid#()
        {
            async void Local() => await Task.Yield();
            Local();
        }
        """,
        """
        public void AsyncLocalFunctionTask#()
        {
            async Task Local() => await Task.Yield();
            Local();
        }
        """,
        """
        public interface IHandler#
        {
            void Handle();
        }

        public sealed class AsyncHandler# : IHandler#
        {
            public async void Handle() => await Task.Yield();
        }
        """,
        """
        public sealed class Base#
        {
            public async void Method() => await Task.Yield();

            public static async void StaticMethod() => await Task.Yield();
        }
        """,
        """
        public delegate void Callback#();

        public void UseCallback#()
        {
            Callback# callback = async () => await Task.Yield();
            callback();
        }
        """,
        """
        public async void Iterate#()
        {
            await foreach (var item in Items#())
            {
                Console.WriteLine(item);
            }
        }

        private static async IAsyncEnumerable<int> Items#()
        {
            await Task.Yield();
            yield return 1;
        }
        """,
    ];

    /// <summary>Statements aimed at SST1901 to SST1905.</summary>
    private static readonly string[] Statements =
    [
        """
        object gate# = new();
        lock (gate#) { a++; }
        """,
        """
        lock (xs) { a++; }
        """,
        """
        lock (s ?? "x") { a++; }
        """,
        """
        lock (typeof(string)) { a++; }
        """,
        """
        lock ("literal") { a++; }
        """,
        """
        object boxed# = a;
        lock (boxed#) { a++; }
        """,
        """
        var list# = new List<int>();
        lock (list#) { list#.Add(a); }
        """,
        """
        var gate# = new object();
        lock (gate#)
        {
            lock (xs) { a++; }
        }
        """,
        """
        Action action# = async () => await Task.Yield();
        action#();
        """,
        """
        async void Local#() => await Task.Yield();
        Local#();
        """,
        """
        Func<Task> task# = async () => await Task.Yield();
        a += task# is null ? 0 : 1;
        """,
        """
        EventHandler handler# = async (sender, e) => await Task.Yield();
        handler#(null, EventArgs.Empty);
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
