// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the correctness analyzers from SST2400 to SST2474 with generated programs.</summary>
/// <remarks>
/// The logging rules (SST2438 to SST2442) and the MEF rules (SST2472 to SST2474) need Microsoft.Extensions.Logging and
/// System.ComponentModel.Composition, which the fuzz compilation does not reference, so those snippets are lookalikes
/// that must stay silent.
/// </remarks>
public class CorrectnessRulesSst2400ToSst2474FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(LoggerCallAnalyzer),
            typeof(LoopConditionAnalyzer),
            typeof(MefContractAnalyzer),
            typeof(OverrideParameterContractAnalyzer),
            typeof(Sst2400SwappedArgumentsAnalyzer),
            typeof(Sst2401CatchNullReferenceAnalyzer),
            typeof(Sst2402StaticFieldWrittenInConstructorAnalyzer),
            typeof(Sst2403ThisEscapesConstructorAnalyzer),
            typeof(Sst2404IteratorValidatesTooLateAnalyzer),
            typeof(Sst2405DebuggerDisplayNamesMissingMemberAnalyzer),
            typeof(Sst2407EventNeverRaisedAnalyzer),
            typeof(Sst2408StringBuilderNeverReadAnalyzer),
            typeof(Sst2409ThrowsGeneralExceptionAnalyzer),
            typeof(Sst2410DisposableNeverDisposedAnalyzer),
            typeof(Sst2416SignedRemainderTestAnalyzer),
            typeof(Sst2418DiscardedImmutableResultAnalyzer),
            typeof(Sst2420IndexOfSkipsFirstAnalyzer),
            typeof(Sst2421ReadonlyGenericFieldWriteAnalyzer),
            typeof(Sst2423DisposableReturnedFromUsingAnalyzer),
            typeof(Sst2425BaseCallDropsOptionalArgumentAnalyzer),
            typeof(Sst2427HidingGeneralOverloadAnalyzer),
            typeof(Sst2428StaticInitializerReadsLaterFieldAnalyzer),
            typeof(Sst2430SerializationCallbackSignatureAnalyzer),
            typeof(Sst2431ToStringReturnsNullAnalyzer),
            typeof(Sst2432RedundantGetTypeAnalyzer),
        ],
        []);

    /// <summary>Class members aimed at SST2400 to SST2474.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public void Copy#(string source, string target) { }

        public void Run#(string source, string target) => Copy#(target, source);
        """,
        """
        public void Move#(int origin, int destination) { }

        public void Swap#(int origin, int destination)
        {
            Move#(destination, origin);
        }
        """,
        """
        public void Fine#(string source, string target) { }

        public void CallFine#(string source, string target) => Fine#(source, target);
        """,
        """
        public void Mixed#(string source, string target, int count) { }

        public void CallMixed#(string source, string target) => Mixed#(target, source, 1);
        """,
        """
        public static int Divide#(int numerator, int denominator) => numerator - denominator;

        public static int CallDivide#(int numerator, int denominator) => Divide#(denominator, numerator);
        """,
        """
        public sealed class Pair#
        {
            public Pair#(string first, string second) { }

            public static Pair# Create(string first, string second) => new Pair#(second, first);
        }
        """,
        """
        public void Generic#<T>(T source, T target) { }

        public void CallGeneric#(string source, string target) => Generic#(target, source);
        """,
        """
        public void Named#(string source, string target) { }

        public void CallNamed#(string source, string target) => Named#(source: target, target: source);
        """,
        """
        public void Printer#(string? value)
        {
            try
            {
                Console.WriteLine(value!.Length);
            }
            catch (NullReferenceException)
            {
                Console.WriteLine("Missing value");
            }
        }
        """,
        """
        public void CatchWithVariable#(string? value)
        {
            try
            {
                Console.WriteLine(value!.Length);
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        """,
        """
        public void CatchWithFilter#(string? value)
        {
            try
            {
                Console.WriteLine(value!.Length);
            }
            catch (NullReferenceException) when (value is null)
            {
                Console.WriteLine("filtered");
            }
        }
        """,
        """
        public void CatchRethrow#(string? value)
        {
            try
            {
                Console.WriteLine(value!.Length);
            }
            catch (NullReferenceException)
            {
                throw;
            }
        }
        """,
        """
        public void CatchGeneral#(string? value)
        {
            try
            {
                Console.WriteLine(value!.Length);
            }
            catch (Exception)
            {
                Console.WriteLine("general");
            }
        }
        """,
        """
        public sealed class Counter#
        {
            public static int Latest;

            public Counter#(int value) => Latest = value;
        }
        """,
        """
        public sealed class StaticProperty#
        {
            public static int Latest { get; set; }

            public StaticProperty#(int value)
            {
                Latest = value;
                Latest += 1;
                Latest++;
            }
        }
        """,
        """
        public sealed class StaticQualified#
        {
            private static string? s_last;

            public StaticQualified#(string value)
            {
                StaticQualified#.s_last = value;
            }
        }
        """,
        """
        public sealed class StaticConstructor#
        {
            private static int s_value;

            static StaticConstructor#() => s_value = 1;

            public StaticConstructor#() { }
        }
        """,
        """
        public sealed class StaticInterlocked#
        {
            private static int s_count;

            public StaticInterlocked#() => Interlocked.Increment(ref s_count);
        }
        """,
        """
        public sealed class StaticLocked#
        {
            private static readonly object s_gate = new();
            private static int s_count;

            public StaticLocked#()
            {
                lock (s_gate)
                {
                    s_count++;
                }
            }
        }
        """,
        """
        public sealed class InstanceField#
        {
            private int _value;

            public InstanceField#(int value) => _value = value;
        }
        """,
        """
        public struct StructCounter#
        {
            public static int Latest;

            public StructCounter#(int value) => Latest = value;
        }
        """,
        """
        public static class Registry#
        {
            public static void Add(object item) { }

            public static event EventHandler? Changed;
        }

        public sealed class Widget#
        {
            public Widget#()
            {
                Registry#.Add(this);
                Name = "widget";
            }

            public string Name { get; }
        }
        """,
        """
        public static class Hub#
        {
            public static event EventHandler? Raised;

            public static Widget2# Instance = null!;
        }

        public sealed class Widget2#
        {
            public Widget2#()
            {
                Hub#.Raised += OnRaised;
                Hub#.Instance = this;
            }

            private void OnRaised(object? sender, EventArgs e) { }
        }
        """,
        """
        public sealed class Starter#
        {
            public Starter#()
            {
                new Thread(Run).Start();
                Task.Run(() => Run());
            }

            private void Run() { }
        }
        """,
        """
        public sealed class LambdaStarter#
        {
            public LambdaStarter#()
            {
                Task.Run(() => Use(this));
                Action action = () => Use(this);
                action();
            }

            private static void Use(object value) { }
        }
        """,
        """
        public sealed class Chained#
        {
            public Chained#() : this(0) { }

            public Chained#(int value) { Value = value; }

            public int Value { get; }
        }
        """,
        """
        public sealed class AssignLast#
        {
            private readonly List<object> _items = new();

            public AssignLast#()
            {
                Name = "ready";
                _items.Add(this);
            }

            public string Name { get; }
        }
        """,
        """
        public class VirtualBase#
        {
            public VirtualBase#()
            {
                Init();
            }

            protected virtual void Init() { }
        }

        public sealed class VirtualDerived# : VirtualBase#
        {
            private readonly string _name = "derived";

            protected override void Init() => Console.WriteLine(_name);
        }
        """,
        """
        public sealed class PassThisToOther#
        {
            public PassThisToOther#()
            {
                Other#.Take(this);
            }

            public sealed class Other#
            {
                public static void Take(PassThisToOther# value) { }
            }
        }
        """,
        """
        public IEnumerable<int> Range#(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            yield return count;
        }
        """,
        """
        public IEnumerable<string> NullGuard#(string? text)
        {
            if (text is null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            yield return text;
        }
        """,
        """
        public IEnumerable<int> GuardAfterYield#(int count)
        {
            yield return 1;
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
        }
        """,
        """
        public IEnumerable<int> SplitGuard#(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            return Iterate#(count);
        }

        private static IEnumerable<int> Iterate#(int count)
        {
            yield return count;
        }
        """,
        """
        public IEnumerable<int> LocalIterator#(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));

            IEnumerable<int> Iterate()
            {
                yield return count;
            }

            return Iterate();
        }
        """,
        """
        public async IAsyncEnumerable<int> AsyncGuard#(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            await Task.Yield();
            yield return count;
        }
        """,
        """
        public IEnumerable<int> MultipleGuards#(string? text, int count)
        {
            if (text is null) throw new ArgumentNullException(nameof(text));
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            Console.WriteLine(text);
            yield return count;
        }
        """,
        """
        public IEnumerable<int> NoGuard#(int count)
        {
            yield return count;
            yield break;
        }
        """,
        """
        public IEnumerator<int> Enumerator#(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            yield return count;
        }
        """,
        """
        [System.Diagnostics.DebuggerDisplay("Order {Total}")]
        public sealed class Order#
        {
            public decimal Amount { get; }
        }
        """,
        """
        [System.Diagnostics.DebuggerDisplay("Order {Amount}")]
        public sealed class GoodOrder#
        {
            public decimal Amount { get; }
        }
        """,
        """
        [System.Diagnostics.DebuggerDisplay("{Describe()} {Missing}")]
        public sealed class MethodOrder#
        {
            public string Describe() => "x";
        }
        """,
        """
        [System.Diagnostics.DebuggerDisplay("Count = {Count + 1}, {Name,nq}")]
        public sealed class Formatted#
        {
            public int Count { get; }

            public string Name { get; } = "";
        }
        """,
        """
        [System.Diagnostics.DebuggerDisplay("{{literal}} {Value}", Name = "{Label}", Type = "{TypeName}")]
        public sealed class Named#
        {
            public int Value { get; }

            public string Label { get; } = "";
        }
        """,
        """
        [System.Diagnostics.DebuggerDisplay("{_field} {s_static} {Const}")]
        public sealed class Fields#
        {
            private int _field;

            private static int s_static;

            private const int Const = 1;
        }
        """,
        """
        [System.Diagnostics.DebuggerDisplay("{Inherited}")]
        public sealed class Derived# : Parent#
        {
        }

        public class Parent#
        {
            public int Inherited { get; }
        }
        """,
        """
        [System.Diagnostics.DebuggerDisplay("{Value} {Other}")]
        public struct Display#
        {
            public int Value;
        }
        """,
        """
        [System.Diagnostics.DebuggerDisplay("{this.Value} {Value.ToString()} {Value > 1}")]
        public sealed class Expressions#
        {
            public int Value { get; }
        }
        """,
        """
        [System.Diagnostics.DebuggerDisplay("no holes")]
        public sealed class Plain#
        {
        }
        """,
        """
        [System.Diagnostics.DebuggerDisplay("{Value")]
        public sealed class Broken#
        {
            public int Value { get; }
        }
        """,
        """
        public event EventHandler? Started#;
        """,
        """
        public event EventHandler? Raised#;

        public void Fire#() => Raised#?.Invoke(this, EventArgs.Empty);
        """,
        """
        public event EventHandler? RaisedLocal#;

        public void FireLocal#()
        {
            var handler = RaisedLocal#;
            handler?.Invoke(this, EventArgs.Empty);
        }
        """,
        """
        public static event EventHandler? StaticEvent#;
        """,
        """
        private EventHandler? _custom#;

        public event EventHandler Custom#
        {
            add => _custom# += value;
            remove => _custom# -= value;
        }
        """,
        """
        public event Action<int>? Generic#;

        public void RaiseGeneric#(int value) => Generic#?.Invoke(value);
        """,
        """
        public event EventHandler? Assigned#;

        public void Clear#() => Assigned# = null;
        """,
        """
        public event EventHandler? Unsubscribed#;

        public void Detach#(EventHandler handler) => Unsubscribed# -= handler;
        """,
        """
        public event EventHandler? Passed#;

        public void Forward#(Action<EventHandler?> consumer) => consumer(Passed#);
        """,
        """
        public sealed class Service#
        {
            public event EventHandler? Started;

            public event EventHandler? Stopped;

            public void Stop() => Stopped?.Invoke(this, EventArgs.Empty);
        }
        """,
        """
        private readonly StringBuilder _builder# = new();

        public void Append#(string text) => _builder#.Append(text);
        """,
        """
        private readonly StringBuilder _read# = new();

        public string Read#(string text)
        {
            _read#.Append(text);
            return _read#.ToString();
        }
        """,
        """
        public void Report#(string[] lines)
        {
            var builder = new StringBuilder();
            foreach (var line in lines)
            {
                builder.AppendLine(line);
            }
        }
        """,
        """
        public string ReportReturned#(string[] lines)
        {
            var builder = new StringBuilder();
            foreach (var line in lines)
            {
                builder.AppendLine(line);
            }

            return builder.ToString();
        }
        """,
        """
        public int ReportLength#(string[] lines)
        {
            var builder = new StringBuilder();
            builder.Append(lines.Length);
            return builder.Length;
        }
        """,
        """
        public void ReportPassed#(string[] lines)
        {
            var builder = new StringBuilder();
            builder.Append(lines.Length);
            Console.WriteLine(builder);
        }
        """,
        """
        public StringBuilder ReportReturnedBuilder#(string[] lines)
        {
            var builder = new StringBuilder();
            builder.Append(lines.Length);
            return builder;
        }
        """,
        """
        public void ReportChained#(string[] lines)
        {
            var builder = new StringBuilder().Append("x").AppendLine();
            builder.Append(lines.Length);
        }
        """,
        """
        public string Check#(string? value) => value ?? throw new Exception("missing");
        """,
        """
        public void ThrowGeneral#()
        {
            throw new Exception();
        }
        """,
        """
        public void ThrowSystem#()
        {
            throw new SystemException("system");
        }
        """,
        """
        public void ThrowApplication#()
        {
            throw new ApplicationException("application");
        }
        """,
        """
        public void ThrowInner#(Exception inner)
        {
            throw new Exception("wrapped", inner);
        }
        """,
        """
        public void ThrowSpecific#()
        {
            throw new InvalidOperationException("specific");
        }
        """,
        """
        public sealed class CustomException# : Exception
        {
        }

        public void ThrowCustom#()
        {
            throw new CustomException#();
        }
        """,
        """
        public void Rethrow#()
        {
            try
            {
                Console.WriteLine(1);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        """,
        """
        public Func<int> ThrowLambda#() => () => throw new Exception("lambda");
        """,
        """
        public int ThrowExpression#(int value) => value > 0 ? value : throw new Exception("negative");
        """,
        """
        public void Write#()
        {
            var stream = new MemoryStream();
            stream.WriteByte(1);
        }
        """,
        """
        public void WriteUsing#()
        {
            using var stream = new MemoryStream();
            stream.WriteByte(1);
        }
        """,
        """
        public void WriteUsingBlock#()
        {
            using (var stream = new MemoryStream())
            {
                stream.WriteByte(1);
            }
        }
        """,
        """
        public void WriteDisposed#()
        {
            var stream = new MemoryStream();
            stream.WriteByte(1);
            stream.Dispose();
        }
        """,
        """
        public void WriteFinally#()
        {
            var stream = new MemoryStream();
            try
            {
                stream.WriteByte(1);
            }
            finally
            {
                stream.Dispose();
            }
        }
        """,
        """
        public MemoryStream WriteReturned#()
        {
            var stream = new MemoryStream();
            stream.WriteByte(1);
            return stream;
        }
        """,
        """
        private MemoryStream? _stored#;

        public void WriteStored#()
        {
            var stream = new MemoryStream();
            _stored# = stream;
        }
        """,
        """
        public void WritePassed#()
        {
            var stream = new MemoryStream();
            Console.WriteLine(stream.Length);
            Consume#(stream);
        }

        private static void Consume#(Stream stream) { }
        """,
        """
        public void WriteWrapped#()
        {
            var writer = new StreamWriter(new MemoryStream());
            writer.Write(1);
        }
        """,
        """
        public void WriteReader#()
        {
            var reader = new StringReader("x");
            Console.WriteLine(reader.ReadToEnd());
        }
        """,
        """
        public void WriteSource#()
        {
            var source = new CancellationTokenSource();
            Console.WriteLine(source.IsCancellationRequested);
        }
        """,
        """
        public void WriteSemaphore#()
        {
            var semaphore = new SemaphoreSlim(1);
            semaphore.Wait();
            semaphore.Release();
        }
        """,
        """
        public sealed class Resource# : IDisposable
        {
            public void Dispose() { }
        }

        public void UseResource#()
        {
            var resource = new Resource#();
            Console.WriteLine(resource);
        }
        """,
        """
        public sealed class Resource2# : IDisposable
        {
            public void Dispose() { }
        }

        public void UseResourceDeclaration#()
        {
            using var resource = new Resource2#();
            Console.WriteLine(resource);
        }
        """,
        """
        public void WriteTernary#(bool flag)
        {
            var stream = flag ? new MemoryStream() : null;
            stream?.WriteByte(1);
        }
        """,
        """
        public void WriteOutVariable#(string text)
        {
            var stream = new MemoryStream();
            var reader = new StreamReader(stream);
            reader.Dispose();
        }
        """,
        """
        public bool IsOdd#(int n) => n %% 2 == 1;
        """,
        """
        public bool IsOddReversed#(int n) => 1 == n %% 2;
        """,
        """
        public bool IsNegativeOdd#(int n) => n %% 2 == -1;
        """,
        """
        public bool IsPositiveRemainder#(int n) => n %% 2 > 0;
        """,
        """
        public bool IsEven#(int n) => n %% 2 == 0;
        """,
        """
        public bool IsNotEvenCheck#(int n) => n %% 2 != 0;
        """,
        """
        public bool IsUnsigned#(uint n) => n %% 2 == 1;
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, []), Set, cancellationToken);
}
