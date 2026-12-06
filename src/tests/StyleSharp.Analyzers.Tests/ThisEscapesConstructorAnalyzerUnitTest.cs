// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using VerifyThisEscapes = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2403ThisEscapesConstructorAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Unit tests for SST2403 (a half-built instance escaping its own constructor).</summary>
public class ThisEscapesConstructorAnalyzerUnitTest
{
    /// <summary>Checks static and bodyless constructors have no instance escape scan.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConstructorsWithoutInstanceBodiesAreCleanAsync() =>
        new VerifyThisEscapes.Test { TestCode = "class C { static C() {} public extern C(); }", CompilerDiagnostics = CompilerDiagnostics.None }.RunAsync(CancellationToken.None);

    /// <summary>Checks constructor expression shapes and external stores independently.</summary>
    /// <param name="body">The constructor body.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("_ = this[0]; _ = this?.ToString();")]
    [Arguments("other.Value = {|SST2403:this|};")]
    [Arguments("array[0] = this;")]
    [Arguments("other = this;")]
    [Arguments("callback -= () => this.ToString();")]
    [Arguments("void Local() { this.ToString(); } Local();")]
    [Arguments("object Local() => this; _ = Local();")]
    [Arguments("this.Value = Make(this);")]
    [Arguments("var value = new State({|SST2403:this|});")]
    [Arguments("other.State = new State({|SST2403:this|});")]
    [Arguments("this.State = new State(this);")]
    [Arguments("StateProperty = new State({|SST2403:this|});")]
    [Arguments("Action local = () => this.ToString();")]
    [Arguments("Use({|SST2403:delegate { this.ToString(); }|});")]
    [Arguments("Use({|SST2403:() => { Action inner = () => this.ToString(); inner(); }|});")]
    [Arguments("other?.Take({|SST2403:this|});")]
    [Arguments("((Action<object>)other.Take)({|SST2403:this|});")]
    public Task ConstructorStoresAndClosuresRespectCurrentEscapeRulesAsync(string body) =>
        VerifyThisEscapes.VerifyAnalyzerAsync($$"""
            using System;
            class C
            {
                public object Value;
                public State State;
                public State StateProperty { get; set; }
                public object this[int index] => null;
                Action callback;
                public C(C other, object[] array) { {{body}} }
                static object Make(object value) => value;
                static void Use(Action action) {}
                public void Take(object value) {}
            }
            struct State { public State(object value) {} }
            """);

    /// <summary>Verifies handing the object to somebody else as an argument is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ArgumentEscapeIsReportedAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            public static class Registry
            {
                public static void Add(object item)
                {
                }
            }

