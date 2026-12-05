// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the PSH1300 to PSH1319 concurrency and async analyzers and their code fixes with generated value task and cancellation token programs.</summary>
/// <remarks>
/// PSH1313, PSH1315 and PSH1317 are included because the blocking-wait, async-sibling and cancellation-token helpers
/// in this batch are reached through them.
/// </remarks>
public class ConcurrencyRulesPsh1300ToPsh1319ValueTaskAndCancellationFuzzTests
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
        public async Task Loop#(ValueTask<int> task)
        {
            for (var i = 0; i < 2; i++)
            {
                await task;
            }
        }

        public async Task<int> Copy#(ValueTask<int> task)
        {
            var copy = task;
            var first = await task;
            var second = await copy;
            return first + second;
        }

        public async Task Twice#(ValueTask<int> task)
        {
            await task;
            await task;
        }

        public int Result#(ValueTask<int> task)
        {
            var copy = task;
            return task.Result + copy.Result;
        }

        public Task<int> AsTask#(ValueTask<int> task)
        {
            var copy = task;
            _ = copy.AsTask();
            return task.AsTask();
        }

        public async Task Once#(ValueTask<int> task)
        {
            await task;
        }

        public async Task Plain#(ValueTask task)
        {
            for (var i = 0; i < 2; i++)
            {
                await task;
            }
        }

        public async Task Configured#(ValueTask<int> task)
        {
            while (true)
            {
                await task.ConfigureAwait(false);
            }
        }

        public async Task Declared#()
        {
            ValueTask<int> task = new ValueTask<int>(1);
            for (var i = 0; i < 2; i++)
            {
                await task;
            }
        }

        public async Task Hoisted#()
        {
            var task = new ValueTask<int>(Task.FromResult(1));
            await task;
            var again = task;
            await again;
        }
        """,
        """
        public interface IValidateOptions#<TOptions> where TOptions : class
        {
            string Validate(string? name, TOptions options);
        }

        public interface IAsyncValidateOptions#<TOptions> where TOptions : class
        {
            Task<string> ValidateAsync(string? name, TOptions options);
        }

        public sealed class Blocking# : IValidateOptions#<string>
        {
            public string Validate(string? name, string options) => Load().Result;

            private static Task<string> Load() => Task.FromResult("x");
        }

        public sealed class Waiting# : IValidateOptions#<string>
        {
            public string Validate(string? name, string options)
            {
                Task.Delay(1).Wait();
                return Task.FromResult("x").GetAwaiter().GetResult();
            }
        }

        public sealed class Both# : IValidateOptions#<string>, IAsyncValidateOptions#<string>
        {
            public string Validate(string? name, string options) => Task.FromResult("x").Result;

            public Task<string> ValidateAsync(string? name, string options) => Task.FromResult("x");
        }

        public sealed class Fine# : IValidateOptions#<string>
        {
            public string Validate(string? name, string options) => options;
        }
        """,
        """
        private readonly CancellationToken _token#;

        public Task Delay#() => Task.Delay(10);

        public async Task Awaited#()
        {
            await Task.Delay(10);
            await Task.Delay(1, _token#);
        }

        public Task<int> Read#(Stream stream, byte[] buffer) => stream.ReadAsync(buffer, 0, buffer.Length);

        public static Task StaticMethod#() => Task.Delay(1);

        public Task Local#()
        {
            Task Inner() => Task.Delay(1);
            return Inner();
        }

        public Task Lambda#() => Task.Run(() => Task.Delay(1));
        """,
        """
        private readonly CancellationTokenSource _cts# = new();

        public Task Cts#() => Task.Delay(5);

        public Task Flush#(Stream stream) => stream.FlushAsync();

        public Task<string> Text#(TextReader reader) => reader.ReadToEndAsync();
        """,
        """
        public CancellationToken Token# { get; } = CancellationToken.None;

        public Task Property#() => Task.Delay(5);

        public Task Explicit#() => Task.Delay(5, Token#);
        """,
        """
        public async Task Read#(string path)
        {
            var text = File.ReadAllText(path);
            await Task.Yield();
            Console.WriteLine(text);
        }

        public async Task Write#(string path)
        {
            File.WriteAllText(path, "x");
            await Task.Yield();
        }

        public async Task<int> Stream#(Stream stream, byte[] buffer)
        {
            await Task.Yield();
            return stream.Read(buffer, 0, buffer.Length);
        }

        public async Task Writer#(Stream stream, byte[] buffer)
        {
            stream.Write(buffer, 0, buffer.Length);
            stream.Flush();
            await Task.Yield();
        }

        public async Task Reader#(TextReader reader)
        {
            var line = reader.ReadLine();
            var all = reader.ReadToEnd();
            await Task.Yield();
        }

        public async Task Text#(TextWriter writer)
        {
            writer.Write("x");
            writer.WriteLine("y");
            writer.Flush();
            await Task.Yield();
        }

        public async Task Copy#(Stream source, Stream target)
        {
            source.CopyTo(target);
            await Task.Yield();
        }

        public void Sync#(string path)
        {
            File.ReadAllText(path);
        }

        public Func<Task> Lambda#(string path) => async () =>
        {
            File.ReadAllLines(path);
            await Task.Yield();
        };

        public async Task Lines#(string path)
        {
            foreach (var line in File.ReadAllLines(path))
            {
                Console.WriteLine(line);
            }

            await Task.Yield();
        }
        """,
        """
        public int Result#(Task<int> task) => task.Result;

        public void Wait#(Task task)
        {
            task.Wait();
        }

        public void WaitTimeout#(Task task)
        {
            task.Wait(100);
        }

        public int Awaiter#(Task<int> task) => task.GetAwaiter().GetResult();

        public void WaitAll#(Task first, Task second)
        {
            Task.WaitAll(first, second);
        }

        public int WaitAny#(Task first, Task second) => Task.WaitAny(first, second);

        public int Run#() => Task.Run(() => 1).Result;

        public void Completed#(Task<int> task)
        {
            if (task.IsCompleted)
            {
                _ = task.Result;
            }
        }

        public async Task<int> AfterAwait#(Task<int> task)
        {
            await task;
            return task.Result;
        }

        public async Task Inside#(Task<int> task)
        {
            var value = task.Result;
            await Task.Yield();
        }

        public async Task Delay#()
        {
            Task.Delay(1).Wait();
            await Task.Yield();
        }

        public void Value#(ValueTask<int> task)
        {
            _ = task.Result;
            _ = task.GetAwaiter().GetResult();
        }

        public int Continuation#(Task<int> task) => task.ContinueWith(inner => inner.Result).Result;

        public async Task All#(Task<int> first, Task<int> second)
        {
            await Task.WhenAll(first, second);
            var sum = first.Result + second.Result;
        }

        public int Locked#(Task<int> task)
        {
            lock (this)
            {
                return task.Result;
            }
        }

        public int Lambda#(Task<int> task)
        {
            Func<int> read = () => task.Result;
            return read();
        }
        """,
        """
        public Task Delay#(CancellationToken cancellationToken) => Task.Delay(5);

        public Task<int> Read#(Stream stream, byte[] buffer, CancellationToken cancellationToken) => stream.ReadAsync(buffer, 0, buffer.Length);

        public Task<int> ReadMemory#(Stream stream, byte[] buffer, CancellationToken cancellationToken) => stream.ReadAsync(buffer).AsTask();

        public Task<string> Text#(string path, CancellationToken cancellationToken) => File.ReadAllTextAsync(path);

        public Task<string> Reader#(TextReader reader, CancellationToken cancellationToken) => reader.ReadToEndAsync();

        public Task Run#(CancellationToken cancellationToken) => Task.Run(() => { });

        public Task None#(CancellationToken cancellationToken) => Task.Delay(5, CancellationToken.None);

        public Task Passed#(CancellationToken cancellationToken) => Task.Delay(5, cancellationToken);

        public Task Default#(CancellationToken cancellationToken) => Task.Delay(5, default);

        public Task NoToken#() => Task.Delay(5);
        """,
        """
        public async Task Lambda#(CancellationToken cancellationToken)
        {
            Func<Task> work = () => Task.Delay(1);
            await work();
        }

        public async Task Local#(CancellationToken cancellationToken)
        {
            Task Inner() => Task.Delay(1);
            await Inner();
        }

        public async Task Copy#(Stream source, Stream target, CancellationToken cancellationToken)
        {
            await source.CopyToAsync(target);
        }

        public async Task Flush#(Stream stream, CancellationToken cancellationToken)
        {
            await stream.FlushAsync();
        }

        public async Task Writer#(TextWriter writer, CancellationToken cancellationToken)
        {
            await writer.WriteAsync("x");
            await writer.WriteLineAsync("y");
        }
        """,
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
