// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the concurrency analyzers and code fixes PSH1303 to PSH1317 with generated programs.</summary>
public class ConcurrencyRulesPsh1303ToPsh1317FuzzTests
{
    /// <summary>The concurrency analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Psh1303NoThreadSleepInAsyncAnalyzer),
            typeof(Psh1305NoConcurrentSnapshotEnumerationAnalyzer),
            typeof(Psh1308CompletedTaskAnalyzer),
            typeof(Psh1309UnsafeRegisterAnalyzer),
            typeof(Psh1310UseAwaitUsingAnalyzer),
            typeof(Psh1311RemovePassThroughStateMachineAnalyzer),
            typeof(Psh1312ReturnCompletedTaskOverNullAnalyzer),
            typeof(Psh1315NoBlockingWaitAnalyzer),
            typeof(Psh1316ConsumeValueTaskOnceAnalyzer),
            typeof(Psh1317PassCancellationTokenAnalyzer),
        ],
        [
            typeof(Psh1303NoThreadSleepInAsyncCodeFixProvider),
            typeof(Psh1305NoConcurrentSnapshotEnumerationCodeFixProvider),
            typeof(Psh1308CompletedTaskCodeFixProvider),
            typeof(Psh1309UnsafeRegisterCodeFixProvider),
            typeof(Psh1310UseAwaitUsingCodeFixProvider),
            typeof(Psh1311RemovePassThroughStateMachineCodeFixProvider),
            typeof(Psh1312ReturnCompletedTaskOverNullCodeFixProvider),
            typeof(Psh1315NoBlockingWaitCodeFixProvider),
            typeof(Psh1316ConsumeValueTaskOnceCodeFixProvider),
            typeof(Psh1317PassCancellationTokenCodeFixProvider),
        ]);

    /// <summary>Class members aimed at PSH1303 to PSH1317.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public async Task Wait#() { Thread.Sleep(10); await Task.Yield(); }
        public async Task Span#() { Thread.Sleep(TimeSpan.FromMilliseconds(5)); }
        public void Sync#() { Thread.Sleep(1); }
        public async Task Qualified#(int ms) { System.Threading.Thread.Sleep(ms); await Task.CompletedTask; }
        public Func<Task> Lambda# => async () => { Thread.Sleep(1); await Task.Yield(); };
        public async ValueTask Value#() { Thread.Sleep(1); await Task.Yield(); }
        public async Task Expression#() => Thread.Sleep(1);
        """,
        """
        public async Task Branch#(bool b) { if (b) Thread.Sleep(1); else Thread.Sleep(2); await Task.Yield(); }
        public async Task Loop#(int n) { for (var i = 0; i < n; i++) { Thread.Sleep(10); } await Task.Yield(); }
        public async Task Local#() { void Inner() { Thread.Sleep(1); } Inner(); await Task.Yield(); }
        public async Task Action#() { Action act = () => Thread.Sleep(1); act(); await Task.Yield(); }
        public async Task Guarded#() { try { Thread.Sleep(1); } finally { await Task.Yield(); } }
        public async void Void#() { Thread.Sleep(1); await Task.Yield(); }
        ##if DEBUG
        public async Task Conditional#() { Thread.Sleep(1); await Task.Yield(); }
        ##endif
        """,
        """
        private readonly System.Collections.Concurrent.ConcurrentDictionary<string, int> _map# = new();
        public int Keys#() { var total = 0; foreach (var k in _map#.Keys) { total += k.Length; } return total; }
        public int Values#() => _map#.Values.Sum();
        public List<string> Copy#() => _map#.Keys.ToList();
        public int Count#() => _map#.Values.Count;
        public bool Has#(string k) => _map#.Keys.Contains(k);
        public int[] Where#() => _map#.Values.Where(v => v > 1).ToArray();
        public int Plain#(Dictionary<string, int> d) { var total = 0; foreach (var k in d.Keys) { total += k.Length; } return total; }
        """,
        """
        public Task Plain#() => Task.FromResult(0);
        public Task Null#() { return Task.FromResult<object?>(null); }
        public Task<int> Typed#() => Task.FromResult(1);
        public async Task Awaited#() { await Task.FromResult(1); }
        public Task Cond#(bool b) { if (b) return Task.FromResult(1); return Task.CompletedTask; }
        public ValueTask Value#() => new ValueTask(Task.FromResult(1));
        public Func<Task> Lambda# => () => Task.FromResult(true);
        public Task Arg#(int x) => Task.FromResult(x);
        """,
        """
        public CancellationTokenRegistration One#(CancellationToken t) => t.Register(() => { });
        public CancellationTokenRegistration State#(CancellationToken t) => t.Register(state => Console.Write(state), 5);
        public CancellationTokenRegistration Sync#(CancellationToken t) => t.Register(() => { }, true);
        public CancellationTokenRegistration Async#(CancellationToken t) => t.Register(() => { }, false);
        public CancellationTokenRegistration Unsafe#(CancellationToken t) => t.UnsafeRegister(_ => { }, null);
        public void Using#(CancellationToken t) { using var reg = t.Register(() => { }); }
        public CancellationTokenRegistration Static#(CancellationToken t) => t.Register(static () => { });
        """,
        """
        public async Task Read#(string path) { using var stream = new FileStream(path, FileMode.Open); await stream.ReadAsync(new byte[1]); }
        public async Task Block#() { using (var ms = new MemoryStream()) { await ms.FlushAsync(); } }
        public async Task Multi#() { using var a = new MemoryStream(); using var b = new MemoryStream(); await Task.Yield(); }
        public async Task NoAwait#() { using var ms = new MemoryStream(); }
        public void Sync#() { using var ms = new MemoryStream(); }
        public async Task Existing#() { await using var ms = new MemoryStream(); await Task.Yield(); }
        public async Task Expression#(Stream s) { using (s) { await s.FlushAsync(); } }
        """,
        """
        public async Task Nested#() { using (var ms = new MemoryStream()) using (var w = new StreamWriter(ms)) { await w.WriteAsync("x"); } }
        public async Task Local#() { async Task Inner() { using var ms = new MemoryStream(); await Task.Yield(); } await Inner(); }
        public async IAsyncEnumerable<int> Iter#() { using var ms = new MemoryStream(); yield return 1; await Task.Yield(); }
        public Func<Task> Lambda# => async () => { using var ms = new MemoryStream(); await Task.Yield(); };
        public async Task Declared#() { using MemoryStream ms = new(); await Task.Yield(); }
        public async Task Both#() { using var ms = new MemoryStream(); using var sr = new StringReader("x"); await Task.Yield(); }
        public async Task Try#() { try { using var ms = new MemoryStream(); await Task.Yield(); } finally { Console.Write(1); } }
        public async Task Generic#<T>(T d) where T : IDisposable, IAsyncDisposable { using (d) { await Task.Yield(); } }
        public async ValueTask Value#() { using var ms = new MemoryStream(); await Task.Yield(); }
        """,
        """
        public async Task<int> Pass#(Task<int> t) { return await t; }
        public async Task Void#(Task t) { await t; }
        public async Task<int> Arrow#() => await Task.FromResult(1);
        public async Task Configured#() { await Task.Delay(1).ConfigureAwait(false); }
        public async ValueTask<int> Value#(ValueTask<int> v) => await v;
        public async Task Caught#(Task t) { try { await t; } catch (Exception) { Console.Write(1); } }
        public async Task<int> Disposing#(Task<int> t) { using var d = new MemoryStream(); return await t; }
        public async Task Two#(Task a, Task b) { await a; await b; }
        public async Task<string> Stored#(Task<string> t) { var r = await t; return r; }
        public async Task<int> Branch#(Task<int> t, bool b) { if (b) return await t; return 0; }
        public async Task Return#(Task t) { await t; return; }
        public async Task<int> NestedAwait#(Task<int> t) => await Task.FromResult(await t);
        public async Task<int> NestedBlockAwait#(Task<int> t) { return await Task.FromResult(await t); }
        public async Task NestedStatementAwait#(Task<int> t) { await Task.Delay(await t); }
        public async Task NestedLambda#(Task t) => await Task.Run(async () => await t);
        """,
        """
        public Task Null#() { return null; }
        public Task<string> Text#() { return null; }
        public Task Arrow#() => null;
        public Task<int[]> Array#() { return null; }
        public ValueTask Value#() => default;
        public Task Cond#(bool b) { if (b) { return null; } return Task.CompletedTask; }
        public Func<Task> Lambda# => () => null;
        public Task? Nullable#() => null;
        public Task Ternary#(bool b) => b ? null : Task.CompletedTask;
        public Task<List<int>> List#() => null;
        public Task<int> Default#() => default;
        public Task Cast#() => default(Task);
        """,
        """
        public int Result#(Task<int> t) => t.Result;
        public void Wait#(Task t) => t.Wait();
        public int Awaiter#(Task<int> t) => t.GetAwaiter().GetResult();
        public void All#(Task a, Task b) => Task.WaitAll(a, b);
        public int Any#(Task a, Task b) => Task.WaitAny(a, b);
        public bool Timed#(Task t) => t.Wait(100);
        public async Task<int> InAsync#(Task<int> t) { await Task.Yield(); return t.Result; }
        public async Task<int> After#(Task<int> t) { await t; return t.Result; }
        public int Done#(Task<int> t) { if (t.IsCompleted) { return t.Result; } return 0; }
        public int Whole#() => Task.FromResult(1).Result;
        """,
        """
        public int Run#() => Task.Run(() => 1).Result;
        public void Void#(Task t) { t.GetAwaiter().GetResult(); }
        public int Value#(ValueTask<int> v) => v.AsTask().Result;
        public int Lambda#(Task<int> t) { Func<int> f = () => t.Result; return f(); }
        public int Loop#(IEnumerable<Task<int>> tasks) { var total = 0; foreach (var t in tasks) { total += t.Result; } return total; }
        public int Continue#(Task<int> t) { return t.ContinueWith(x => x.Result).Result; }
        public int Success#(Task<int> t) => t.IsCompletedSuccessfully ? t.Result : 0;
        public int WhenAll#(Task<int> a, Task<int> b) { Task.WhenAll(a, b).Wait(); return a.Result + b.Result; }
        public int Locked#(Task<int> t) { lock (this) { return t.Result; } }
        public bool Token#(Task t, CancellationToken token) { t.Wait(token); return true; }
        """,
        """
        public int Else#(Task<int> t) { if (!t.IsCompleted) { return 0; } else { return t.Result; } }
        public int ElseSuccess#(Task<int> t) { if (!t.IsCompletedSuccessfully) { return 0; } else { return t.Result; } }
        public int ElseBare#(Task<int> t) { if (!t.IsCompleted) return 0; else return t.Result; }
        public int ElseIf#(Task<int> t, bool flag) { if (!t.IsCompleted) { return 0; } else if (flag) { return t.Result; } else { return -1; } }
        public int ElseNested#(Task<int> t) { if (!t.IsCompleted) { return 0; } else { if (t.IsCompleted) { return t.Result; } return 1; } }
        public int ElseWait#(Task t) { if (!t.IsCompleted) { return 0; } else { t.Wait(); return 1; } }
        """,
        """
        public int PositiveElse#(Task<int> t) { if (t.IsCompleted) { return 0; } else { return t.Result; } }
        public int OtherTask#(Task<int> t, Task<int> u) { if (!u.IsCompleted) { return 0; } else { return t.Result; } }
        public int ElseLambda#(Task<int> t) { if (!t.IsCompleted) { return 0; } else { Func<int> f = () => t.Result; return f(); } }
        public int ThenBranch#(Task<int> t) { if (!t.IsCompleted) { return t.Result; } else { return 0; } }
        """,
        """
        public ValueTask<int> Make#() => new ValueTask<int>(1);
        public async Task Twice#() { var v = Make#(); await v; await v; }
        public async Task TwiceAsTask#() { var v = Make#(); var a = v.AsTask(); var b = v.AsTask(); await Task.WhenAll(a, b); }
        public async Task<int> Once#() { var v = Make#(); return await v; }
        public async Task<int> Result#() { var v = Make#(); return v.Result + v.Result; }
        public async Task Loop#() { var v = Make#(); for (var i = 0; i < 2; i++) { await v; } }
        public async Task Branch#(bool b) { var v = Make#(); if (b) { await v; } else { await v; } }
        public async Task Reassign#() { var v = Make#(); await v; v = Make#(); await v; }
        """,
        """
        public ValueTask<int> Make#() => new ValueTask<int>(1);
        public void Consume#(ValueTask<int> v) { }
        public async Task Handoff#() { var v = Make#(); Consume#(v); await v; }
        public async Task Plain#() { ValueTask v = default; await v; await v; }
        public int Sync#() { var v = Make#(); return v.GetAwaiter().GetResult() + v.GetAwaiter().GetResult(); }
        public async Task Param#(ValueTask<int> v) { await v; await v; }
        public async Task Configure#() { var v = Make#(); await v.ConfigureAwait(false); await v; }
        public async Task Lambda#() { var v = Make#(); Func<Task> f = async () => await v; await f(); await v; }
        public async Task<int> Ternary#(bool b) { var v = Make#(); return b ? await v : await v; }
        public async Task Copy#() { var v = Make#(); var t = v.AsTask(); await t; await t; }
        public async Task Check#() { var v = Make#(); if (v.IsCompleted) { _ = v.Result; } await v; }
        """,
        """
        public Task Delay#(CancellationToken cancellationToken) => Task.Delay(10);
        public async Task Read#(Stream s, byte[] b, CancellationToken cancellationToken) { await s.ReadAsync(b, 0, b.Length); }
        public async Task Write#(Stream s, byte[] b, CancellationToken token) { await s.WriteAsync(b, 0, b.Length); await s.FlushAsync(); }
        public Task Copy#(Stream a, Stream b, CancellationToken ct) => a.CopyToAsync(b);
        public async Task<string?> Line#(TextReader r, CancellationToken ct) { return await r.ReadLineAsync(); }
        public Task Run#(CancellationToken ct) => Task.Run(() => { });
        public async Task Already#(CancellationToken ct) { await Task.Delay(1, ct); }
        public async Task NoToken#() { await Task.Delay(1); }
        """,
        """
        public async Task Lambda#(CancellationToken ct) { Func<Task> f = async () => await Task.Delay(1); await f(); }
        public Task None#(CancellationToken ct) => Task.Delay(1, CancellationToken.None);
        public async Task<string> Http#(System.Net.Http.HttpClient c, CancellationToken ct) => await c.GetStringAsync("http://localhost");
        public async Task Wait#(SemaphoreSlim s, CancellationToken ct) { await s.WaitAsync(); s.Release(); }
        public async Task Each#(IAsyncEnumerable<int> source, CancellationToken ct) { await foreach (var i in source) { Console.Write(i); } }
        public async Task Files#(string p, CancellationToken ct) { await File.ReadAllTextAsync(p); await File.WriteAllTextAsync(p, "x"); }
        public async Task Optional#(CancellationToken ct = default) { await Task.Delay(1); }
        public async Task Channel#(System.Threading.Channels.ChannelReader<int> r, CancellationToken ct) { await r.ReadAsync(); }
        """,
    ];

    /// <summary>Statements aimed at PSH1303 to PSH1317.</summary>
    private static readonly string[] Statements =
    [
        """
        Thread.Sleep(10);
        """,
        """
        Thread.Sleep(TimeSpan.FromMilliseconds(a));
        """,
        """
        var cd# = new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
        foreach (var k# in cd#.Keys)
        {
            a += k#.Length;
        }
        """,
        """
        var values# = new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
        a += values#.Values.Sum();
        """,
        """
        Task done# = Task.FromResult(a);
        a += done#.IsCompleted ? 1 : 0;
        """,
        """
        using var source# = new CancellationTokenSource();
        using var registration# = source#.Token.Register(() => Console.Write(a));
        """,
        """
        Task<int> ready# = Task.FromResult(a);
        a += ready#.Result;
        """,
        """
        Task.FromResult(a).Wait();
        """,
        """
        a += Task.Run(() => 1).GetAwaiter().GetResult();
        """,
        """
        Task? missing# = null;
        a += missing# is null ? 1 : 0;
        """,
        """
        ##if DEBUG
        Thread.Sleep(1);
        ##endif
        a++;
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
