// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST2300 to SST2335 design analyzers and their code fixes with generated programs.</summary>
public class DesignRulesSst2300ToSst2335FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst2300DisposePatternAnalyzer),
            typeof(Sst2305CollectionPropertyShouldBeReadOnlyAnalyzer),
            typeof(Sst2306ReturnEmptyCollectionNotNullAnalyzer),
            typeof(Sst2316DisposeWithoutInterfaceAnalyzer),
            typeof(Sst2331ImplicitEnumValueAnalyzer),
            typeof(Sst2332PrivateSetterOnlyWrittenDuringConstructionAnalyzer),
            typeof(Sst2333NonGenericContractAnalyzer),
            typeof(Sst2334MissingDebuggerDisplayAnalyzer),
            typeof(Sst2335PartialStaticMismatchAnalyzer),
        ],
        [
            typeof(Sst2300DisposePatternCodeFixProvider),
            typeof(Sst2305CollectionPropertyShouldBeReadOnlyCodeFixProvider),
            typeof(Sst2306ReturnEmptyCollectionNotNullCodeFixProvider),
            typeof(Sst2316DisposeWithoutInterfaceCodeFixProvider),
            typeof(Sst2331ImplicitEnumValueCodeFixProvider),
            typeof(Sst2332PrivateSetterOnlyWrittenDuringConstructionCodeFixProvider),
            typeof(Sst2333NonGenericContractCodeFixProvider),
            typeof(Sst2334MissingDebuggerDisplayCodeFixProvider),
            typeof(Sst2335PartialStaticMismatchCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2300 to SST2335.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public class Connection# : IDisposable
        {
            public void Dispose()
            {
            }
        }

        public class DerivedConnection# : Connection#
        {
            public new void Dispose()
            {
            }
        }
        """,
        """
        public class Pattern# : IDisposable
        {
            public void Dispose() => Dispose(true);

            public void Dispose(bool disposing)
            {
            }
        }
        """,
        """
        public class Finalized# : IDisposable
        {
            ~Finalized#()
            {
            }

            public void Dispose()
            {
                Dispose(true);
            }

            protected virtual void Dispose(bool disposing)
            {
            }
        }
        """,
        """
        public class Correct# : IDisposable
        {
            private bool _disposed;

            public void Dispose()
            {
                Dispose(true);
                GC.SuppressFinalize(this);
            }

            protected virtual void Dispose(bool disposing)
            {
                if (!_disposed)
                {
                    _disposed = true;
                }
            }
        }
        """,
        """
        public sealed class Sealed# : IDisposable
        {
            public void Dispose()
            {
            }
        }

        public abstract class Abstract# : IDisposable
        {
            public abstract void Dispose();
        }

        public class Explicit# : IDisposable
        {
            void IDisposable.Dispose()
            {
            }
        }

        public struct Slot# : IDisposable
        {
            public void Dispose()
            {
            }
        }

        public record Rec#(int X) : IDisposable
        {
            public void Dispose()
            {
            }
        }

        public class OnlyAsync# : IAsyncDisposable
        {
            public ValueTask DisposeAsync() => default;
        }
        """,
        """
        public List<int> Items# { get; set; } = new List<int>();

        public int[] Values# { get; set; } = Array.Empty<int>();

        public Dictionary<string, int> Map# { get; set; } = new();

        public HashSet<int> Unique# { get; init; } = new();

        public static List<int> Shared# { get; set; } = new();

        private List<int> Hidden# { get; set; } = new();

        public IList<int> Interface# { get; set; } = new List<int>();

        public IReadOnlyList<int> ReadOnly# { get; set; } = Array.Empty<int>();

        public List<int> Guarded# { get; private set; } = new();

        private List<int> _backing# = new();

        public List<int> Explicit#
        {
            get => _backing#;
            set => _backing# = value;
        }
        """,
        """
        public sealed class Holder#
        {
            public List<int> Items { get; set; } = new();
        }

        public void Replace#(Holder# holder)
        {
            holder.Items = new List<int>();
        }

        public record Basket#(int Id)
        {
            public List<int> Lines { get; set; } = new();
        }
        """,
        """
        public IReadOnlyList<int> Values#() => null;

        public List<int> Local#(bool flag)
        {
            if (flag)
            {
                return null;
            }

            return new List<int>();
        }

        public int[] Choose#(bool flag) => flag ? null : new int[0];

        public IEnumerable<int> Sequence#()
        {
            return (null);
        }

        public Dictionary<string, int> Map#() => null;

        public List<int> Property# { get { return null; } }

        public ICollection<T> Generic#<T>() => null;

        public string? Text#() => null;

        public int[] Wrapped#()
        {
            int[]? Inner()
            {
                return null;
            }

            return Inner() ?? new int[0];
        }

        public sealed class Indexed#
        {
            public List<int> this[int index] => null;
        }
        """,
        """
        public class Cache# { public void Dispose() { } }

        public struct Slot# { public void Dispose() { } }

        public record Rec#(int X) { public void Dispose() { } }

        public class Asynchronous# { public Task DisposeAsync() => Task.CompletedTask; }

        public class Both# { public void Dispose() { } public ValueTask DisposeAsync() => default; }

        public class Based# : Exception { public void Dispose() { } }

        public class WithInterface# : IComparable<int>
        {
            public int CompareTo(int other) => 0;

            public void Dispose()
            {
            }
        }

        public class Generic#<T> : List<T>
        {
            public void Dispose()
            {
            }
        }
        """,
        """
        public partial class Split# { public void Dispose() { } }

        public partial class Split# { }

        public class Near#
        {
            private void Dispose() { }

            public void Dispose(bool disposing) { }

            public int Dispose(int value) => value;
        }

        public class Implements# : IDisposable { public void Dispose() { } }
        """,
        """
        public enum Color# { Red, Green, Blue }

        public enum Partial# { Red = 1, Green, Blue = 4 }

        public enum Explicit# { Red = 0, Green = 1 }

        [Flags]
        public enum Mask# { None, Read, Write }

        public enum Wide# : byte { A, B }

        public enum Commented#
        {
            /* first */ A,
            B, // trailing
        }

        public enum Empty# { }
        """,
        """
        public sealed class Counter#
        {
            public Counter#(int value) => Value = value;

            public int Value { get; private set; }
        }

        public sealed class Mutable#
        {
            public int Value { get; private set; }

            public void Bump() => Value++;
        }

        public sealed class Initialised#
        {
            public string Name { get; private set; } = "x";
        }

        public sealed class Unwritten#
        {
            public int Value { get; private set; }
        }
        """,
        """
        public sealed class Static#
        {
            static Static#() => Count = 1;

            public static int Count { get; private set; }
        }

        public sealed class Mixed#
        {
            public Mixed#() => Reset();

            public int Value { get; private set; }

            private void Reset() => Value = 0;
        }

        public sealed class Other#
        {
            public Other#(Other# other) => other.Value = 3;

            public int Value { get; private set; }
        }

        public sealed class Commented#
        {
            public Commented#(int value) => this.Value = value;

            /// <summary>The value.</summary>
            public int Value { get; /* c */ private set; }
        }
        """,
        """
        public class IntComparer# : IComparer<int>
        {
            public int Compare(int x, int y) => x.CompareTo(y);
        }

        public class Inherits# : IntComparer#
        {
        }

        public class Version# : IComparable<Version#>
        {
            public int CompareTo(Version#? other) => 0;
        }

        public class Equatable# : IEquatable<Equatable#>
        {
            public bool Equals(Equatable#? other) => true;
        }

        public class StringComparer# : IEqualityComparer<string>
        {
            public bool Equals(string? x, string? y) => x == y;

            public int GetHashCode(string obj) => 0;
        }
        """,
        """
        public struct Pair# : IEquatable<Pair#>, IComparable<Pair#>
        {
            public bool Equals(Pair# other) => true;

            public int CompareTo(Pair# other) => 0;
        }

        public class Full# : IComparable<Full#>, IComparable, IEquatable<Full#>
        {
            public int CompareTo(Full#? other) => 0;

            public int CompareTo(object? obj) => 0;

            public bool Equals(Full#? other) => true;

            public override bool Equals(object? obj) => obj is Full#;

            public override int GetHashCode() => 0;
        }

        public record Rec#(int V) : IComparable<Rec#>
        {
            public int CompareTo(Rec#? other) => 0;
        }
        """,
        """
        public class Money# { public int Amount { get; set; } }

        public struct Point# { public int X; public int Y; }

        public record Item#(int Id);

        public class Text# { public override string ToString() => "x"; }

        [System.Diagnostics.DebuggerDisplay("{Amount}")]
        public class Displayed# { public int Amount { get; set; } }

        public static class Statics# { public static int X; }

        public class OnlyConstant# { public const int K = 1; }
        """,
        """
        public class Indexer# { public int this[int index] => index; }

        public class WriteOnly# { public int P { set { } } }

        public class Odd# { public int @class { get; set; } public string @event = ""; }

        public class Derived# : Money# { public override string ToString() => "d"; }

        public class Money# { public int Amount { get; set; } }

        public class Private# { private int _hidden; }

        public sealed class Generic#<T> { public T Value { get; set; } = default!; }

        public partial class Split# { public int A { get; set; } }

        public partial class Split# { public int B { get; set; } }
        """,
        """
        public static partial class Widget# { public static int One() => 1; }

        public partial class Widget# { public static int Two() => 2; }
        """,
        """
        internal static partial class Generic#<T> { }

        internal partial class Generic#<T> { }

        /// <summary>Part one.</summary>
        public static partial class Docs# { }

        // Part two.
        public partial class Docs# { }

        public static partial class Single# { }
        """,
        """
        public class AsyncOfInt# { public Task<int> DisposeAsync() => Task.FromResult(1); }

        public class ValueTaskOfInt# { public ValueTask<int> DisposeAsync() => default; }

        public class AsyncLate# { public async ValueTask DisposeAsync() { await Task.Yield(); } }

        public class BothWithTask# { public void Dispose() { } public Task DisposeAsync() => Task.CompletedTask; }

        public class NonVoidDispose# { public int Dispose() => 1; }

        public class AsyncWithParameter# { public ValueTask DisposeAsync(bool force) => default; }
        """,
        """
        public sealed class Peer#
        {
            public Peer#(Peer# other, int value)
            {
                other.Value = value;
                Value = value;
            }

            public int Value { get; private set; }
        }

        public sealed class Copy#
        {
            public Copy#(Copy# source) => Value = source.Value;

            public int Value { get; private set; }
        }

        public sealed class Chain#
        {
            public Chain#(Chain# next) => next.Value += 1;

            public int Value { get; private set; }
        }

        public sealed class SelfThis#
        {
            public SelfThis#() => this.Value = 1;

            public int Value { get; private set; }
        }
        """,
    ];

    /// <summary>Statements aimed at SST2300 to SST2335.</summary>
    private static readonly string[] Statements =
    [
        """
        List<int> Fresh#()
        {
            return null;
        }

        a += Fresh#()?.Count ?? 0;
        """,
        """
        IReadOnlyList<int>? maybe# = null;
        a += maybe#?.Count ?? 0;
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
