// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST2404 to SST2420 correctness analyzers and code fixes with generated programs.</summary>
/// <remarks>
/// SST2414 is reported by the identical branches analyzer and SST2415 by the non-short-circuit operator analyzer.
/// </remarks>
public class CorrectnessRulesSst2404ToSst2420FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst2404IteratorValidatesTooLateAnalyzer),
            typeof(Sst2410DisposableNeverDisposedAnalyzer),
            typeof(IdenticalBranchesAnalyzer),
            typeof(NonShortCircuitOperatorAnalyzer),
            typeof(Sst2416SignedRemainderTestAnalyzer),
            typeof(Sst2417TransposedCompoundAssignmentAnalyzer),
            typeof(Sst2420IndexOfSkipsFirstAnalyzer),
        ],
        [
            typeof(Sst2404IteratorValidatesTooLateCodeFixProvider),
            typeof(Sst2410DisposableNeverDisposedCodeFixProvider),
            typeof(Sst2414DuplicateBranchImplementationCodeFixProvider),
            typeof(Sst2415NonShortCircuitGuardCodeFixProvider),
            typeof(Sst2416SignedRemainderTestCodeFixProvider),
            typeof(Sst2417TransposedCompoundAssignmentCodeFixProvider),
            typeof(Sst2420IndexOfSkipsFirstCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2404 to SST2420.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public IEnumerable<int> Doubled#(int[] values)
        {
            if (values is null)
            {
                throw new ArgumentNullException(nameof(values));
            }

            foreach (var value in values)
            {
                yield return value * 2;
            }
        }
        """,
        """
        public IEnumerable<int> ThrowIfNull#(int[] values)
        {
            ArgumentNullException.ThrowIfNull(values);
            yield return values.Length;
        }

        public IEnumerable<T> Filter#<T>(IEnumerable<T> source, Func<T, bool> predicate)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (predicate == null)
            {
                throw new ArgumentNullException(nameof(predicate));
            }

            foreach (var item in source)
            {
                if (predicate(item))
                {
                    yield return item;
                }
            }
        }
        """,
        """
        public IEnumerable<int> TakeFirst#(int[] values, int count)
        {
            // Validate before iterating.
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }

            var Iterator = 0;
            while (Iterator < count && Iterator < values.Length)
            {
                yield return values[Iterator++];
            }
        }

        public IEnumerable<int> IteratorParameter#(int[] values, int Iterator)
        {
            if (Iterator < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Iterator));
            }

            foreach (var value in values)
            {
                yield return value + Iterator;
            }
        }
        """,
        """
        private bool _ready#;

        public IEnumerable<int> StateCheck#()
        {
            if (!_ready#)
            {
                throw new InvalidOperationException("Not ready.");
            }

            yield return 1;
        }

        public IEnumerable<int> NoCheck#(int[] values)
        {
            foreach (var value in values)
            {
                yield return value;
            }
        }

        public IEnumerable<int> LocalYield#(int[] values)
        {
            if (values is null)
            {
                throw new ArgumentNullException(nameof(values));
            }

            return Inner();

            IEnumerable<int> Inner()
            {
                yield return values.Length;
            }
        }

        public IEnumerable<int> Params#(params int[] values)
        {
            if (values.Length == 0)
            {
                throw new ArgumentException("Empty.", nameof(values));
            }

            yield return values[0];
        }
        """,
        """
        public IEnumerable<int> WithDirective#(int[] values)
        {
            if (values is null)
            {
                throw new ArgumentNullException(nameof(values));
            }

        ##if DEBUG
            Console.WriteLine("debug");
        ##endif
            yield return values.Length;
        }
        """,
        """
        public async IAsyncEnumerable<int> AsyncIterator#(int[] values, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            if (values is null)
            {
                throw new ArgumentNullException(nameof(values));
            }

            foreach (var value in values)
            {
                await Task.Delay(1, cancellationToken);
                yield return value;
            }
        }
        """,
        """
        public void Write#()
        {
            var stream = new MemoryStream();
            stream.WriteByte(1);
        }

        public void WriteExplicit#()
        {
            MemoryStream stream = new MemoryStream();
            stream.WriteByte(1);
        }

        public void WriteTargetTyped#()
        {
            MemoryStream stream = new();
            stream.WriteByte(1);
        }

        public void WriteMultiple#()
        {
            MemoryStream first = new MemoryStream(), second = new MemoryStream();
            first.WriteByte(1);
            second.WriteByte(2);
        }

        public void WriteCommented#()
        {
            // Create the stream.
            var stream = new MemoryStream(); // owned here
            stream.WriteByte(1);
        }
        """,
        """
        private MemoryStream? _stored#;

        public MemoryStream Returned#()
        {
            var stream = new MemoryStream();
            return stream;
        }

        public void Stored#()
        {
            var stream = new MemoryStream();
            _stored# = stream;
        }

        public void Passed#()
        {
            var stream = new MemoryStream();
            Consume#(stream);
        }

        private static void Consume#(Stream stream) => stream.WriteByte(1);

        public void Disposed#()
        {
            var stream = new MemoryStream();
            stream.Dispose();
        }

        public void Closure#()
        {
            var stream = new MemoryStream();
            Action action = () => stream.WriteByte(1);
            action();
        }

        public void InCollection#(List<Stream> streams)
        {
            var stream = new MemoryStream();
            streams.Add(stream);
        }

        public void InLambda#()
        {
            Action action = () =>
            {
                var stream = new MemoryStream();
                stream.WriteByte(1);
            };
            action();
        }

        public void LocalFunctionBody#()
        {
            void Inner()
            {
                var writer = new StringWriter();
                writer.Write("x");
            }

            Inner();
        }

        public int ReadByte#()
        {
            var stream = new MemoryStream(new byte[] { 1 });
            return stream.ReadByte();
        }

        public void TaskValue#()
        {
            var task = new Task(() => { });
            task.Start();
        }
        """,
        """
        public sealed class AsyncResource# : IAsyncDisposable
        {
            public void Touch()
            {
            }

            public ValueTask DisposeAsync() => default;
        }

        public sealed class BothResource# : IDisposable, IAsyncDisposable
        {
            public void Touch()
            {
            }

            public void Dispose()
            {
            }

            public ValueTask DisposeAsync() => default;
        }

        public async Task AsyncOnly#()
        {
            var resource = new AsyncResource#();
            resource.Touch();
            await Task.Yield();
        }

        public void AsyncOnlySynchronous#()
        {
            var resource = new AsyncResource#();
            resource.Touch();
        }

        public async Task BothInAsync#()
        {
            var resource = new BothResource#();
            resource.Touch();
            await Task.Yield();
        }

        public void BothInSync#()
        {
            var resource = new BothResource#();
            resource.Touch();
        }

        public void Lambda#()
        {
            Func<Task> action = async () =>
            {
                var resource = new BothResource#();
                resource.Touch();
                await Task.Yield();
            };
            action();
        }
        """,
        """
        public string Label#(int value) => value switch
        {
            1 => "a",
            2 => "b",
            3 => "a",
            _ => "z",
        };

        public string Wrapped#(int value) => value switch
        {
            1 => "same", // first
            2 => "other",
            3 => "same",
            4 => "same",
            5 => "same",
            6 => "same",
            7 or 8 => "same",
            _ => "z",
        };

        public string Guarded#(int value) => value switch
        {
            1 when value > 0 => "a",
            2 when value > 0 => "a",
            _ => "z",
        };

        public string Declared#(object value) => value switch
        {
            int number => "x",
            long number => "x",
            _ => "z",
        };

        public string Defaulted#(int value) => value switch
        {
            1 => "a",
            _ => "a",
        };
        """,
        """
        public void Statement#(int value)
        {
            switch (value)
            {
                case 1:
                    Console.WriteLine("a");
                    break;
                case 2:
                    Console.WriteLine("b");
                    break;
                case 3:
                    // Same as the first.
                    Console.WriteLine("a");
                    break;
                default:
                    break;
            }
        }

        public void Stacked#(int value)
        {
            switch (value)
            {
                case 1:
                case 2:
                    Console.WriteLine("x");
                    break;
                case 3:
                case 4:
                    Console.WriteLine("x");
                    break;
            }
        }

        public void GotoCase#(int value)
        {
            switch (value)
            {
                case 1:
                    Console.WriteLine("a");
                    goto case 2;
                case 2:
                    Console.WriteLine("a");
                    break;
                case 3:
                    Console.WriteLine("a");
                    goto default;
                default:
                    Console.WriteLine("a");
                    break;
            }
        }

        public void Patterns#(object value)
        {
            switch (value)
            {
                case int number when number > 0:
                    Console.WriteLine("n");
                    break;
                case string text:
                    Console.WriteLine("s");
                    break;
                case long number when number > 0:
                    Console.WriteLine("n");
                    break;
            }
        }

        public void WithDirectives#(int value)
        {
            switch (value)
            {
                case 1:
                    Console.WriteLine("a");
                    break;
        ##if DEBUG
                case 2:
                    Console.WriteLine("b");
                    break;
        ##endif
                case 3:
                    Console.WriteLine("a");
                    break;
            }
        }
        """,
        """
        public int Chain#(int value)
        {
            if (value > 10)
            {
                Console.WriteLine("big");
                return 1;
            }
            else if (value > 5)
            {
                Console.WriteLine("big");
                return 1;
            }
            else
            {
                return 0;
            }
        }
        """,
        """
        public bool Guard#(bool ready) => ready & Compute#();

        public bool EitherGuard#(bool ready) => ready | Compute#();

        public bool Nested#(bool a, bool b, bool c) => (a & b) | Compute#() & c;

        public bool Grouped#(bool a, bool b) => a ^ (a & Compute#()) ^ b;

        public bool Assigned#(bool ready)
        {
            var result = ready & Compute#();
            ready &= Compute#();
            ready |= Compute#();
            return result;
        }

        public static bool Compute#() => true;

        private int _counter#;

        public bool Increment#(bool ready) => ready & _counter#++ > 0;

        public bool Indexed#(bool ready, int[] items) => ready & items[0] > 0;

        public bool Created#(bool ready) => ready & new object().Equals(null);

        public bool Comments#(bool ready) => ready /* left */ & /* right */ Compute#();
        """,
        """
        public bool PlainRead#(bool a, bool b) => a & b;

        public int Bitwise#(int a, int b) => a & b;

        public DayOfWeek Flags#(DayOfWeek a, DayOfWeek b) => a | b;

        public bool? Nullable#(bool? a, bool? b) => a & b;

        public bool InTree#(bool ready)
        {
            System.Linq.Expressions.Expression<Func<bool>> expression = () => ready & Compute#();
            return expression.Compile()();
        }

        private static bool Compute#() => true;
        """,
        """
        public bool IsOdd#(int n) => n %% 2 == 1;

        public bool IsNotOdd#(int n) => n %% 2 != 1;

        public bool Reversed#(int n) => 1 == n %% 2;

        public bool NegativeRemainder#(int n) => n %% 2 == -1;

        public bool OtherDivisor#(int n) => n %% 3 == 1;

        public bool Long#(long n) => n %% 2 == 1;

        public bool Short#(short n) => n %% 2 == 1;

        public bool SignedByte#(sbyte n) => n %% 2 == 1;

        public bool Native#(nint n) => n %% 2 == 1;

        public bool Money#(decimal n) => n %% 2 == 1;

        public bool Big#(System.Numerics.BigInteger n) => n %% 2 == 1;

        public bool Commented#(int n) => n /* value */ %% 2 /* two */ == 1;

        public bool Zero#(int n) => n %% 2 == 0;

        public bool Unsigned#(uint n) => n %% 2 == 1;

        public bool Absolute#(int n) => Math.Abs(n) %% 2 == 1;

        public bool Length#(int[] values) => values.Length %% 2 == 1;

        public bool Dynamic#(int n, int divisor) => n %% divisor == 1;
        """,
        """
        public int Update#(int x)
        {
            x =+ 1;
            x =- 2;
            return x;
        }

        public bool Negate#(bool flag, bool other)
        {
            flag =! other;
            return flag;
        }

        public int Commented#(int x)
        {
            x =+ /* keep */ 3;
            return x;
        }

        public int Fine#(int x)
        {
            x = +1;
            x += 1;
            x =+1;
            return x;
        }

        private int _total#;

        public void Field#() => _total# =- 4;
        """,
        """
        public bool HasChar#(string text) => text.IndexOf('a') > 0;

        public bool Reversed#(string text) => 0 < text.IndexOf('a');

        public bool HasLast#(string text) => text.LastIndexOf('a') > 0;

        public bool HasText#(string text) => text.IndexOf("ab") > 0;

        public bool HasOrdinal#(string text) => text.IndexOf("ab", StringComparison.Ordinal) > 0;

        public bool HasFrom#(string text) => text.IndexOf('a', 1) > 0;

        public bool InArray#(int[] values) => Array.IndexOf(values, 3) > 0;

        public bool InList#(List<int> values) => values.IndexOf(3) > 0;

        public bool InSpan#(ReadOnlySpan<char> text) => text.IndexOf('a') > 0;

        public bool InImmutable#(System.Collections.Immutable.ImmutableArray<int> values) => values.IndexOf(3) > 0;

        public bool Inclusive#(string text) => text.IndexOf('a') >= 0;

        public bool NotMissing#(string text) => text.IndexOf('a') != -1;

        public bool AfterFirst#(string text) => text.IndexOf('a') >= 1;

        public bool Commented#(string text) => text /* value */ .IndexOf('a') /* position */ > 0;
        """,
    ];

    /// <summary>Statements aimed at SST2404 to SST2420.</summary>
    private static readonly string[] Statements =
    [
        "var stream# = new MemoryStream();\nstream#.WriteByte((byte)a);",
        "var writer# = new StringWriter();\nwriter#.Write(s);\na += writer#.ToString().Length;",
        "var odd# = a %% 2 == 1;",
        "var found# = s.IndexOf('a') > 0;",
        "var foundInArray# = Array.IndexOf(xs, a) > 0;",
        "var guard# = a > 0 & xs.Length > 0;",
        "var guardCall# = a > 0 & s.StartsWith('a');",
        "a =+ 2;",
        "a =- 1;",
        "var label# = a switch { 1 => \"x\", 2 => \"y\", 3 => \"x\", _ => \"z\" };",
        """
        switch (a)
        {
            case 1:
                s += "a";
                break;
            case 2:
                s += "b";
                break;
            case 3:
                s += "a";
                break;
        }
        """,
        """
        // A comment before the directive.
        ##if DEBUG
        var debugOnly# = a %% 2 == 1;
        ##else
        var debugOnly# = a %% 2 != 1;
        ##endif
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
