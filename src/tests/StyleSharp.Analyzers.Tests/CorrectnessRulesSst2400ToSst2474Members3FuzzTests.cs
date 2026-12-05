// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the same analyzers as <see cref="CorrectnessRulesSst2400ToSst2474FuzzTests"/> with a further set of generated snippets.</summary>
public class CorrectnessRulesSst2400ToSst2474Members3FuzzTests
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
        public interface IService#
        {
        }

        public sealed class ExportLike#Attribute : Attribute
        {
            public ExportLike#Attribute(Type contract) { }
        }

        [ExportLike#(typeof(IService#))]
        public sealed class Widget#
        {
        }

        [ExportLike#(typeof(IService#))]
        public sealed class Service# : IService#
        {
        }
        """,
        """
        public sealed class PartCreationPolicyLike#Attribute : Attribute
        {
        }

        [PartCreationPolicyLike#]
        public sealed class Shared#
        {
        }
        """,
        """
        public void LoopLimit#()
        {
            var limit = 3;
            var index = 0;
            while (index < limit)
            {
                Console.WriteLine(index);
            }
        }
        """,
        """
        public void ForNoAdvance#()
        {
            var limit = 3;
            for (var i = 0; i < limit;)
            {
                Console.WriteLine(i);
            }
        }
        """,
        """
        public void ForNeverRuns#()
        {
            for (var i = 0; i > 10; i++)
            {
                Console.WriteLine(i);
            }
        }
        """,
        """
        public void ForBackwards#()
        {
            for (var i = 10; i < 5; i++)
            {
                Console.WriteLine(i);
            }
        }
        """,
        """
        public void ForWrongDirection#()
        {
            for (var i = 0; i < 10; i--)
            {
                Console.WriteLine(i);
                if (i < -5) break;
            }
        }
        """,
        """
        public void WhileFine#()
        {
            var index = 0;
            while (index < 3)
            {
                index++;
            }
        }
        """,
        """
        public void WhileBreak#()
        {
            var index = 0;
            while (index < 3)
            {
                if (index == 0) break;
            }
        }
        """,
        """
        public void WhileMethodAdvance#()
        {
            var index = 0;
            while (index < 3)
            {
                index = Next#(index);
            }
        }

        private static int Next#(int value) => value + 1;
        """,
        """
        public void WhileRefAdvance#()
        {
            var index = 0;
            while (index < 3)
            {
                Advance#(ref index);
            }
        }

        private static void Advance#(ref int value) => value++;
        """,
        """
        public void WhileFieldAdvance#()
        {
            while (_index# < 3)
            {
                _index#++;
            }
        }

        private int _index#;
        """,
        """
        public void WhileConstant#()
        {
            const int limit = 3;
            var index = 0;
            while (index < limit)
            {
                Console.WriteLine(index);
            }
        }
        """,
        """
        public void DoWhile#()
        {
            var index = 0;
            do
            {
                Console.WriteLine(index);
            }
            while (index < 3);
        }
        """,
        """
        public void WhileTrue#()
        {
            while (true)
            {
                break;
            }
        }
        """,
        """
        public void WhileFalse#()
        {
            while (false)
            {
                Console.WriteLine(1);
            }
        }
        """,
        """
        public void ForConstantFalse#()
        {
            for (var i = 0; 1 > 2; i++)
            {
                Console.WriteLine(i);
            }
        }
        """,
        """
        public void ForEmpty#()
        {
            for (; ; )
            {
                break;
            }
        }
        """,
        """
        public void ForMultiple#()
        {
            for (int i = 0, j = 10; i < j; i++, j--)
            {
                Console.WriteLine(i + j);
            }
        }
        """,
        """
        public void ForLong#()
        {
            for (long i = 0; i < 5L; i += 2)
            {
                Console.WriteLine(i);
            }
        }
        """,
        """
        public void ForDouble#()
        {
            for (var d = 0.0; d < 1.0; d += 0.25)
            {
                Console.WriteLine(d);
            }
        }
        """,
        """
        public void ForNotEqual#()
        {
            for (var i = 0; i != 5; i++)
            {
                Console.WriteLine(i);
            }
        }
        """,
        """
        public void ForLessOrEqual#()
        {
            for (var i = 0; i <= 5; i++)
            {
                Console.WriteLine(i);
            }

            for (var j = 5; j >= 0; j--)
            {
                Console.WriteLine(j);
            }
        }
        """,
        """
        private ref struct RefWriter#<T>
            where T : IDisposable
        {
            private readonly ref T _target;

            public RefWriter#(ref T target) => _target = ref target;

            public void Write(T value) => _target = value;

            public void Close() => _target.Dispose();
        }

        private ref struct ReadOnlyRefView#<T>
            where T : IDisposable
        {
            private readonly ref readonly T _source;

            public ReadOnlyRefView#(in T source) => _source = ref source;

            public void Close() => _source.Dispose();
        }

        private struct ValueView#<T>
            where T : IDisposable
        {
            private readonly T _value;

            public ValueView#(T value) => _value = value;

            public void Close() => _value.Dispose();
        }
        """,
        """
        public async Task<int> Borrow#()
        {
            await using var stream = new MemoryStream();
            await Use#(
                () =>
                {
                    stream.WriteByte(1);
                    return stream;
                },
                CancellationToken.None);
            return (int)stream.Length;
        }

        private static async Task Use#(Func<Stream> borrow, CancellationToken cancellationToken)
        {
            await borrow().FlushAsync(cancellationToken);
        }

        public Stream Returned#()
        {
            using var stream = new MemoryStream();
            return stream;
        }

        public Func<Stream> Callback#()
        {
            using var stream = new MemoryStream();
            return () => stream;
        }
        """,
    ];

    /// <summary>Statements aimed at SST2400 to SST2474.</summary>
    private static readonly string[] Statements =
    [
        """
        try
        {
            a += s.Length;
        }
        catch (NullReferenceException)
        {
            a = 0;
        }
        """,
        """
        try
        {
            a += xs[0];
        }
        catch (NullReferenceException ex#)
        {
            a += ex#.Message.Length;
        }
        """,
        """
        var builder# = new StringBuilder();
        foreach (var x# in xs)
        {
            builder#.Append(x#);
        }
        """,
        """
        var builder# = new StringBuilder();
        builder#.Append(a);
        a += builder#.Length;
        """,
        """
        var builder# = new StringBuilder("x");
        s = builder#.ToString();
        """,
        """
        if (a < 0)
        {
            throw new Exception("negative");
        }
        """,
        """
        if (a < -5)
        {
            throw new SystemException();
        }
        """,
        """
        var value# = s ?? throw new Exception("missing");
        a += value#.Length;
        """,
        """
        if (a == int.MinValue)
        {
            throw new ArgumentException("min");
        }
        """,
        """
        var stream# = new MemoryStream();
        stream#.WriteByte(1);
        """,
        """
        using var stream# = new MemoryStream();
        stream#.WriteByte(1);
        """,
        """
        var stream# = new MemoryStream();
        stream#.Dispose();
        """,
        """
        var reader# = new StringReader("x");
        a += reader#.Read();
        """,
        """
        var odd# = a %% 2 == 1;
        if (odd#)
        {
            a++;
        }
        """,
        """
        var odd# = 1 == a %% 2;
        var negative# = a %% 2 == -1;
        a += odd# || negative# ? 1 : 0;
        """,
        """
        var even# = a %% 2 == 0;
        var positive# = a %% 2 > 0;
        a += even# || positive# ? 1 : 0;
        """,
        """
        var lengthOdd# = xs.Length %% 2 == 1;
        a += lengthOdd# ? 1 : 0;
        """,
        """
        var absOdd# = Math.Abs(a) %% 2 == 1;
        a += absOdd# ? 1 : 0;
        """,
        """
        var date# = DateTime.Now;
        date#.AddDays(1);
        """,
        """
        s.Trim();
        """,
        """
        s.ToUpper();
        s.Replace("a", "b");
        """,
        """
        DateTime.Now.AddDays(1);
        """,
        """
        TimeSpan.FromSeconds(1).Add(TimeSpan.FromSeconds(2));
        """,
        """
        Guid.NewGuid().ToString();
        """,
        """
        var kept# = s.Trim();
        a += kept#.Length;
        """,
        """
        var has# = s.IndexOf('a') > 0;
        a += has# ? 1 : 0;
        """,
        """
        var hasString# = s.IndexOf("a") > 0;
        a += hasString# ? 1 : 0;
        """,
        """
        var hasArray# = Array.IndexOf(xs, 1) > 0;
        a += hasArray# ? 1 : 0;
        """,
        """
        var hasList# = new List<int>(xs).IndexOf(1) > 0;
        a += hasList# ? 1 : 0;
        """,
        """
        var found# = s.IndexOf('a') >= 0;
        var notMissing# = s.IndexOf('a') != -1;
        a += found# && notMissing# ? 1 : 0;
        """,
        """
        var typeName# = typeof(string).GetType().Name;
        a += typeName#.Length;
        """,
        """
        Type type# = typeof(string);
        a += type#.GetType().Name.Length;
        """,
        """
        object boxed# = s;
        a += boxed#.GetType().Name.Length;
        """,
        """
        void Copy#(string source, string target) { }
        Copy#(s, s);
        string source# = s;
        string target# = s;
        Copy#(target#, source#);
        """,
        """
        static int Divide#(int numerator, int denominator) => numerator - denominator;
        var numerator# = a;
        var denominator# = 2;
        a = Divide#(denominator#, numerator#);
        """,
        """
        var index# = 0;
        while (index# < xs.Length)
        {
            a += xs[index#];
        }
        """,
        """
        for (var i# = 0; i# < xs.Length;)
        {
            a += xs[i#];
            if (a > 100) break;
        }
        """,
        """
        for (var i# = 0; i# > 10; i#++)
        {
            a += i#;
        }
        """,
        """
        for (var i# = 10; i# < 5; i#++)
        {
            a += i#;
        }
        """,
        """
        var limit# = 3;
        var count# = 0;
        while (count# < limit#)
        {
            count#++;
        }

        a += count#;
        """,
        """
        var cursor# = 0;
        while (cursor# < xs.Length)
        {
            cursor# = cursor# + 2;
        }

        a += cursor#;
        """,
        """
        for (var i# = 0; i# < 3; i#--)
        {
            a++;
            if (a > 100) break;
        }
        """,
        """
        var total# = 0;
        for (var i# = xs.Length; i# > 0; i#--)
        {
            total# += i#;
        }

        a += total#;
        """,
        """
        Func<int> producer# = () => throw new Exception("lambda");
        a += producer# is null ? 0 : 1;
        """,
        """
        var items# = new List<int>(xs);
        items#.Add(a);
        a = items#.Count;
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
