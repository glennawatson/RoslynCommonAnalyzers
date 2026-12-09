// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace SecuritySharp.Analyzers;

/// <summary>The SES1516 descriptor.</summary>
internal static partial class SecurityRules
{
    /// <summary>SES1516 — a regular expression runs on the backtracking engine with no match timeout.</summary>
    public static readonly DiagnosticDescriptor RegexWithoutMatchTimeout = DescriptorFactory.Create(
        "SES1516",
        "Regular expression has no match timeout",
        "'{0}' runs a regular expression with no match timeout, so a slow match on crafted input can hold the thread for as long as it takes; pass a match timeout or use RegexOptions.NonBacktracking",
        WebHardening,
        RegexWithoutMatchTimeoutDescription);

    /// <summary>The SES1516 rule description.</summary>
    private const string RegexWithoutMatchTimeoutDescription =
        "The default regex engine backtracks, and with no match timeout nothing stops a match that takes too long. "
        + "Input the application does not control can make even a simple pattern run far longer than expected, and a "
        + "pattern built at run time can be worse. Each slow match holds a thread, so enough of them deny service. Pass "
        + "a 'System.TimeSpan' match timeout (or 'matchTimeoutMilliseconds' on '[GeneratedRegex]') so a runaway match "
        + "throws 'RegexMatchTimeoutException', or pass 'RegexOptions.NonBacktracking' to use the linear-time engine. "
        + "Constant patterns with nested or overlapping quantifiers are reported by SES1509 instead.";
}
