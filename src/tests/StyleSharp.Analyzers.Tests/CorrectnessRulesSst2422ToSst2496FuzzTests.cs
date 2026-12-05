// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST2422 to SST2496 correctness analyzers and their code fixes with generated programs.</summary>
public class CorrectnessRulesSst2422ToSst2496FuzzTests
{
    /// <summary>The line that brings the stub logging namespace into scope for every program.</summary>
    private const string LoggingUsing = "global using Microsoft.Extensions.Logging;";

    /// <summary>A stand-in for the Microsoft.Extensions.Logging types SST2438 and SST2439 resolve by metadata name.</summary>
    private const string LoggingStubs = """
        namespace Microsoft.Extensions.Logging
        {
            public interface ILogger
            {
            }

            public sealed class NullLogger : ILogger
            {
            }

            public static class LoggerExtensions
            {
                public static void LogTrace(this ILogger logger, string? message, params object?[] args) { }

                public static void LogTrace(this ILogger logger, Exception? exception, string? message, params object?[] args) { }

                public static void LogDebug(this ILogger logger, string? message, params object?[] args) { }

                public static void LogDebug(this ILogger logger, Exception? exception, string? message, params object?[] args) { }

                public static void LogInformation(this ILogger logger, string? message, params object?[] args) { }

                public static void LogInformation(this ILogger logger, Exception? exception, string? message, params object?[] args) { }

                public static void LogWarning(this ILogger logger, string? message, params object?[] args) { }

                public static void LogWarning(this ILogger logger, Exception? exception, string? message, params object?[] args) { }

                public static void LogError(this ILogger logger, string? message, params object?[] args) { }

                public static void LogError(this ILogger logger, Exception? exception, string? message, params object?[] args) { }

                public static void LogCritical(this ILogger logger, string? message, params object?[] args) { }

                public static void LogCritical(this ILogger logger, Exception? exception, string? message, params object?[] args) { }
            }
        }
        """;

    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst2422BackingFieldMismatchAnalyzer),
            typeof(Sst2423DisposableReturnedFromUsingAnalyzer),
            typeof(OverrideParameterContractAnalyzer),
            typeof(Sst2431ToStringReturnsNullAnalyzer),
            typeof(Sst2432RedundantGetTypeAnalyzer),
            typeof(Sst2436NullEventRaiseAnalyzer),
            typeof(LoggerCallAnalyzer),
            typeof(Sst2445CultureSensitiveDateFormatAnalyzer),
            typeof(Sst2446DiscardedStreamReadAnalyzer),
            typeof(Sst2447DifferenceComparedToZeroAnalyzer),
            typeof(Sst2452PureVoidMethodAnalyzer),
            typeof(Sst2453NullCoalesceToNullAnalyzer),
            typeof(Sst2459OptionalByRefParameterAnalyzer),
            typeof(Sst2460DefaultValueOnParameterAnalyzer),
            typeof(Sst2466EmptyFinallyClauseAnalyzer),
            typeof(Sst2470FusedSqlKeywordAnalyzer),
            typeof(Sst2486PreferAssemblyLoadAnalyzer),
            typeof(Sst2491AwaitableReturnedFromTeardownAnalyzer),
            typeof(Sst2493NullComparisonOnUnconstrainedGenericAnalyzer),
            typeof(Sst2494ConstantNullCoalesceAnalyzer),
            typeof(Sst2495RedundantFlagsOperandAnalyzer),
            typeof(Sst2496RedundantDisposeAnalyzer),
        ],
        [
            typeof(Sst2422BackingFieldMismatchCodeFixProvider),
            typeof(Sst2423DisposableReturnedFromUsingCodeFixProvider),
            typeof(Sst2426OverrideChangesParamsCodeFixProvider),
            typeof(Sst2431ToStringReturnsNullCodeFixProvider),
            typeof(Sst2432RedundantGetTypeCodeFixProvider),
            typeof(Sst2436NullEventRaiseCodeFixProvider),
            typeof(Sst2438ExceptionDiscardedInCatchCodeFixProvider),
            typeof(Sst2439ExceptionAsTemplateArgumentCodeFixProvider),
            typeof(Sst2445CultureSensitiveDateFormatCodeFixProvider),
            typeof(Sst2446DiscardedStreamReadCodeFixProvider),
            typeof(Sst2447DifferenceComparedToZeroCodeFixProvider),
            typeof(Sst2452PureVoidMethodCodeFixProvider),
            typeof(Sst2453NullCoalesceToNullCodeFixProvider),
            typeof(Sst2459OptionalByRefParameterCodeFixProvider),
            typeof(Sst2460DefaultValueOnParameterCodeFixProvider),
            typeof(Sst2466EmptyFinallyClauseCodeFixProvider),
            typeof(Sst2470FusedSqlKeywordCodeFixProvider),
            typeof(Sst2486PreferAssemblyLoadCodeFixProvider),
            typeof(Sst2491AwaitableReturnedFromTeardownCodeFixProvider),
            typeof(Sst2493NullComparisonOnUnconstrainedGenericCodeFixProvider),
            typeof(Sst2494ConstantNullCoalesceCodeFixProvider),
            typeof(Sst2495RedundantFlagsOperandCodeFixProvider),
            typeof(Sst2496RedundantDisposeCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2422 to SST2496.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        private int _width#;
        private int _height#;

        public int Width#
        {
            get => _height#;
            set => _width# = value;
        }
        """,
        """
        private int _low#;
        private int _high#;

        public int Low#
        {
            get { return this._high#; }
            set
            {
                if (value < 0)
                {
                    return;
                }

                this._low# = value;
            }
        }

        public int High#
        {
            get => _high#;
            init => _high# = value;
        }
        """,
        """
        private int _same#;

        public int Same#
        {
            get => _same#;
            set => _same# = value;
        }

        public int Computed# => _same# * 2;
        """,
        """
        public Stream OpenStream#(string path)
        {
            using var stream = new MemoryStream();
            return stream;
        }

        public IEnumerable<Stream> Streams#()
        {
            using (var stream = new MemoryStream())
            {
                yield return stream;
            }
        }

        public (Stream, int) Pair#()
        {
            using var stream = new MemoryStream();
            return (stream, 1);
        }

        public Stream Owned#()
        {
            var stream = new MemoryStream();
            return stream;
        }

        public Stream Several#()
        {
            using Stream first = new MemoryStream(), second = new MemoryStream();
            return second;
        }
        """,
        """
        public class Logger#
        {
            public virtual void Log(string first, params int[] rest) { }

            public virtual void Write(string first, int[] rest) { }

            public virtual void Opt(int a, params int[] rest) { }
        }

        public class DerivedLogger# : Logger#
        {
            public override void Log(string first, int[] rest) { }

            public override void Write(string first, params int[] rest) { }

            public override void Opt(int a, /* c */ params int[] rest) { }
        }
        """,
        """
        public sealed class Money#
        {
            public override string ToString() => null!;
        }

        public sealed class Maybe#
        {
            private readonly string? _text = null;

            public override string ToString()
            {
                if (_text is null)
                {
                    return null!;
                }

                return _text;
            }
        }

        public sealed class Branch#
        {
            private readonly bool _flag = true;

            public override string ToString() => _flag ? null! : "x";
        }

        public sealed class Cast#
        {
            public override string ToString() => (string)(null!);
        }

        public sealed class Plain#
        {
            public override string ToString() => null;
        }

        public sealed class Fine#
        {
            public override string ToString() => string.Empty;
        }
        """,
        """
        public string Name#(Type type) => type.GetType().Name;

        public string Derived#(System.Reflection.TypeInfo info) => info.GetType().Name;

        public string Conditional#(Type? type) => type?.GetType().Name ?? string.Empty;

        public string Plain#(object value) => value.GetType().Name;
        """,
        """
        public event EventHandler? Changed#;

        public static event EventHandler? Shared#;

        public sealed class Args# : EventArgs
        {
        }

        public event EventHandler<Args#>? Derived#;

        public event EventHandler<EventArgs>? Generic#;

        public void Raise#() => Changed#?.Invoke(null, null!);

        public void Parenthesised#() => Changed#?.Invoke((null)!, (null!));

        public void RaiseDirect#() => Changed#.Invoke(null!, EventArgs.Empty);

        public void RaiseDerived#() => Derived#?.Invoke(this, null!);

        public void RaiseGeneric#() => Generic#?.Invoke(null!, null!);

        public static void RaiseShared#() => Shared#?.Invoke(null, null!);

        public static void Fire#(% target) => target.Changed#?.Invoke(null, EventArgs.Empty);

        public void Proper#() => Changed#?.Invoke(this, EventArgs.Empty);
        """,
        """
        public void Failing#(ILogger logger, Action process)
        {
            try
            {
                process();
            }
            catch (Exception ex)
            {
                logger.LogError("failed to process");
            }
        }

        public void Message#(ILogger logger, Action process)
        {
            try
            {
                process();
            }
            catch (Exception ex)
            {
                logger.LogError("failed {Message}", ex.Message);
                logger.LogCritical("really failed {Message}", ex.Message);
            }
        }

        public void Rethrown#(ILogger logger, Action process)
        {
            try
            {
                process();
            }
            catch (Exception ex)
            {
                logger.LogError("failed to process");
                throw;
            }
        }

        public void Passed#(ILogger logger, Action process)
        {
            try
            {
                process();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "failed to process");
                logger.LogInformation("below the floor");
            }
        }
        """,
        """
        public void Moved#(ILogger logger, Exception ex) => logger.LogError("failed {Ex}", ex);

        public void Both#(ILogger logger, Exception ex, int n) => logger.LogWarning("n {N} and {Ex}", n, ex);

        public void Verbatim#(ILogger logger, Exception ex) => logger.LogError(@"failed {Ex}", ex);

        public void Existing#(ILogger logger, Exception ex, Exception other) => logger.LogError(other, "failed {Ex}", ex);

        public void Derived#(ILogger logger, InvalidOperationException ex)
        {
            logger.LogDebug("bad {Ex} on {Name}", ex, nameof(Derived#));
        }

        public void Transposed#(ILogger logger, int count, string name) => logger.LogInformation("{Name} has {Count}", count, name);

        public void Malformed#(ILogger logger) => logger.LogInformation("open { brace and {} empty and {Dup} {Dup}");

        public void Static#(ILogger logger, Exception ex) => LoggerExtensions.LogError(logger, "failed {Ex}", ex);

        public void ExistingTwice#(ILogger logger, Exception ex, Exception other) => logger.LogWarning(other, "first {Ex} and {Other}", ex, other);

        public void ExistingWithValue#(ILogger logger, Exception ex, Exception other, int n) => logger.LogError(other, "{N} then {Ex}", n, ex);

        public void ExistingStatic#(ILogger logger, Exception ex, Exception other) => LoggerExtensions.LogError(logger, other, "failed {Ex}", ex);

        public void ExistingCaught#(ILogger logger, Exception ex)
        {
            try
            {
                logger.LogInformation("start");
            }
            catch (Exception caught)
            {
                logger.LogError(caught, "failed {Ex}", ex);
            }
        }
        """,
        """
        public async Task Fill#(Stream stream, byte[] buffer)
        {
            await stream.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false);
            await stream.ReadAsync(buffer.AsMemory()).ConfigureAwait(false);
            var pending = stream.ReadAsync(buffer.AsMemory());
            await pending.ConfigureAwait(false);
            var count = await stream.ReadAsync(buffer, 0, buffer.Length);
            await stream.ReadAsync(buffer.AsMemory(), CancellationToken.None);
        }

        public async Task Memory#(MemoryStream stream, Memory<byte> buffer)
        {
            await stream.ReadAsync(buffer).ConfigureAwait(true);
        }

        public async Task<int> Counted#(Stream stream, byte[] buffer)
        {
            return await stream.ReadAsync(buffer, 0, buffer.Length);
        }
        """,
        """
        public bool IsGreater#(int first, int second) => first - second > 0;

        public bool Less#(long first, long second) => 0 > first - second;

        public bool Equal#(int first, int second) => (first - second) == 0;

        public bool Differs#(int first, int second) => first - second != 0 /* trailing */;

        public bool Near#(int first, int second) => first - second > 1;

        public bool Floating#(double first, double second) => first - second > 0;

        public bool Nullable#(int? first, int? second) => first - second > 0;
        """,
        """
        [System.Diagnostics.Contracts.Pure]
        public void Log#(string message) => Console.WriteLine(message);

        [System.Diagnostics.Contracts.Pure]
        public Task Wait#() => Task.CompletedTask;

        /// <summary>Documented.</summary>
        [System.Obsolete("x"), System.Diagnostics.Contracts.Pure]
        public void Both#()
        {
        }

        [System.Diagnostics.Contracts.PureAttribute]
        public ValueTask Pending#() => default;

        [System.Diagnostics.Contracts.Pure]
        public int Value#() => 1;

        [System.Diagnostics.Contracts.Pure]
        public void Out#(out int value) => value = 1;
        """,
        """
        public string Read#(string text) => text ?? null;

        public string Repeat#(string text) => text ?? text;

        public string Member#(Tuple<string> owner) => owner.Item1 ?? owner.Item1;

        public string Defaulted#(string text) => text ?? default;

        public string Calls#(string text) => Get#() ?? Get#();

        private string Get#() => "x";

        public long? Widen#(int? value) => value ?? (int?)null;
        """,
        """
        public void Load#([System.Runtime.InteropServices.Optional] ref int value) => value = 1;

        public void Store#([System.Runtime.InteropServices.Optional] out int value) => value = 1;

        public void Both#([System.Runtime.InteropServices.In, System.Runtime.InteropServices.Optional] ref int value)
        {
        }

        public delegate void Loader#([System.Runtime.InteropServices.Optional] ref int value);

        public void ByValue#([System.Runtime.InteropServices.Optional] int value)
        {
        }
        """,
        """
        public void Connect#([System.ComponentModel.DefaultValue(5)] int retries)
        {
        }

        public void Flagged#([System.ComponentModel.DefaultValueAttribute(true)] bool flag)
        {
        }

        public void Optional#([System.Runtime.InteropServices.Optional, System.ComponentModel.DefaultValue(5)] int retries)
        {
        }

        public void Named#([System.ComponentModel.DefaultValue("x")] string name, [System.ComponentModel.DefaultValue(typeof(int), "5")] int count)
        {
        }

        public sealed record Settings#([System.ComponentModel.DefaultValue(3)] int Retries, [property: System.ComponentModel.DefaultValue(4)] int Timeout);
        """,
        """
        public sealed class Seed#
        {
            public int Value#(int input)
            {
                try
                {
                    return input + 1;
                }
                finally
                {
                }
            }
        }
        """,
        """"
        public string Joined#() => "SELECT * FROM t" + "WHERE id = 1";

        public string Verbatim#() => @"SELECT id FROM t" + @"WHERE id = 1";

        public string Right#() => "SELECT id FROM t " + "WHERE id = 1";

        public string Digit#() => "SELECT id FROM t WHERE x = 1 AND" + "2 = 2";

        public string Lower#() => "select a from t" + "where b = 1";

        public string Insert#() => "INSERT INTO t VALUES (1) ON" + "CONFLICT DO NOTHING";

        public string Raw#() => """SELECT * FROM t""" + "WHERE id = 1";

        public string RightRaw#() => "SELECT * FROM t" + """WHERE id = 1""";

        public string Longer#() => "SELECT * FROM t" + "WHEREVER = 1";

        public string Escaped#() => "SELECT * FROM t\n" + "WHERE id = 1";
        """",
        """
        public System.Reflection.Assembly? Partial#() => System.Reflection.Assembly.LoadWithPartialName("Plugin");

        public System.Reflection.Assembly FromPath#() => System.Reflection.Assembly.LoadFrom("Some.Assembly.dll");

        public System.Reflection.Assembly FromFile#() => System.Reflection.Assembly.LoadFile("/tmp/Some.Assembly.dll");

        public System.Reflection.Assembly ByName#() => System.Reflection.Assembly.Load("Some.Assembly");
        """,
        """
        public Task<string> ReadAll#(string text)
        {
            using var reader = new StringReader(text);
            return reader.ReadToEndAsync();
        }

        private readonly object _gate# = new object();
        private int _count#;

        public Task Locked#()
        {
            lock (_gate#)
            {
                return Task.Delay(1);
            }
        }

        public Task<int> Guarded#()
        {
            try
            {
                return Task.Run(() => 1);
            }
            finally
            {
                _count# = 0;
            }
        }

        public ValueTask<int> Teardown#(Stream stream)
        {
            using (stream)
            {
                return stream.ReadAsync(new byte[1]);
            }
        }

        public Task Local#()
        {
            Task Inner()
            {
                using var writer = new StringWriter();
                return writer.FlushAsync();
            }

            return Inner();
        }

        public Task Completed#()
        {
            using var writer = new StringWriter();
            return Task.CompletedTask;
        }

        public Task<string> Branches#(string text, bool flag)
        {
            using var reader = new StringReader(text);
            if (flag)
            {
                return reader.ReadLineAsync()!;
            }

            return reader.ReadToEndAsync();
        }
        """,
        """
        public bool IsMissing#<T>(T value) => value == null;

        public bool IsPresent#<T>(T value) => value != null;

        public bool Flipped#<T>(T value) => null == value;

        public bool Interface#<T>(T value)
            where T : IDisposable => value == null;

        public bool Reference#<T>(T value)
            where T : class => value == null;

        public bool Pattern#<T>(T value) => value is null;

        public sealed class Box#<T>
        {
            public bool IsEmpty(T value) => /* a */ value /* b */ == /* c */ null;
        }
        """,
        """
        public string First#(string fallback) => default(string) ?? fallback;

        public string Second#(string fallback) => (string?)null ?? fallback;

        public string Third#(string fallback) => (default(string)) ?? fallback;

        private const string? Nothing# = null;

        public string Fourth#(string fallback) => Nothing# ?? fallback;
        """,
        """
        [Flags]
        public enum Access# { None = 0, Read = 1, Write = 2, ReadWrite = Read | Write, Execute = 4 }

        public Access# Get#() => Access#.ReadWrite | Access#.Read;

        public Access# Several#() => Access#.Read | Access#.ReadWrite | Access#.Write;

        public Access# Parenthesised#() => (Access#.Read | Access#.Write) | Access#.Read;

        public Access# Repeated#() => Access#.Read | Access#.Read;

        public Access# Distinct#() => Access#.Read | Access#.Execute | Access#.None;

        public enum Plain# { One = 1, Two = 2 }

        public int Ints#() => (int)Plain#.One | (int)Plain#.One;
        """,
        """
        public sealed class Contour# : IDisposable
        {
            public void Close()
            {
            }

            public void Dispose()
            {
            }
        }

        public int Reuse#(string path)
        {
            using var stream = new MemoryStream();
            var value = stream.ReadByte();
            stream.Dispose();
            using var contour = new Contour#();
            contour.Close();
            contour.Dispose();
            return value;
        }

        public void Closing#(string text)
        {
            using (var reader = new StringReader(text))
            {
                reader.Close();
            }

            using var writer = new StringWriter();
            writer.Close();
        }
        """,
    ];

    /// <summary>Statements aimed at SST2422 to SST2496.</summary>
    private static readonly string[] Statements =
    [
        """
        var name# = typeof(string).GetType().Name;
        a += name#.Length;
        """,
        """
        Type type# = typeof(int);
        a += type#.GetType().FullName?.Length ?? 0;
        """,
        """
        if (a - xs.Length >= 0)
        {
            a++;
        }
        """,
        """
        var ordered# = 0 < a - xs.Length;
        a += ordered# ? 1 : 0;
        """,
        """
        try
        {
            a++;
        }
        finally
        {
        }
        """,
        """
        try
        {
            a++;
        }
        catch (InvalidOperationException)
        {
            a = 0;
        }
        finally
        {
        }
        """,
        """
        try
        {
            var inner# = 1;
            a += inner#;
        }
        finally
        {
            // Kept on purpose.
        }
        """,
        """
        if (a > 100)
            try
            {
                a++;
            }
            finally
            {
            }
        """,
        """
        var text# = s ?? null;
        var other# = s ?? s;
        a += text#.Length + other#.Length;
        """,
        """
        var constant# = default(string) ?? s;
        a += constant#.Length;
        """,
        """
        s = DateTime.Now.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.CurrentCulture);
        """,
        """
        var parsed# = DateTime.ParseExact("01/02/2020", "dd/MM/yyyy", System.Globalization.CultureInfo.CurrentUICulture);
        a += parsed#.Day;
        """,
        """
        s = $"{DateTime.Now:HH:mm:ss}";
        """,
        """
        var time# = TimeOnly.FromDateTime(DateTime.Now);
        s = $"{time#:hh:mm} and {DateOnly.FromDateTime(DateTime.Now):yyyy/MM/dd}";
        """,
        """
        s = TimeSpan.FromSeconds(a).ToString("hh\\:mm", System.Globalization.CultureInfo.CurrentCulture);
        """,
        """
        s = DateTime.Now.ToString("dd'/'MM'/'yyyy", System.Globalization.CultureInfo.CurrentCulture) + DateTime.Now.ToString("O", System.Globalization.CultureInfo.CurrentCulture);
        """,
        """
        var loaded# = System.Reflection.Assembly.LoadFrom("Some.Assembly.dll");
        a += loaded#.GetName().Name?.Length ?? 0;
        """,
        """
        using var stream# = new MemoryStream();
        stream#.WriteByte(1);
        stream#.Dispose();
        """,
        """
        using var reader# = new StringReader(s);
        reader#.Close();
        """,
        """
        using (var writer# = new StringWriter())
        {
            writer#.Write(s);
            writer#.Dispose();
        }
        """,
        """
        ILogger logger# = new NullLogger();
        try
        {
            a = checked(a + 1);
        }
        catch (OverflowException ex#)
        {
            logger#.LogError("overflow");
        }
        """,
        """
        var query# = "SELECT * FROM t" + "WHERE id = 1";
        s = query#;
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(TopLevelSnippetProgramGen.ProgramWith(LoggingUsing, LoggingStubs, [], ClassMembers, Statements), Set, cancellationToken);
}
