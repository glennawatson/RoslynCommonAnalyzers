// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using VerifyIteratorGuard = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.Sst2404IteratorValidatesTooLateAnalyzer,
    StyleSharp.Analyzers.Sst2404IteratorValidatesTooLateCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the iterator naming fallback of <see cref="Sst2404IteratorValidatesTooLateCodeFixProvider"/>.</summary>
public class Sst2404IteratorValidatesTooLateCodeFixProviderCoverageTests
{
    /// <summary>The highest numeric suffix the fix tries before it falls back to a name built from the method.</summary>
    private const int MaximumNameSuffix = 64;

    /// <summary>Verifies the iterator is named after the method once every numbered name is taken.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task IteratorNameFallsBackToMethodNameAsync()
    {
        var parameters = new StringBuilder();
        for (var suffix = 1; suffix <= MaximumNameSuffix; suffix++)
        {
            var number = suffix > 1 ? suffix.ToString(CultureInfo.InvariantCulture) : string.Empty;
            _ = parameters.Append(", int Iterator").Append(number);
        }

        var source = $$"""
            using System;
            using System.Collections.Generic;

            public sealed class C
            {
                public IEnumerable<int> {|SST2404:Doubled|}(int[] values{{parameters}})
                {
                    if (values is null)
                    {
                        throw new ArgumentNullException(nameof(values));
                    }

                    foreach (var value in values)
                    {
                        yield return value * 2;
                    }
                }
            }
            """;
        var fixedSource = $$"""
            using System;
            using System.Collections.Generic;

            public sealed class C
            {
                public IEnumerable<int> Doubled(int[] values{{parameters}})
                {
                    if (values is null)
                    {
                        throw new ArgumentNullException(nameof(values));
                    }

                    return IteratorDoubled();

                    IEnumerable<int> IteratorDoubled()
                    {
                        foreach (var value in values)
                        {
                            yield return value * 2;
                        }
                    }
                }
            }
            """;

        await VerifyIteratorGuard.VerifyCodeFixAsync(source, fixedSource);
    }

    /// <summary>Verifies the batch rewrite declines an async iterator, which the single fix never offers.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AsyncIteratorIsNotRewrittenAsync()
    {
        const string Source = """
            using System;
            using System.Collections.Generic;

            public sealed class C
            {
                public async IAsyncEnumerable<int> Doubled(int[] values)
                {
                    if (values is null)
                    {
                        throw new ArgumentNullException(nameof(values));
                    }

                    yield return 1;
                }
            }
            """;
        var root = await CSharpSyntaxTree.ParseText(Source).GetRootAsync();
        var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();
        var diagnostic = Diagnostic.Create(CorrectnessRules.IteratorValidatesTooLate, method.Identifier.GetLocation(), method.Identifier.ValueText);

        await Assert.That(Sst2404IteratorValidatesTooLateCodeFixProvider.TryRewrite(root, diagnostic)).IsNull();
    }
}
