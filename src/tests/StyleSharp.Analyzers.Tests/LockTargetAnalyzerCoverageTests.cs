// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyLockTarget = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.LockTargetAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers cast unwrapping and local scope handling in <see cref="LockTargetAnalyzer"/>.</summary>
public class LockTargetAnalyzerCoverageTests
{
    /// <summary>Verifies casts to object spelled in different ways are unwrapped and casts to other types are not.</summary>
    /// <param name="cast">The cast expression used as the lock target.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("(System.Object)_gate")]
    [Arguments("(global::System.Object)_gate")]
    [Arguments("(object)(_gate)")]
    [Arguments("(Foo.Object)_gate")]
    [Arguments("(Foo.Bar.Object)_gate")]
    [Arguments("(global::Foo.Object)_gate")]
    [Arguments("(System.IDisposable)_gate")]
    public async Task CastLockTargetsAreCleanAsync(string cast)
    {
        var source = $$"""
            namespace Foo { public class Object { } }
            namespace Foo.Bar { public class Object { } }
            public class C
            {
                private readonly System.Object _gate = new();

                public void M()
                {
                    lock ({{cast}})
                    {
                    }
                }
            }
            """;
        var test = new VerifyLockTarget.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a fresh local declared in a switch section is reported.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task FreshLocalInSwitchSectionIsReportedAsync()
    {
        const string Source = """
            public class C
            {
                public void M(int value)
                {
                    switch (value)
                    {
                        case 1:
                            var o = new object();
                            lock ({|SST1903:o|})
                            {
                            }

                            break;
                    }
                }
            }
            """;
        var test = new VerifyLockTarget.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a fresh local declared in a for initializer is scanned through the enclosing block and reported.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task LocalDeclaredInForInitializerIsReportedAsync()
    {
        const string Source = """
            public class C
            {
                public void M()
                {
                    for (var o = new object(); ; )
                    {
                        lock ({|SST1903:o|})
                        {
                        }
                    }
                }
            }
            """;
        var test = new VerifyLockTarget.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a typeless lock target under error recovery does not crash weak-identity classification.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task NullLiteralLockTargetIsCleanUnderErrorRecoveryAsync()
    {
        const string Source = """
            public class C
            {
                public void M()
                {
                    lock (null)
                    {
                    }
                }
            }
            """;
        var test = new VerifyLockTarget.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
