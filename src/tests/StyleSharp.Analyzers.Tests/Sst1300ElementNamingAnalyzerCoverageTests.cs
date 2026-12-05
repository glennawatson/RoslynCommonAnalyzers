// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyElementNaming = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1300ElementNamingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for inherited members that <see cref="Sst1300ElementNamingAnalyzer"/> skips.</summary>
public class Sst1300ElementNamingAnalyzerCoverageTests
{
    /// <summary>Verifies overrides and explicit interface implementations are skipped for methods, properties and events.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InheritedMembersAreSkippedAsync() => VerifyElementNaming.VerifyAnalyzerAsync(
            """
            public interface IFoo
            {
                int Value { get; }

                event System.EventHandler Changed;

                void Run();
            }

            public class Base
            {
                public virtual int Value => 0;

                public virtual event System.EventHandler Changed;

                public virtual void Run()
                {
                }
            }

            public class Derived : Base
            {
                public override int Value => 1;

                public override event System.EventHandler Changed
                {
                    add { }
                    remove { }
                }

                public override void Run()
                {
                }
            }

            public class Explicit : IFoo
            {
                int IFoo.Value => 0;

                event System.EventHandler IFoo.Changed
                {
                    add { }
                    remove { }
                }

                void IFoo.Run()
                {
                }
            }
            """);
}
