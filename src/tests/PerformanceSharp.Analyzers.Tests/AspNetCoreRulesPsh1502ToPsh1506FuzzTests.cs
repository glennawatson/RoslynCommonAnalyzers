// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the PSH1502 to PSH1506 ASP.NET Core analyzers and their code fixes with generated programs.</summary>
/// <remarks>
/// The fuzz compilation references only the .NET platform assemblies, so the ASP.NET Core types these rules look for
/// are absent. The snippets use stand-in types of the same shape, which keeps the syntactic gates and the
/// silent-when-absent path under test.
/// </remarks>
public class AspNetCoreRulesPsh1502ToPsh1506FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Psh1502LazyEnumerableRouteResultAnalyzer),
            typeof(Psh1503PreferOutputCachingAnalyzer),
            typeof(Psh1505PreferExceptionHandlerAnalyzer),
            typeof(Psh1506SynchronousBodyIoAnalyzer),
        ],
        [
            typeof(Psh1506SynchronousBodyIoCodeFixProvider),
        ]);

    /// <summary>Class members aimed at PSH1502 to PSH1506.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        private static void MapGet#(string pattern, Delegate handler)
        {
        }

        public void Deferred#()
        {
            MapGet#("/items", () => Enumerable.Range(0, 3).Select(i => i * 2));
        }

        public void DeferredTask#()
        {
            MapGet#("/task", async () => await Task.FromResult(Enumerable.Range(0, 3).Where(i => i > 1)));
        }

        public void Materialized#()
        {
            MapGet#("/list", () => Enumerable.Range(0, 3).ToList());
        }

        public void Array#()
        {
            MapGet#("/array", () => new List<int>().Select(i => i).ToArray());
        }
        """,
        """
        private static void MapPost#(string pattern, Delegate handler)
        {
        }

        public void LocalQuery#()
        {
            MapPost#("/local", () =>
            {
                var items = Enumerable.Range(0, 3).Select(i => i);
                return items;
            });
        }

        public void Block#()
        {
            MapPost#("/block", () => { return Enumerable.Range(0, 3).Where(i => i > 0); });
        }

        public void StaticLambda#()
        {
            MapPost#("/static", static () => Enumerable.Repeat(1, 3).Select(i => i + 1));
        }

        public void MethodGroup#()
        {
            MapPost#("/group", Handler#);
        }

        private static IEnumerable<int> Handler#() => Enumerable.Range(0, 2).Select(i => i);

        public void ValueTaskResult#()
        {
            MapPost#("/value", () => new ValueTask<IEnumerable<int>>(Enumerable.Range(0, 2).Select(i => i)));
        }
        """,
        """
        private sealed class Services#
        {
            public Services# AddResponseCaching() => this;

            public Services# AddOutputCache() => this;
        }

        private sealed class App#
        {
            public App# UseResponseCaching() => this;

            public App# UseOutputCache() => this;
        }

        public void Register#()
        {
            new Services#().AddResponseCaching();
            new App#().UseResponseCaching();
        }

        public void Modern#()
        {
            new Services#().AddOutputCache();
            new App#().UseOutputCache();
        }
        """,
        """
        public interface IExceptionFilter#
        {
            void OnException(object context);
        }

        public interface IAsyncExceptionFilter#
        {
            Task OnExceptionAsync(object context);
        }

        public class Filter# : IExceptionFilter#
        {
            public void OnException(object context)
            {
            }
        }

        public sealed class AsyncFilter# : IAsyncExceptionFilter#, IDisposable
        {
            public Task OnExceptionAsync(object context) => Task.CompletedTask;

            public void Dispose()
            {
            }
        }

        public class Derived# : Filter#
        {
        }
        """,
        """
        public sealed class FakeRequest#
        {
            public Stream Body { get; } = new MemoryStream();
        }

        public sealed class FakeResponse#
        {
            public Stream Body { get; } = new MemoryStream();
        }

        public int ReadSync#(FakeRequest# request)
        {
            var buffer = new byte[4];
            return request.Body.Read(buffer, 0, 4);
        }

        public string ReadAll#(FakeRequest# request) => new StreamReader(request.Body).ReadToEnd();

        public void WriteSync#(FakeResponse# response)
        {
            response.Body.Write(new byte[] { 1 }, 0, 1);
        }

        public int ReadLocal#(FakeRequest# request)
        {
            var body = request.Body;
            return body.ReadByte();
        }

        public void WriterLocal#(FakeResponse# response)
        {
            var writer = new StreamWriter(response.Body);
            writer.Write("x");
        }

        public void Copy#(FakeRequest# request, FakeResponse# response)
        {
            request.Body.CopyTo(response.Body);
            response.Body.Flush();
        }
        """,
        """
        public sealed class FakeRequest#
        {
            public Stream Body { get; } = new MemoryStream();
        }

        public async Task<int> ReadAsync#(FakeRequest# request)
        {
            var buffer = new byte[4];
            return await request.Body.ReadAsync(buffer, 0, 4);
        }

        public async Task<string> ReaderAsync#(FakeRequest# request)
        {
            using var reader = new StreamReader(request.Body);
            return await reader.ReadToEndAsync();
        }

        public async Task<int> Mixed#(FakeRequest# request)
        {
            var reader = new StreamReader(request.Body);
            var first = reader.ReadLine();
            return first is null ? 0 : await Task.FromResult(first.Length);
        }

        public Func<int> Lambda#(FakeRequest# request) => () => request.Body.ReadByte();
        """,
    ];

    /// <summary>Statements aimed at PSH1502 to PSH1506.</summary>
    private static readonly string[] Statements =
    [
        """
        using var reader# = new StreamReader(new MemoryStream());
        a += reader#.ReadToEnd().Length;
        """,
        """
        var body# = new MemoryStream();
        a += body#.ReadByte();
        """,
        """
        var items# = Enumerable.Range(0, a).Select(i# => i# + 1);
        a += items#.Count();
        """,
        """
        Func<IEnumerable<int>> handler# = () => xs.Where(x# => x# > 0);
        a += handler#().Count();
        """,
    ];

    /// <summary>Top-level declarations aimed at PSH1502 to PSH1506: route-mapping extension methods shaped like the real ones.</summary>
    private static readonly string[] Types =
    [
        """
        public sealed class RouteBuilder#
        {
        }

        public static class RouteBuilder#Extensions
        {
            public static RouteBuilder# MapGet(this RouteBuilder# builder, string pattern, Delegate handler) => builder;

            public static RouteBuilder# MapPut(this RouteBuilder# builder, string pattern, Delegate handler) => builder;

            public static RouteBuilder# Map(this RouteBuilder# builder, string pattern, Delegate handler) => builder;
        }

        public static class RouteUse#
        {
            public static RouteBuilder# Register(RouteBuilder# builder)
            {
                builder.MapGet("/a", () => Enumerable.Range(0, 3).Select(i => i));
                builder.MapPut("/b", async () => await Task.FromResult(Enumerable.Range(0, 3).Where(i => i > 0)));
                return builder.Map("/c", () => Enumerable.Range(0, 3).ToList());
            }
        }
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements, Types), Set, cancellationToken);
}
