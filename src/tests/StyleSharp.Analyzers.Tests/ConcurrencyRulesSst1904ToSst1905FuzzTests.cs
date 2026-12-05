// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST1904 and SST1905 concurrency analyzers and code fixes with generated programs.</summary>
public class ConcurrencyRulesSst1904ToSst1905FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(LockTargetAnalyzer),
            typeof(Sst1905AsyncVoidAnalyzer),
        ],
        [
            typeof(Sst1904ReadonlyLockFieldCodeFixProvider),
            typeof(Sst1905AsyncVoidCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1904 and SST1905.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        private object _gate# = new();
        private int _count#;

        public void Increment#()
        {
            lock (_gate#)
            {
                _count#++;
            }
        }
        """,
        """
        private static object s_gate# = new object();

        public static void StaticLock#()
        {
            lock (s_gate#)
            {
            }
        }
        """,
        """
        private object _first# = new(), _second# = new();

        public void LockBoth#()
        {
            lock (_first#)
            {
                lock (_second#)
                {
                }
            }
        }
        """,
        """
        private object _ctorGate#;

        public %(object gate)
        {
            _ctorGate# = gate;
        }

        public void LockCtor#()
        {
            lock (_ctorGate#)
            {
            }
        }
        """,
        """
        private object _replaced# = new();

        public void Replace#()
        {
            _replaced# = new object();
            lock (_replaced#)
            {
            }
        }
        """,
        """
        private object? _lazy#;

        public void LockLazy#()
        {
            LazyInitializer.EnsureInitialized(ref _lazy#, static () => new object());
            lock (_lazy#!)
            {
            }
        }
        """,
        """
        private readonly object _safe# = new();

        public void LockReadonly#()
        {
            lock (_safe#)
            {
            }
        }

        public void LockThis#()
        {
            lock (this)
            {
            }
        }

        public void LockType#()
        {
            lock (typeof(string))
            {
            }
        }

        public void LockLiteral#()
        {
            lock ("literal")
            {
            }
        }
        """,
        """
        public object PublicGate# = new();

        protected internal object ProtectedGate# = new();

        public object Property# { get; } = new();

        public void LockPublic#()
        {
            lock (PublicGate#)
            {
            }

            lock (ProtectedGate#)
            {
            }

            lock (Property#)
            {
            }
        }
        """,
        """
        public struct Holder#
        {
            private object? _gate;

            public void Run()
            {
                lock (_gate!)
                {
                }
            }
        }
        """,
        """
        private object _commented# = new(); // guards state

        public void LockCommented#()
        {
            lock (_commented#) // enter
            {
            }
        }
        """,
        """
        public async void RunVoid#()
        {
            await Task.Yield();
        }

        public async void ExpressionVoid#() => await Task.Yield();

        public async Task RunTask#()
        {
            await Task.Yield();
        }

        public async ValueTask RunValueTask#()
        {
            await Task.Yield();
        }

        public void CallVoid#() => RunVoid#();
        """,
        """
        public event EventHandler? Raised#;

        public async void OnRaised#(object? sender, EventArgs e)
        {
            await Task.Yield();
        }

        public void Hook#() => Raised# += OnRaised#;

        public async void TwoArguments#(object sender, string name)
        {
            await Task.Yield();
        }

        public async void WrongOrder#(EventArgs e, object sender)
        {
            await Task.Yield();
        }

        public async void ThreeArguments#(object sender, EventArgs e, int extra)
        {
            await Task.Yield();
        }
        """,
        """
        public async void Generic#<T>(T value)
        {
            await Task.Yield();
        }

        public static async void StaticVoid#()
        {
            await Task.Yield();
        }

        public void HookMethodGroup#()
        {
            Action<object, string> handler = TwoArgumentsGroup#;
            handler(this, "x");
        }

        private async void TwoArgumentsGroup#(object sender, string name)
        {
            await Task.Yield();
        }

        public void Lambdas#()
        {
            Action action = async () => await Task.Yield();
            Action<int> withArgument = async value => await Task.Delay(value);
            Func<Task> func = async () => await Task.Yield();
            action();
            withArgument(1);
            func();
        }

        public void LocalFunction#()
        {
            async void Inner()
            {
                await Task.Yield();
            }

            Inner();
        }

        public void AnonymousMethod#()
        {
            Action action = async delegate { await Task.Yield(); };
            action();
        }
        """,
        """
        public async void Commented#()
        {
            // Wait first.
            await Task.Yield(); // done
        }

        public interface IWorker#
        {
            void Run();
        }

        public sealed class Worker# : IWorker#
        {
            public async void Run()
            {
                await Task.Yield();
            }
        }
        """,
        """
        private object? _swapped#;

        public void LockSwapped#()
        {
            Interlocked.CompareExchange(ref _swapped#, new object(), null);
            lock (_swapped#!)
            {
            }
        }

        private object? _filled#;

        private static void Fill#(out object? slot) => slot = new object();

        public void LockFilled#()
        {
            Fill#(out _filled#);
            lock (_filled#!)
            {
            }
        }

        private object _aliased# = new();

        public void LockAliased#()
        {
            ref var alias = ref _aliased#;
            alias = new object();
            lock (_aliased#)
            {
            }
        }

        private object _passed# = new();

        private static void Reset#(ref object slot) => slot = new object();

        public void LockPassed#()
        {
            Reset#(ref _passed#);
            lock (_passed#)
            {
            }
        }

        private readonly object _guard# = new();

        public void LockAfterRead#()
        {
            var copy = _guard#;
            lock (copy)
            {
            }

            lock (_guard#)
            {
            }
        }
        """,
    ];

    /// <summary>Statements aimed at SST1904 and SST1905.</summary>
    private static readonly string[] Statements =
    [
        "var gate# = new object();\nlock (gate#)\n{\n    a++;\n}",
        "object gate# = new object();\ngate# = new object();\nlock (gate#)\n{\n    a++;\n}",
        "Action action# = async () => await Task.Yield();\naction#();",
        "async void Local#()\n{\n    await Task.Yield();\n}\n\nLocal#();",
        "lock (xs)\n{\n    a += xs.Length;\n}",
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
