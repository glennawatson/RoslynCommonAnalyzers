// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyReadonlyMutableStructField = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    StyleSharp.Analyzers.Sst1456ReadonlyMutableStructFieldAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Unit tests for <see cref="Sst1456ReadonlyMutableStructFieldAnalyzer"/>.</summary>
public class ReadonlyMutableStructFieldAnalyzerUnitTest
{
    /// <summary>Verifies a readonly field of a mutable source struct is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ReadonlyMutableStructFieldIsReportedAsync() =>
        VerifyReadonlyMutableStructField.VerifyAnalyzerAsync(
            """
            public struct Mutable
            {
                public int Value;

                public void Increment() => Value++;
            }

            public sealed class C
            {
                private readonly Mutable {|SST1456:_value|};

                public void Increment() => _value.Increment();
            }
            """);

    /// <summary>Verifies a private field used only through readonly members is clean, including inside a readonly struct.</summary>
    /// <param name="use">The expression body of the member reading the field.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("_counter.Count")]
    [Arguments("this._counter.Count")]
    [Arguments("_counter.Field")]
    [Arguments("_counter.Peek()")]
    [Arguments("_counter[0]")]
    [Arguments("Read(_counter)")]
    [Arguments("nameof(_counter).Length")]
    public Task ReadonlyOnlyUseIsCleanAsync(string use) =>
        VerifyReadonlyMutableStructField.VerifyAnalyzerAsync(
            $$"""
            internal struct Counter
            {
                public int Field;

                internal int Count { readonly get; private set; }

                internal readonly int this[int index] => index + Field;

                internal void Increment() => Count++;

                internal readonly int Peek() => Count;
            }

            internal readonly struct ReadonlyReader
            {
                private readonly Counter _counter;

                internal ReadonlyReader(Counter counter)
                {
                    _counter = counter;
                    _counter.Increment();
                }

                internal int Value => {{use}};

                private static int Read(Counter counter) => counter.Count;
            }
            """);

    /// <summary>Verifies a use that calls a non-readonly member through the field is still reported.</summary>
    /// <param name="use">The expression body of the member reading the field.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("_counter.Mutate()")]
    [Arguments("_counter.Count")]
    [Arguments("_counter[0]")]
    [Arguments("new System.Func<int>(() => _counter.Mutate())()")]
    public Task CopyingUseIsReportedAsync(string use) =>
        VerifyReadonlyMutableStructField.VerifyAnalyzerAsync(
            $$"""
            internal struct Counter
            {
                public int Field;

                internal int Count => Field;

                internal int this[int index] => index + Field;

                internal int Mutate() => ++Field;
            }

            internal sealed class Holder
            {
                private readonly Counter {|SST1456:_counter|};

                internal Holder() => _counter.Mutate();

                internal int Value => {{use}};
            }
            """);

    /// <summary>Verifies the rule keeps reporting where it cannot see every use of the field.</summary>
    /// <param name="declaration">The field and any nested type sharing the holder.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("internal readonly Counter {|SST1456:_counter|};")]
    [Arguments("private readonly Counter {|SST1456:_counter|}; private sealed class Nested { }")]
    [Arguments("private static readonly Counter {|SST1456:_counter|}; internal Holder() => _counter.Mutate();")]
    public Task UnprovenUseIsReportedAsync(string declaration) =>
        VerifyReadonlyMutableStructField.VerifyAnalyzerAsync(
            $$"""
            internal struct Counter
            {
                public int Field;

                internal int Mutate() => ++Field;
            }

            internal sealed class Holder
            {
                {{declaration}}
            }
            """);