            public sealed class C
            {
                public C() => Registry.Add({|SST2403:this|});
            }
            """);

    /// <summary>Verifies handing the object to another object being built is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ObjectCreationEscapeIsReportedAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            public sealed class Child
            {
                public Child(object parent) => Parent = parent;

                public object Parent { get; }
            }

            public sealed class C
            {
                public C() => Attached = new Child({|SST2403:this|});

                public Child Attached { get; }
            }
            """);

    /// <summary>Verifies storing the object in the type's own static state is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StaticFieldEscapeIsReportedAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            #nullable enable

            public sealed class C
            {
                public static C? Current;

                public C() => Current = {|SST2403:this|};
            }
            """);

    /// <summary>Verifies subscribing a closure over the object to another object's event is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EventSubscriptionEscapeIsReportedAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            #nullable enable

            using System;

            public sealed class Service
            {
                public event EventHandler? Updated;

                public void Raise() => Updated?.Invoke(this, EventArgs.Empty);
            }

            public sealed class C
            {
                public C(Service service) => service.Updated += {|SST2403:(sender, args) => this.Refresh()|};

                private void Refresh()
                {
                }
            }
            """);

    /// <summary>Verifies a closure that touches the object several times is still one escape.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ClosureIsReportedOnceAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            using System;

            public sealed class C
            {
                public C(Action<Action> schedule)
                    => schedule({|SST2403:() =>
                    {
                        this.Refresh();
                        this.Refresh();
                    }|});

                private void Refresh()
                {
                }
            }
            """);

    /// <summary>Verifies the object talking to itself is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OwnMemberAccessIsCleanAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            public sealed class C
            {
                private readonly int _value;

                public C(int value)
                {
                    this._value = value;
                    this.Initialize();
                }

                public int Value => this._value;

                private void Initialize()
                {
                }
            }
            """);

    /// <summary>Verifies storing the object in its own instance state, or in a local, is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OwnStateAndLocalsAreCleanAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            public sealed class C
            {
                private readonly object _self;

                public C()
                {
                    _self = this;
                    var alias = this;
                    Alias = alias;
                }

                public object Alias { get; }

                public object Self => _self;
            }
            """);

    /// <summary>Verifies subscribing to the object's own event is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OwnEventSubscriptionIsCleanAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            #nullable enable

            using System;

            public sealed class C
            {
                public C() => this.Updated += (sender, args) => this.Refresh();

                public event EventHandler? Updated;

                public void Raise() => Updated?.Invoke(this, EventArgs.Empty);

                private void Refresh()
                {
                }
            }
            """);

    /// <summary>Verifies passing a member's value, rather than the object, is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PassingAMemberValueIsCleanAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            using System;

            public sealed class C
            {
                private readonly string _name;

                public C(string name)
                {
                    _name = name;
                    Console.WriteLine(this._name);
                }
            }
            """);

    /// <summary>Verifies a method other than a constructor is not measured.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MethodIsCleanAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            public static class Registry
            {
                public static void Add(object item)
                {
                }
            }

            public sealed class C
            {
                public void Publish() => Registry.Add(this);
            }
            """);

    /// <summary>Verifies a struct built around <c>this</c> and stored in this object's own field is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    /// <remarks>
    /// A struct field's storage is part of the object, so the copy holding the reference lives inside the
    /// very object it points at. There is no second reference for anything else to reach it through, and
    /// nothing can get to the struct without already holding the object.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StructStoredInThisObjectsOwnFieldIsNotReportedAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            using System;

            public readonly struct Pump(object owner, Action drain)
            {
                public object Owner => owner;

                public void Run() => drain();
            }

            public sealed class C
            {
                private Pump _pump;

                public C() => _pump = new(this, Drain);

                private void Drain()
                {
                }
            }
            """);

    /// <summary>Verifies a class built around <c>this</c> and stored in this object's own field is still reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    /// <remarks>
    /// A class is a separate object the constructor could have handed somewhere else first, so storing it
    /// in a field proves nothing about who else can already see it.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ClassStoredInThisObjectsOwnFieldIsStillReportedAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            public sealed class Sink(object owner)
            {
                public object Owner => owner;
            }

            public sealed class C
            {
                private readonly Sink _sink;

                public C() => _sink = new({|SST2403:this|});
            }
            """);

    /// <summary>Verifies a call whose result is stored back on this object is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    /// <remarks>
    /// The property-helper shape MVVM frameworks document: the receiver is handed the host only to
    /// raise notifications once construction is over, and the reference it returns is kept by the
    /// object it came from. A constructor is not exempted, since it runs before the result can be
    /// stored and can dereference the half-built object there and then.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CallResultStoredBackOnThisObjectIsNotReportedAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            public sealed class Helper
            {
            }

            public static class Extensions
            {
                public static Helper ToHelper(this object source, object host) => new Helper();
            }

            public sealed class C
            {
                private readonly Helper _helper;

                private readonly Helper _chained;

                private Helper OwnProperty { get; set; }

                private static Helper StaticProperty { get; set; }

                public C()
                {
                    _helper = Extensions.ToHelper("value", this);
                    _chained = "value".ToHelper(this);
                    OwnProperty = Extensions.ToHelper("value", this);
                    StaticProperty = Extensions.ToHelper("value", {|SST2403:this|});
                }
            }
            """);

    /// <summary>Verifies a closure handed to a configured method is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ClosureHandedToAnAllowedMethodIsNotReportedAsync()
    {
        var test = new VerifyThisEscapes.Test
        {
            TestCode = """
                       using System;

                       public static class Activation
                       {
                           public static IDisposable WhenActivated(this object source, Action<object> block) => throw new NotImplementedException();

                           public static IDisposable Subscribe(this object source, Action<object> block) => throw new NotImplementedException();
                       }

                       public sealed class C
                       {
                           public C()
                           {
                               this.WhenActivated(d => this.Refresh());
                               this.Subscribe({|SST2403:d => this.Refresh()|});
                           }

                           private void Refresh()
                           {
                           }
                       }
                       """,
        };

        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", """
            root = true
            [*.cs]
            stylesharp.SST2403.allowed_escape_methods = WhenActivated

            """));

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies the same closure is reported when nothing is configured.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ClosureHandedToAnUnconfiguredMethodIsReportedAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            using System;

            public static class Activation
            {
                public static IDisposable WhenActivated(this object source, Action<object> block) => throw new NotImplementedException();
            }

            public sealed class C
            {
                public C() => this.WhenActivated({|SST2403:d => this.Refresh()|});

                private void Refresh()
                {
                }
            }
            """);

    /// <summary>Verifies a call result stored anywhere but this object is still reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CallResultStoredElsewhereIsStillReportedAsync() =>
        VerifyThisEscapes.VerifyAnalyzerAsync(
            """
            public sealed class Helper
            {
            }

            public static class Extensions
            {
                public static Helper ToHelper(this object source, object host) => new Helper();
            }

            public sealed class C
            {
                private static Helper _shared;

                public C()
                {
                    _shared = Extensions.ToHelper("value", {|SST2403:this|});
                }
            }
            """);
}
