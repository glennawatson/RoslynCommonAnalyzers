// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace SecuritySharp.Analyzers.Benchmarks;

/// <summary>Builds GUID values flowing into ordinary and secret-named sinks in the same shapes.</summary>
internal static class GuidAsSecretBenchmarkSource
{
    /// <summary>The number of reportable GUID uses in each violating type.</summary>
    /// <remarks>
    /// One local, one property initializer, one return, one single-parameter argument, one named argument and
    /// three expanded <c>params</c> arguments.
    /// </remarks>
    internal const int ReportsPerType = 8;

    /// <summary>Builds the generated types.</summary>
    /// <param name="types">The number of generated types.</param>
    /// <param name="violating">Whether the sinks are named like secrets.</param>
    /// <returns>The generated source text.</returns>
    internal static string Generate(int types, bool violating) =>
        $$"""
        using System;
        namespace Bench;
        {{BenchmarkSourceText.JoinBlocks(types, i => GenerateType(i, violating))}}
        """;

    /// <summary>Builds one type covering locals, properties, returns, and positional, named and params arguments.</summary>
    /// <param name="index">The generated type index.</param>
    /// <param name="violating">Whether the sinks are named like secrets.</param>
    /// <returns>The generated type.</returns>
    private static string GenerateType(int index, bool violating)
    {
        var name = violating ? "token" : "label";
        var member = violating ? "ApiKey" : "DisplayName";
        var method = violating ? "CreateSecret" : "CreateLabel";
        return $$"""
            public class C{{index}}
            {
                public string {{member}} { get; } = Guid.NewGuid().ToString("N");

                public string {{method}}() => Guid.NewGuid().ToString();

                public void Store(string {{name}}) { }

                public void StoreAll(int count, params string[] {{name}}) { }

                public void Run(int seed)
                {
                    var {{name}} = Guid.NewGuid().ToString();
                    Store(Guid.NewGuid().ToString());
                    Store({{name}}: Guid.NewGuid().ToString());
                    StoreAll(seed, Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), Guid.NewGuid().ToString());
                    Console.WriteLine({{name}} + seed.ToString());
                }
            }
            """;
    }
}