    /// <summary>Verifies a private field whose type is also declared in another file is still reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task PartialTypeInAnotherFileIsReportedAsync()
    {
        var test = new VerifyReadonlyMutableStructField.Test();
        test.TestState.Sources.Add("""
            internal struct Counter
            {
                public int Field;
            }

            internal sealed partial class Holder
            {
                private readonly Counter {|SST1456:_counter|};
            }
            """);
        test.TestState.Sources.Add("""
            internal sealed partial class Holder
            {
                internal int Value => _counter.Field;
            }
            """);
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a field still found when a method declared before it shares its name, which does not compile but is typed mid-edit.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task FieldAfterAMethodOfTheSameNameIsStillJudgedAsync()
    {
        var test = new VerifyReadonlyMutableStructField.Test { CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };
        test.TestState.Sources.Add("""
            internal struct Counter
            {
                public int Field;

                internal void Increment() => Field++;
            }

            internal sealed class Holder
            {
                internal void _counter() { }

                internal readonly Counter {|SST1456:_first|}, {|SST1456:_counter|};
            }
            """);
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies only symbols that are read without a copy classify as copy-free.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task NullAndOtherSymbolsAreNotCopyFreeAsync()
    {
        await Assert.That(ReadonlyStructFieldUses.IsCopyFreeMember(null)).IsFalse();
        var compilation = Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create("C");
        await Assert.That(ReadonlyStructFieldUses.IsCopyFreeMember(compilation.GlobalNamespace)).IsFalse();
    }

    /// <summary>Verifies one walk over the type judges each field on its own uses.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OnlyTheCopiedFieldIsReportedAsync() =>
        VerifyReadonlyMutableStructField.VerifyAnalyzerAsync(
            """
            internal struct Counter
            {
                public int Field;

                internal void Increment() => Field++;
            }

            internal sealed class Holder
            {
                private readonly Counter _read;
                private readonly Counter {|SST1456:_copied|}, _alsoRead;

                internal int Sum => _read.Field + _alsoRead.Field;

                internal void Touch() => _copied.Increment();
            }
            """);

    /// <summary>Verifies a copying use in another part of a partial type in the same file is found.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CopyInAnotherPartOfTheSameFileIsReportedAsync() =>
        VerifyReadonlyMutableStructField.VerifyAnalyzerAsync(
            """
            internal struct Counter
            {
                public int Field;

                internal void Increment() => Field++;
            }

            internal sealed partial class Holder
            {
                private readonly Counter {|SST1456:_counter|};
            }

            internal sealed partial class Holder
            {
                internal void Touch() => _counter.Increment();
            }
            """);

    /// <summary>Verifies a writable <c>readonly ref</c> field is clean, because its members run on the referenced value.</summary>
    /// <param name="declaration">The ref struct declaration line.</param>
    /// <param name="accessibility">The field's accessibility.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("internal readonly ref struct CounterView", "private")]
    [Arguments("internal readonly ref struct CounterView", "internal")]
    [Arguments("internal ref struct CounterView", "private")]
    [Arguments("internal ref struct CounterView", "public")]
    public Task WritableReadonlyRefFieldIsCleanAsync(string declaration, string accessibility) =>
        VerifyReadonlyMutableStructField.VerifyAnalyzerAsync(
            $$"""
            internal struct Counter
            {
                internal int Count { readonly get; private set; }

                internal void Increment() => Count++;
            }

            {{declaration}}
            {
                {{accessibility}} readonly ref Counter _counter;

                internal CounterView(ref Counter counter) => _counter = ref counter;

                internal void Increment() => _counter.Increment();

                internal Counter Copy() => _counter;
            }
            """);

    /// <summary>Verifies the case from issue 193: a primary constructor feeding a writable ref field in a readonly ref struct.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ReadonlyRefStructPrimaryConstructorRefFieldIsCleanAsync() =>
        VerifyReadonlyMutableStructField.VerifyAnalyzerAsync(
            """
            internal struct Counter
            {
                internal int Count { readonly get; private set; }

                internal void Increment() => Count++;
            }

            internal readonly ref struct CounterView(ref Counter counter)
            {
                private readonly ref Counter _counter = ref counter;

                internal void Increment() => _counter.Increment();
            }
            """);

    /// <summary>Verifies each writable ref declarator in one declaration is clean while a value field beside it is still judged.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SeveralWritableRefDeclaratorsAreCleanAsync() =>
        VerifyReadonlyMutableStructField.VerifyAnalyzerAsync(
            """
            internal struct Counter
            {
                public int Field;

                internal void Increment() => Field++;
            }

            internal ref struct Pair
            {
                private readonly Counter {|SST1456:_value|};
                private readonly ref Counter _first, _second;

                internal void Increment()
                {
                    _first.Increment();
                    _second.Increment();
                    _value.Increment();
                }
            }
            """);

    /// <summary>Verifies a <c>readonly ref readonly</c> field still reports when a mutating call copies the referenced value.</summary>
    /// <param name="accessibility">The field's accessibility.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("private")]
    [Arguments("internal")]
    public Task ReadonlyRefReadonlyFieldWithCopyingUseIsReportedAsync(string accessibility) =>
        VerifyReadonlyMutableStructField.VerifyAnalyzerAsync(
            $$"""
            internal struct Counter
            {
                public int Field;

                internal void Increment() => Field++;
            }

            internal readonly ref struct CounterView
            {
                {{accessibility}} readonly ref readonly Counter {|SST1456:_counter|};

                internal CounterView(ref Counter counter) => _counter = ref counter;

                internal void Increment() => _counter.Increment();
            }
            """);

    /// <summary>Verifies a private <c>readonly ref readonly</c> field used only through readonly members is clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ReadonlyRefReadonlyFieldWithReadonlyUseIsCleanAsync() =>
        VerifyReadonlyMutableStructField.VerifyAnalyzerAsync(
            """
            internal struct Counter
            {
                public int Field;

                internal readonly int Peek() => Field;

                internal void Increment() => Field++;
            }

            internal readonly ref struct CounterView
            {
                private readonly ref readonly Counter _counter;

                internal CounterView(ref Counter counter) => _counter = ref counter;

                internal int Value => _counter.Peek() + _counter.Field;
            }
            """);

    /// <summary>Verifies readonly structs and framework structs are clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ImmutableAndFrameworkStructsAreCleanAsync() =>
        VerifyReadonlyMutableStructField.VerifyAnalyzerAsync(
            """
            public readonly struct Immutable
            {
                private readonly int _value;
            }

            public sealed class C
            {
                private readonly Immutable _value;
                private readonly System.DateTime _created;
            }
            """);
}
