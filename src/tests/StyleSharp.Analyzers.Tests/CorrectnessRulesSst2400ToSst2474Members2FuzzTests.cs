// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the same analyzers as <see cref="CorrectnessRulesSst2400ToSst2474FuzzTests"/> with a further set of generated snippets.</summary>
public class CorrectnessRulesSst2400ToSst2474Members2FuzzTests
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
        public bool IsLength#(int[] xs) => xs.Length %% 2 == 1;
        """,
        """
        public bool IsAbs#(int n) => Math.Abs(n) %% 2 == 1;
        """,
        """
        public bool IsLong#(long n) => n %% 2L == 1L;
        """,
        """
        public bool IsByte#(byte n) => n %% 2 == 1;
        """,
        """
        public bool IsThree#(int n) => n %% 3 == 1;
        """,
        """
        public bool IsParenthesized#(int n) => (n %% 2) == 1;
        """,
        """
        public bool IsCompound#(int n, int m) => n %% m == 1;
        """,
        """
        public void Advance#(DateTime date)
        {
            date.AddDays(1);
        }
        """,
        """
        public DateTime AdvanceUsed#(DateTime date) => date.AddDays(1);
        """,
        """
        public void Trim#(string text)
        {
            text.Trim();
            text.ToUpper();
            text.Replace("a", "b");
        }
        """,
        """
        public void TimeSpanAdd#(TimeSpan span)
        {
            span.Add(TimeSpan.FromSeconds(1));
        }
        """,
        """
        public void GuidFormat#(Guid value)
        {
            value.ToString();
        }
        """,
        """
        public void DecimalMath#(decimal value)
        {
            Math.Round(value);
            decimal.Round(value, 2);
        }
        """,
        """
        public void ImmutableDiscard#(System.Collections.Immutable.ImmutableList<int> list)
        {
            list.Add(1);
        }
        """,
        """
        public void ImmutableArrayDiscard#(System.Collections.Immutable.ImmutableArray<int> array)
        {
            array.Add(1);
        }
        """,
        """
        public void DiscardAssigned#(DateTime date)
        {
            _ = date.AddDays(1);
        }
        """,
        """
        public void Mutating#(List<int> list, StringBuilder builder)
        {
            list.Add(1);
            builder.Append("x");
        }
        """,
        """
        public bool HasA#(string text) => text.IndexOf('a') > 0;
        """,
        """
        public bool HasAString#(string text) => text.IndexOf("a") > 0;
        """,
        """
        public bool HasAReversed#(string text) => 0 < text.IndexOf('a');
        """,
        """
        public bool HasAOrdinal#(string text) => text.IndexOf("a", StringComparison.Ordinal) > 0;
        """,
        """
        public bool HasAAfterStart#(string text) => text.IndexOf('a', 1) > 0;
        """,
        """
        public bool HasAFine#(string text) => text.IndexOf('a') >= 0;
        """,
        """
        public bool HasANotMissing#(string text) => text.IndexOf('a') != -1;
        """,
        """
        public bool HasAAtLeastOne#(string text) => text.IndexOf('a') >= 1;
        """,
        """
        public bool ArrayHas#(int[] items) => Array.IndexOf(items, 1) > 0;
        """,
        """
        public bool ListHas#(List<int> items) => items.IndexOf(1) > 0;
        """,
        """
        public bool SpanHas#(int[] items) => items.AsSpan().IndexOf(1) > 0;
        """,
        """
        public bool ImmutableHas#(System.Collections.Immutable.ImmutableArray<int> items) => items.IndexOf(1) > 0;
        """,
        """
        public bool LastIndexHas#(string text) => text.LastIndexOf('a') > 0;
        """,
        """
        public bool IndexOfAnyHas#(string text) => text.IndexOfAny(new[] { 'a', 'b' }) > 0;
        """,
        """
        public bool NotZero#(string text) => text.IndexOf('a') > 1;
        """,
        """
        public bool VariableIndex#(string text)
        {
            var index = text.IndexOf('a');
            return index > 0;
        }
        """,
        """
        public interface IPoint#
        {
            int X { get; set; }
        }

        public sealed class Holder#<T> where T : IPoint#
        {
            private readonly T _point;

            public Holder#(T point) => _point = point;

            public void Move() => _point.X = 5;
        }
        """,
        """
        public interface IShape#
        {
            int X { get; set; }

            void Reset();
        }

        public sealed class StructHolder#<T> where T : struct, IShape#
        {
            private readonly T _shape;

            public StructHolder#(T shape) => _shape = shape;

            public void Clear() => _shape.Reset();
        }
        """,
        """
        public interface IBox#
        {
            int X { get; set; }
        }

        public sealed class ClassHolder#<T> where T : class, IBox#
        {
            private readonly T _box;

            public ClassHolder#(T box) => _box = box;

            public void Move() => _box.X = 5;
        }
        """,
        """
        public interface IWriter#
        {
            int X { get; set; }
        }

        public sealed class MutableHolder#<T> where T : IWriter#
        {
            private T _writer;

            public MutableHolder#(T writer) => _writer = writer;

            public void Move() => _writer.X = 5;

            public void ReadOnlyRead() => Console.WriteLine(_writer.X);
        }
        """,
        """
        public sealed class Plain#<T>
        {
            private readonly T _value;

            public Plain#(T value) => _value = value;

            public T Value => _value;
        }
        """,
        """
        public Stream Open#()
        {
            using var stream = new MemoryStream();
            return stream;
        }
        """,
        """
        public Stream OpenBlock#()
        {
            using (var stream = new MemoryStream())
            {
                return stream;
            }
        }
        """,
        """
        public IEnumerable<Stream> Iterate#()
        {
            using var stream = new MemoryStream();
            yield return stream;
        }
        """,
        """
        public int OpenLength#()
        {
            using var stream = new MemoryStream();
            return (int)stream.Length;
        }
        """,
        """
        public Stream OpenWrapped#()
        {
            using var stream = new MemoryStream();
            return new BufferedStream(stream);
        }
        """,
        """
        public Stream OpenNested#(bool flag)
        {
            using var stream = new MemoryStream();
            if (flag)
            {
                return stream;
            }

            return Stream.Null;
        }
        """,
        """
        public MemoryStream OpenCopy#()
        {
            using var stream = new MemoryStream();
            return new MemoryStream(stream.ToArray());
        }
        """,
        """
        public class Base#
        {
            public virtual int Go(int a, int b = 1) => b;
        }

        public class Derived# : Base#
        {
            public override int Go(int a, int b = 2) => b;
        }
        """,
        """
        public class MatchingBase#
        {
            public virtual int Go(int a, int b = 1) => b;
        }

        public class MatchingDerived# : MatchingBase#
        {
            public override int Go(int a, int b = 1) => b;
        }
        """,
        """
        public class DroppedBase#
        {
            public virtual int Go(int a, int b = 1) => b;
        }

        public class DroppedDerived# : DroppedBase#
        {
            public override int Go(int a, int b) => b;
        }
        """,
        """
        public class AddedBase#
        {
            public virtual int Go(int a, int b) => b;
        }

        public class AddedDerived# : AddedBase#
        {
            public override int Go(int a, int b = 3) => b;
        }
        """,
        """
        public class StringBase#
        {
            public virtual void Go(int a, string mode = "fast") { }
        }

        public class StringDerived# : StringBase#
        {
            public override void Go(int a, string mode = "slow") { }
        }
        """,
        """
        public class NullBase#
        {
            public virtual void Go(string? value = null, int count = 0) { }
        }

        public class NullDerived# : NullBase#
        {
            public override void Go(string? value = "x", int count = 1) { }
        }
        """,
        """
        public class ParamsBase#
        {
            public virtual void Log(string first, params int[] rest) { }
        }

        public class ParamsDerived# : ParamsBase#
        {
            public override void Log(string first, int[] rest) { }
        }
        """,
        """
        public class NoParamsBase#
        {
            public virtual void Log(string first, int[] rest) { }
        }

        public class NoParamsDerived# : NoParamsBase#
        {
            public override void Log(string first, params int[] rest) { }
        }
        """,
        """
        public class SameParamsBase#
        {
            public virtual void Log(string first, params int[] rest) { }
        }

        public class SameParamsDerived# : SameParamsBase#
        {
            public override void Log(string first, params int[] rest) { }
        }
        """,
        """
        public class BaseCallBase#
        {
            public virtual void Go(int a, string mode = "fast") { }
        }

        public class BaseCallDerived# : BaseCallBase#
        {
            public override void Go(int a, string mode = "fast")
            {
                base.Go(a);
            }
        }
        """,
        """
        public class BaseCallFullBase#
        {
            public virtual void Go(int a, string mode = "fast") { }
        }

        public class BaseCallFullDerived# : BaseCallFullBase#
        {
            public override void Go(int a, string mode = "fast")
            {
                base.Go(a, mode);
            }
        }
        """,
        """
        public class BaseCallNamedBase#
        {
            public virtual void Go(int a, int b = 1, int c = 2) { }
        }

        public class BaseCallNamedDerived# : BaseCallNamedBase#
        {
            public override void Go(int a, int b = 1, int c = 2)
            {
                base.Go(a, c: c);
                base.Go(a, b);
            }
        }
        """,
        """
        public class BaseCallPropertyBase#
        {
            public virtual int Compute(int a, int scale = 1) => a * scale;
        }

        public class BaseCallPropertyDerived# : BaseCallPropertyBase#
        {
            public override int Compute(int a, int scale = 1) => base.Compute(a) + 1;
        }
        """,
        """
        public class BaseCallOtherBase#
        {
            public virtual void Go(int a, int b = 1) { }

            public void Other(int a, int b = 1) { }
        }

        public class BaseCallOtherDerived# : BaseCallOtherBase#
        {
            public override void Go(int a, int b = 1)
            {
                base.Other(a);
                Other(a);
            }
        }
        """,
        """
        public class HidingBase#
        {
            public virtual void Handle(string message) { }
        }

        public class HidingDerived# : HidingBase#
        {
            public void Handle(object message) { }
        }
        """,
        """
        public class HidingNewBase#
        {
            public virtual void Handle(string message) { }
        }

        public class HidingNewDerived# : HidingNewBase#
        {
            public new void Handle(object message) { }
        }
        """,
        """
        public class HidingTwoBase#
        {
            public virtual void Handle(string message, int count) { }
        }

        public class HidingTwoDerived# : HidingTwoBase#
        {
            public void Handle(object message, int count) { }

            public void Handle(object message) { }
        }
        """,
        """
        public class HidingRefBase#
        {
            public virtual void Handle(ref string message) { }
        }

        public class HidingRefDerived# : HidingRefBase#
        {
            public void Handle(ref object message) { }
        }
        """,
        """
        public interface IMessage#
        {
        }

        public class HidingInterfaceBase#
        {
            public virtual void Handle(MessageImpl# message) { }
        }

        public sealed class MessageImpl# : IMessage#
        {
        }

        public class HidingInterfaceDerived# : HidingInterfaceBase#
        {
            public void Handle(IMessage# message) { }
        }
        """,
        """
        public class HidingGenericBase#
        {
            public virtual void Handle<T>(T message) where T : class { }
        }

        public class HidingGenericDerived# : HidingGenericBase#
        {
            public void Handle(object message) { }
        }
        """,
        """
        public class HidingStaticBase#
        {
            public static void Handle(string message) { }
        }

        public class HidingStaticDerived# : HidingStaticBase#
        {
            public static void Handle(object message) { }
        }
        """,
        """
        public static readonly string Full# = "root" + Suffix#;

        public static readonly string Suffix# = "/v1";
        """,
        """
        public static readonly string Early# = "root";

        public static readonly string Late# = Early# + "/v1";
        """,
        """
        public static readonly int Count# = Limit# + 1;

        public const int Limit# = 3;
        """,
        """
        public static int First# = Second# + 1;

        public static int Second# { get; } = 2;
        """,
        """
        public static int Method# = Compute#();

        public static int Later# = 4;

        private static int Compute#() => Later#;
        """,
        """
        public static int Chain1# = Chain2# + Chain3#;

        public static int Chain2# = 1;

        public static int Chain3# = 2;
        """,
        """
        public static class Endpoints#
        {
            public static readonly string Full = "root" + Suffix;

            public static readonly string Suffix = "/v1";
        }
        """,
        """
        public static class Other#
        {
            public static readonly string Value = "x";
        }

        public static readonly string FromOther# = Other#.Value + Later#;

        public static readonly string Later# = "later";
        """,
        """
        public static string Lambda# = ((Func<string>)(() => Late#))();

        public static string Late# = "late";
        """,
        """
        [System.Runtime.Serialization.OnDeserialized]
        private void AfterLoad#(int version)
        {
        }
        """,
        """
        [System.Runtime.Serialization.OnDeserialized]
        private void AfterLoadGood#(System.Runtime.Serialization.StreamingContext context)
        {
        }
        """,
        """
        [System.Runtime.Serialization.OnDeserializing]
        private void BeforeLoad#(System.Runtime.Serialization.StreamingContext context)
        {
        }
        """,
        """
        [System.Runtime.Serialization.OnSerializing]
        private void BeforeSave#(System.Runtime.Serialization.StreamingContext context)
        {
        }
        """,
        """
        [System.Runtime.Serialization.OnSerialized]
        private void AfterSave#(System.Runtime.Serialization.StreamingContext context)
        {
        }
        """,
        """
        [System.Runtime.Serialization.OnSerialized]
        public int WrongReturn#(System.Runtime.Serialization.StreamingContext context) => 1;
        """,
        """
        [System.Runtime.Serialization.OnSerializing]
        public void WrongVisibility#(System.Runtime.Serialization.StreamingContext context)
        {
        }
        """,
        """
        [System.Runtime.Serialization.OnDeserializing]
        private static void WrongStatic#(System.Runtime.Serialization.StreamingContext context)
        {
        }
        """,
        """
        [System.Runtime.Serialization.OnDeserialized]
        private void NoParameters#()
        {
        }
        """,
        """
        [System.Runtime.Serialization.OnSerialized]
        private void TwoParameters#(System.Runtime.Serialization.StreamingContext context, int extra)
        {
        }
        """,
        """
        [System.Runtime.Serialization.OnDeserialized]
        private void RefParameter#(ref System.Runtime.Serialization.StreamingContext context)
        {
        }
        """,
        """
        [System.Runtime.Serialization.OnSerializing]
        private void Generic#<T>(System.Runtime.Serialization.StreamingContext context)
        {
        }
        """,
        """
        [System.Runtime.Serialization.OnDeserialized]
        [System.Runtime.Serialization.OnSerialized]
        private void Both#(System.Runtime.Serialization.StreamingContext context)
        {
        }
        """,
        """
        public sealed class Money#
        {
            public override string ToString() => null!;
        }
        """,
        """
        public sealed class MoneyBlock#
        {
            public override string ToString()
            {
                return null!;
            }
        }
        """,
        """
        public sealed class MoneyDefault#
        {
            public override string ToString() => default!;
        }
        """,
        """
        public sealed class MoneyNullable#
        {
            public override string? ToString() => null;
        }
        """,
        """
        public sealed class MoneyConditional#
        {
            private readonly string? _text;

            public override string ToString() => _text ?? null!;
        }
        """,
        """
        public sealed class MoneyBranches#
        {
            private readonly bool _flag;

            public override string ToString()
            {
                if (_flag)
                {
                    return null!;
                }

                return "money";
            }
        }
        """,
        """
        public sealed class MoneyLambda#
        {
            public override string ToString()
            {
                Func<string?> inner = () => null;
                return inner() ?? "money";
            }
        }
        """,
        """
        public sealed class MoneyFine#
        {
            public override string ToString() => string.Empty;
        }
        """,
        """
        public sealed class MoneyOverload#
        {
            public string ToString(string format) => null!;
        }
        """,
        """
        public struct MoneyStruct#
        {
            public override string ToString() => null!;
        }
        """,
        """
        public sealed record MoneyRecord#(int Amount)
        {
            public override string ToString() => null!;
        }
        """,
        """
        public string Name#(Type type) => type.GetType().Name;
        """,
        """
        public string FullName#(Type type) => type.GetType().FullName!;
        """,
        """
        public bool SameType#(Type type) => type.GetType() == typeof(Type);
        """,
        """
        public string FromObject#(object value) => value.GetType().Name;
        """,
        """
        public string FromString#(string value) => value.GetType().Name;
        """,
        """
        public string FromTypeof#() => typeof(int).GetType().Name;
        """,
        """
        public string FromThis#() => GetType().GetType().Name;
        """,
        """
        public string? Conditional#(Type? type) => type?.GetType().Name;
        """,
        """
        public string FromTypeInfo#(System.Reflection.TypeInfo info) => info.GetType().Name;
        """,
        """
        public string FromLocal#()
        {
            Type type = typeof(string);
            return type.GetType().Name;
        }
        """,
        """
        public interface ILogger#
        {
            void LogError(string message);

            void LogError(Exception exception, string message);

            void LogInformation(string message, params object[] args);
        }

        public void Log#(ILogger# logger, Exception ex, int first, int second)
        {
            try
            {
                Console.WriteLine(first);
            }
            catch (Exception)
            {
                logger.LogError("failed to process");
            }

            logger.LogError(ex, "failed {Ex}");
            logger.LogInformation("{First} {Second}", second, first);
            logger.LogInformation("{Item Count} items", first);
            logger.LogInformation("{Id} then {Id}", first, second);
        }
        """,
        """
        public sealed class LoggerExtensions#
        {
            public void LogWarning(string message, params object[] args) { }
        }

        public void CallLookalike#(LoggerExtensions# logger, int value)
        {
            logger.LogWarning("{Value} and {Value}", value, value);
            logger.LogWarning($"{value}");
        }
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
