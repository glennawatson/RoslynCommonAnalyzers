// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the logging analyzers SST2600 and SST2601 with generated programs.</summary>
/// <remarks>
/// The compilation references only the .NET platform assemblies, so <c>Microsoft.Extensions.Logging</c> does not
/// exist. The snippets declare look-alike logger types with the same simple names, and call the real legacy
/// tracing and debug methods, which drives every syntactic filter and the paths that reject the wrong type.
/// </remarks>
public class LoggingRulesSst2600ToSst2601FuzzTests
{
    /// <summary>The logging analyzers under test. Neither has a code fix.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst2600LegacyTracingAnalyzer),
            typeof(Sst2601LoggerMemberNamingAnalyzer),
        ],
        []);

    /// <summary>Class members aimed at SST2600 and SST2601.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public class LoggerHost#
        {
            public interface ILogger
            {
            }

            public interface ILogger<T> : ILogger
            {
            }

            public interface IHasLogger
            {
                ILogger Logger { get; }

                ILogger Log { get; }
            }

            private ILogger? _logger;
            private ILogger? _log;
            private ILogger? logger;
            private ILogger? _myLogger;
            private readonly ILogger<int>? _typed;
            private static ILogger? _staticLogger;
            private ILogger? _first, _second;
            internal ILogger? Internal;
            protected ILogger? Protected;
            public ILogger? Logger;
            public static ILogger? StaticLogger;
            public ILogger? Other { get; set; }
            private ILogger? Hidden { get; set; }
            private static ILogger? StaticHidden { get; set; }
            public ILogger? Log { get; }
            public ILogger<string>? TypedProperty { get; }
            public System.Collections.Generic.List<ILogger>? Many;
        }
        """,
        """
        public sealed class ExplicitLogger#
        {
            public interface ILogger
            {
            }

            public interface IHasLogger
            {
                ILogger Logger { get; }
            }

            public sealed class Host : IHasLogger
            {
                ILogger IHasLogger.Logger => null!;

                private ILogger? _logger;

                private ILogger? Wrong { get; }

                public ILogger? Logger2 { get; }
            }
        }
        """,
        """
        public static class Tracer#
        {
            public static void Write(string message)
            {
            }

            public static void WriteLine(string message)
            {
            }

            public static void WriteIf(bool condition, string message)
            {
            }
        }

        public void LookAlikeTrace#(string text, bool flag)
        {
            Tracer#.Write(text);
            Tracer#.WriteLine(text);
            Tracer#.WriteIf(flag, text);
        }
        """,
        """
        public void RealTrace#(string text, bool flag)
        {
            System.Diagnostics.Trace.Write(text);
            System.Diagnostics.Trace.WriteLine(text);
            System.Diagnostics.Trace.WriteIf(flag, text);
            System.Diagnostics.Trace.WriteLineIf(flag, text);
            System.Diagnostics.Trace.TraceInformation(text);
            System.Diagnostics.Debug.WriteLine(text);
            System.Diagnostics.Debug.Write(text);
        }
        """,
        """
        public void ExpressionTrace#(string text) => System.Diagnostics.Trace.WriteLine(text);

        public Action<string> TraceDelegate# = message => System.Diagnostics.Trace.Write(message);

        public int TraceInConditional#(string text, bool flag) => flag ? Math.Max(1, text.Length) : 0;
        """,
    ];

    /// <summary>Statements aimed at SST2600 and SST2601.</summary>
    private static readonly string[] Statements =
    [
        """
        System.Diagnostics.Trace.WriteLine(s);
        """,
        """
        System.Diagnostics.Trace.Write(s);
        System.Diagnostics.Trace.WriteIf(a > 0, s);
        System.Diagnostics.Trace.WriteLineIf(a > 0, s);
        """,
        """
        System.Diagnostics.Debug.WriteLine(s);
        """,
        """
        System.Diagnostics.Trace.TraceError(s);
        """,
        """
        Action<string> write# = text# => System.Diagnostics.Trace.WriteLine(text#);
        write#(s);
        """,
        """
        void Write#(string text) => System.Diagnostics.Trace.WriteLine(text);
        Action<string> method# = Write#;
        method#(s);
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
