// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the ASP.NET Core analyzer and code fix PSH1506 with generated programs.</summary>
public class AspNetCoreRulesPsh1506ToPsh1506FuzzTests
{
    /// <summary>The ASP.NET Core analyzer and code fix under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [typeof(Psh1506SynchronousBodyIoAnalyzer)],
        [typeof(Psh1506SynchronousBodyIoCodeFixProvider)]);

    /// <summary>Class members aimed at PSH1506.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public int Read#(Stream body, byte[] buffer) => body.Read(buffer, 0, buffer.Length);
        public void Write#(Stream body, byte[] buffer) { body.Write(buffer, 0, buffer.Length); }
        public string All#(Stream body) { using var reader = new StreamReader(body); return reader.ReadToEnd(); }
        public void Text#(Stream body) { using var writer = new StreamWriter(body); writer.Write("text"); writer.WriteLine("line"); }
        """,
        """
        public async Task<int> ReadAsync#(Stream body, byte[] buffer) => await body.ReadAsync(buffer, 0, buffer.Length);
        public async Task WriteAsync#(Stream body, byte[] buffer) { await body.WriteAsync(buffer, 0, buffer.Length); }
        public void Copy#(Stream body, Stream target) { body.CopyTo(target); }
        public int Span#(Stream body, byte[] buffer) => body.Read(buffer.AsSpan());
        public void Flush#(Stream body) { body.Flush(); }
        """,
        """
        public async Task<string> Mixed#(Stream body)
        {
            using var reader = new StreamReader(body);
            var first = reader.ReadToEnd();
            await Task.Yield();
            return first;
        }

        public Func<Stream, int> Lambda# => body => body.ReadByte();
        """,
    ];

    /// <summary>Statements aimed at PSH1506.</summary>
    private static readonly string[] Statements =
    [
        """
        using var stream# = new MemoryStream();
        stream#.Write(new byte[] { 1 }, 0, 1);
        a += (int)stream#.Length;
        """,
        """
        using var reader# = new StringReader(s);
        a += reader#.ReadToEnd().Length;
        """,
    ];

    /// <summary>Verifies no generated program crashes this analyzer or is broken by its code fix.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
