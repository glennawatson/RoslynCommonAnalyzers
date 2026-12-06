// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyReadonlyGenericWrite = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2421ReadonlyGenericFieldWriteAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers indexer writes in <see cref="Sst2421ReadonlyGenericFieldWriteAnalyzer"/>.</summary>
public class Sst2421ReadonlyGenericFieldWriteAnalyzerCoverageTests
{
    /// <summary>Verifies an indexer assignment through a readonly generic field is reported.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task IndexerWriteThroughReadonlyFieldIsReportedAsync()
    {
        const string Source = """
            public class C<T>
                where T : System.Collections.Generic.IList<int>
            {
                private readonly T _items;

                public C(T items)
                {
                    _items = items;
                }

                public void M(C<T> other)
                {
                    {|SST2421:_items[0] = 1|};
                    other._items.Add(2);
                }
            }
            """;
        var test = new VerifyReadonlyGenericWrite.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies an erroneous static call through a readonly generic field receiver is ignored.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task StaticMethodAccessedThroughInstanceUnderErrorRecoveryIsCleanAsync()
    {
        const string Source = """
            public class Base
            {
                public static void Touch()
                {
                }
            }

            public class C<T>
                where T : Base
            {
                private readonly T _value;

                public C(T value) => _value = value;

                public void M() => _value.Touch();
            }
            """;
        var test = new VerifyReadonlyGenericWrite.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None,
            TestCode = Source,
        };
        await test.RunAsync(CancellationToken.None);
    }
}
