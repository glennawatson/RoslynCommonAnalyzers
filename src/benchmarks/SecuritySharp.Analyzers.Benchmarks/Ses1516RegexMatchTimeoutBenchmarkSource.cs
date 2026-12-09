// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace SecuritySharp.Analyzers.Benchmarks;

/// <summary>Builds realistic regex use, and the look-alike calls the rule must reject, for SES1516.</summary>
internal static class Ses1516RegexMatchTimeoutBenchmarkSource
{
    /// <summary>The reportable regex sites in each violating application type.</summary>
    internal const int ViolationsPerType = 6;

    /// <summary>The untimed regex sites that must produce diagnostics.</summary>
    private const string ViolatingStatements = """
        var glob = new Regex($"^{Regex.Escape(input)}$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        Regex targetTyped = new(@"^[A-Z]{3}-\d+$");
        _ = Regex.IsMatch(input, @"^\d+$");
        _ = Regex.Replace(input, @"\s+", " ");
        _ = Regex.Split(input, ",");
        _ = Regex.Count(input, "[aeiou]");
        """;

    /// <summary>Creates a regex workload against the real framework types.</summary>
    /// <param name="nodes">The number of application types.</param>
    /// <param name="violating">Whether each type also runs untimed regexes.</param>
    /// <returns>The generated C# source.</returns>
    internal static string Generate(int nodes, bool violating) =>
        $$"""
        using System;
        using System.Collections.Generic;
        using System.Text;
        using System.Text.RegularExpressions;
        namespace Bench;

        {{BenchmarkSourceText.JoinBlocks(nodes, index => GenerateType(index, violating))}}
        """;

    /// <summary>Creates one application type with clean paths and optional untimed regex sites.</summary>
    /// <param name="index">The unique type index.</param>
    /// <param name="violating">Whether to include the reportable sites.</param>
    /// <returns>The type declaration.</returns>
    private static string GenerateType(int index, bool violating) =>
        $$"""
        public static class Parser{{index}}
        {
            private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(1);
            private static readonly Regex Timed = new(@"^\w+$", RegexOptions.None, Timeout);
            private static readonly Regex Linear = new Regex(@"^[a-z]+$", RegexOptions.NonBacktracking);

            [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
            private static Regex DatePattern() => Timed;

            public static string Parse(string input, RegexOptions dynamicOptions)
            {
                var builder = new StringBuilder(input.Length);
                List<string> parts = new(4);
                Dictionary<string, int> counts = new();
                _ = input.Replace("a", "b");
                _ = input.Split(',');
                _ = Timed.IsMatch(input);
                _ = Timed.Match(input).Success;
                _ = Linear.Replace(input, "x");
                _ = Regex.IsMatch(input, @"^\d+$", RegexOptions.None, Timeout);
                _ = Regex.Replace(input, @"\s+", " ", RegexOptions.None, Timeout);
                _ = Regex.Split(input, ",", RegexOptions.NonBacktracking);
                _ = new Regex(input, dynamicOptions);
                _ = Regex.Escape(input);
                parts.Add(input);
                counts[input] = parts.Count;
                builder.Append(input);
                {{(violating ? ViolatingStatements : string.Empty)}}
                return builder.ToString();
            }
        }
        """;
}
