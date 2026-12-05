// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the PSH1300 to PSH1319 concurrency and async analyzers and their code fixes with generated lock, sleep, interlocked and registration programs.</summary>
/// <remarks>
/// PSH1313, PSH1315 and PSH1317 are included because the blocking-wait, async-sibling and cancellation-token helpers
/// in this batch are reached through them.
/// </remarks>
public class ConcurrencyRulesPsh1300ToPsh1319SynchronizationFuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Psh1300PreferLockTypeAnalyzer),
            typeof(Psh1303NoThreadSleepInAsyncAnalyzer),
            typeof(Psh1304UsePeriodicTimerAnalyzer),
            typeof(Psh1306InterlockedOnceGuardAnalyzer),
            typeof(Psh1307VolatileInterlockedFieldAnalyzer),
            typeof(Psh1308CompletedTaskAnalyzer),
            typeof(Psh1309UnsafeRegisterAnalyzer),
            typeof(Psh1310UseAwaitUsingAnalyzer),
            typeof(Psh1311RemovePassThroughStateMachineAnalyzer),
            typeof(Psh1312ReturnCompletedTaskOverNullAnalyzer),
            typeof(Psh1313CallAsyncInAsyncContextAnalyzer),
            typeof(Psh1315NoBlockingWaitAnalyzer),
            typeof(Psh1316ConsumeValueTaskOnceAnalyzer),
            typeof(Psh1317PassCancellationTokenAnalyzer),
            typeof(Psh1318AsyncOptionsValidationAnalyzer),
            typeof(Psh1319PassMemberCancellationTokenAnalyzer),
        ],
        [
            typeof(Psh1300PreferLockTypeCodeFixProvider),
            typeof(Psh1303NoThreadSleepInAsyncCodeFixProvider),
            typeof(Psh1307VolatileInterlockedFieldCodeFixProvider),
            typeof(Psh1308CompletedTaskCodeFixProvider),
            typeof(Psh1309UnsafeRegisterCodeFixProvider),
            typeof(Psh1310UseAwaitUsingCodeFixProvider),
            typeof(Psh1311RemovePassThroughStateMachineCodeFixProvider),
            typeof(Psh1312ReturnCompletedTaskOverNullCodeFixProvider),
            typeof(Psh1313CallAsyncInAsyncContextCodeFixProvider),
            typeof(Psh1315NoBlockingWaitCodeFixProvider),
            typeof(Psh1316ConsumeValueTaskOnceCodeFixProvider),
            typeof(Psh1317PassCancellationTokenCodeFixProvider),
        ]);

    /// <summary>Class members aimed at PSH1300 to PSH1319.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        private readonly object _gate# = new();

        public void Locked#()
        {
            lock (_gate#)
            {
                Console.WriteLine();
            }
        }

        private static readonly object SyncRoot# = new object();

        public static void StaticLocked#()
        {
            lock (SyncRoot#)
            {
            }
        }

        private readonly object _a#= new(), _b# = new();

        public void Both#()
        {
            lock (_a#)
            {
                lock (_b#)
                {
                }
            }
        }
        """,
        """
        private readonly object _mixed# = new();

        public void Mixed#()
        {
            lock (_mixed#)
            {
            }

            Monitor.Pulse(_mixed#);
        }

        private readonly object _exposed# = new();

        public object Exposed#() => _exposed#;

        private object _notReadonly# = new();

        public void NotReadonly#()
        {
            lock (_notReadonly#)
            {
            }
        }

        public void ThisLock#()
        {
            lock (this)
            {
            }
        }

        private readonly object _inLambda# = new();

        public Action Lambda#() => () =>
        {
            lock (_inLambda#)
            {
            }
        };
        """,
        """
        public async Task Sleepy#()
        {
            Thread.Sleep(10);
            await Task.Yield();
        }

        public async Task Span#()
        {
            System.Threading.Thread.Sleep(TimeSpan.FromMilliseconds(5));
            await Task.Yield();
        }

        public void Sync#()
        {
            Thread.Sleep(10);
        }

        public Func<Task> Lambda#() => async () =>
        {
            Thread.Sleep(1);
            await Task.Yield();
        };

        public async Task Local#()
        {
            void Inner()
            {
                Thread.Sleep(1);
            }

            Inner();
            await Task.Yield();
        }

        public async Task LocalAsync#()
        {
            async Task Inner()
            {
                Thread.Sleep(1);
                await Task.Yield();
            }

            await Inner();
        }

        public async Task Nested#()
        {
            await Task.Run(() => Thread.Sleep(1));
        }

        public Task NotAsync#()
        {
            Thread.Sleep(1);
            return Task.CompletedTask;
        }

        public async ValueTask ValueTaskSleep#()
        {
            Thread.Sleep(2);
            await Task.Yield();
        }
        """,
        """
        public async Task Poll#(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(1000, token);
                Console.WriteLine();
            }
        }

        public async Task Forever#()
        {
            while (true)
            {
                await Task.Delay(1000);
            }
        }

        public async Task DoWhile#()
        {
            do
            {
                await Task.Delay(10).ConfigureAwait(false);
            }
            while (DateTime.UtcNow.Year < 2000);
        }

        public async Task Assigned#()
        {
            while (true)
            {
                var task = Task.Delay(10);
                await task;
            }
        }

        public async Task ForLoop#()
        {
            for (var i = 0; i < 3; i++)
            {
                await Task.Delay(10);
            }
        }

        public async Task Branch#()
        {
            while (true)
            {
                if (DateTime.UtcNow.Year > 3000)
                {
                    await Task.Delay(10);
                }
            }
        }

        public async Task<int> Counter#()
        {
            var count = 0;
            while (count < 3)
            {
                await Task.Delay(1);
                count++;
            }

            return count;
        }

        public async Task Outside#()
        {
            await Task.Delay(10);
        }
        """,
        """
        private bool _initialized#;

        public void Init#()
        {
            if (_initialized#)
            {
                return;
            }

            _initialized# = true;
            Console.WriteLine();
        }

        private bool _done#;

        public void Done#()
        {
            if (!_done#)
            {
                Console.WriteLine();
                _done# = true;
            }
        }

        private static bool s_ready#;

        public static void Ready#()
        {
            if (s_ready#) return;
            s_ready# = true;
        }

        public bool Started# { get; private set; }

        public void Start#()
        {
            if (Started#)
            {
                return;
            }

            Started# = true;
        }
        """,
        """
        private bool _locked#;

        private readonly object _gate# = new();

        public void Locked#()
        {
            lock (_gate#)
            {
                if (_locked#) return;
                _locked# = true;
            }
        }

        private volatile bool _volatile#;

        public void Volatile#()
        {
            if (_volatile#) return;
            _volatile# = true;
        }

        private int _flag#;

        public void Latch#()
        {
            if (Interlocked.Exchange(ref _flag#, 1) == 1)
            {
                return;
            }

            Console.WriteLine();
        }

        private bool _never#;

        public void NeverSet#()
        {
            if (_never#)
            {
                return;
            }

            Console.WriteLine();
        }
        """,
        """
        private int _count#;

        public void Increment#()
        {
            Interlocked.Increment(ref _count#);
        }

        public int Read#() => _count#;

        public void Reset#()
        {
            _count# = 0;
        }

        public void Bump#()
        {
            _count#++;
        }

        public int Compare#() => Interlocked.CompareExchange(ref _count#, 1, 0) + _count#;
        """,
        """
        private long _total#;

        public void Add#(long value)
        {
            Interlocked.Add(ref _total#, value);
            _total# += 1;
        }

        private object? _slot#;

        public void Swap#()
        {
            Interlocked.Exchange(ref _slot#, new object());
        }

        public bool IsSet#() => _slot# != null;

        private static int s_shared#;

        public static void StaticIncrement#()
        {
            Interlocked.Increment(ref s_shared#);
        }

        public static int StaticRead#() => s_shared#;

        public sealed class Nested#
        {
            private int _inner;

            public void Run()
            {
                Interlocked.Increment(ref _inner);
                _inner = 3;
            }
        }

        private int _plain#;

        public int Plain#() => _plain# + 1;
        """,
        """
        public Task Done#() => Task.FromResult(0);

        public Task Local#()
        {
            Task task = Task.FromResult(true);
            return task;
        }

        public Task<int> Typed#() => Task.FromResult(1);

        public Task Property# => Task.FromResult(1);

        public Func<Task> Lambda#() => () => Task.FromResult(0);

        public async Task Await#()
        {
            await Task.FromResult(0);
        }

        public Task Generic#() => Task.FromResult<object?>(null);

        public Task Default#() => Task.FromResult(default(int));

        public Task Conditional#(bool flag) => flag ? Task.FromResult(1) : Task.CompletedTask;
        """,
        """
        public IDisposable Register#(CancellationToken token) => token.Register(static state => Console.WriteLine(state), new object());

        public IDisposable NoState#(CancellationToken token) => token.Register(() => Console.WriteLine());

        public IDisposable Context#(CancellationToken token) => token.Register(state => Console.WriteLine(state), this, false);

        public IDisposable TwoArguments#(CancellationToken token) => token.Register((state, inner) => Console.WriteLine(inner.IsCancellationRequested), this);

        public IDisposable Unsafe#(CancellationToken token) => token.UnsafeRegister(state => Console.WriteLine(state), this);

        public IDisposable Method#(CancellationToken token) => token.Register(Callback#, this);

        private static void Callback#(object? state)
        {
        }

        public IDisposable FromSource#(CancellationTokenSource source) => source.Token.Register(state => { }, null);
        """,
        """
        public async Task Using#()
        {
            using var stream = new MemoryStream();
            await Task.Yield();
        }

        public async Task Block#()
        {
            using (var writer = new StringWriter())
            {
                writer.Write("x");
            }

            await Task.Yield();
        }

        public async Task Expression#()
        {
            using (new MemoryStream())
            {
                await Task.Yield();
            }
        }

        public async Task Plain#()
        {
            using var cts = new CancellationTokenSource();
            await Task.Yield();
        }

        public void Sync#()
        {
            using var stream = new MemoryStream();
        }

        public Func<Task> Lambda#() => async () =>
        {
            using var stream = new MemoryStream();
            await Task.Yield();
        };

        public async Task Local#()
        {
            async Task Inner()
            {
                using var reader = new StreamReader(new MemoryStream());
                await Task.Yield();
            }

            await Inner();
        }

        public async Task Already#()
        {
            await using var stream = new MemoryStream();
        }

        public async Task Two#()
        {
            using Stream first = new MemoryStream(), second = new MemoryStream();
            await Task.Yield();
        }

        public async Task Http#()
        {
            using var client = new System.Net.Http.HttpClient();
            await Task.Yield();
        }
        """,
        """
        private static Task Inner#() => Task.CompletedTask;

        private static Task<int> InnerValue#() => Task.FromResult(1);

        public async Task PassThrough#() => await Inner#();

        public async Task<int> PassValue#()
        {
            return await InnerValue#();
        }

        public async Task Body#()
        {
            await Inner#();
        }

        public async Task Configured#()
        {
            await Inner#().ConfigureAwait(false);
        }

        public async Task<int> WithTry#()
        {
            try
            {
                return await InnerValue#();
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task Two#()
        {
            await Inner#();
            await Inner#();
        }

        public async Task Using#()
        {
            using var stream = new MemoryStream();
            await Inner#();
        }

        public async Task<int> Transform#()
        {
            var value = await InnerValue#();
            return value + 1;
        }

        public Func<Task> Lambda#() => async () => await Inner#();

        public async Task Local#()
        {
            async Task Forward() => await Inner#();
            await Forward();
        }

        public async ValueTask Value#() => await Inner#();

        public async Task Statement#()
        {
            await Inner#();
            Console.WriteLine();
        }
        """,
        """
        public Task Null#()
        {
            return null!;
        }

        public Task<int> NullTyped#()
        {
            return null;
        }

        public Task Default#()
        {
            return default!;
        }

        public Task<int> DefaultTyped#() => default(Task<int>)!;

        public Task Expression#() => null!;

        public Task Property#
        {
            get { return null!; }
        }

        public Func<Task> Lambda#() => () => null!;

        public Task Conditional#(bool flag) => flag ? null! : Task.CompletedTask;

        public Task Local#()
        {
            Task Inner() => null!;
            return Inner();
        }

        public async Task Async#()
        {
            await Task.Yield();
        }
        """
    ];

    /// <summary>Statements aimed at PSH1300 to PSH1319.</summary>
    private static readonly string[] Statements =
    [
        "Thread.Sleep(1);",
        """
        var task# = Task.Delay(1);
        task#.Wait();
        """,
        """
        var value# = Task.FromResult(a).Result;
        a = value#;
        """,
        "Task.Delay(1).GetAwaiter().GetResult();",
        """
        var source# = new CancellationTokenSource();
        using (source#)
        {
            source#.Token.Register(() => a++);
        }
        """,
        """
        var gate# = new object();
        lock (gate#)
        {
            a++;
        }
        """,
        """
        var done# = false;
        if (!done#)
        {
            done# = true;
        }
        """,
        """
        using var stream# = new MemoryStream();
        a += stream#.ReadByte();
        """,
        """
        var started# = Task.Run(() => a);
        a += started#.Result;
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
