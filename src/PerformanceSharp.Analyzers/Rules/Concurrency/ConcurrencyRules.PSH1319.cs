// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>The PSH1319 descriptor.</summary>
internal static partial class ConcurrencyRules
{
    /// <summary>PSH1319 reports an omitted cancellation token available through an instance member.</summary>
    public static readonly DiagnosticDescriptor PassMemberCancellationToken = CreateOptIn(
        "PSH1319",
        "Pass the cancellation token available from an instance member",
        "Pass '{0}' to '{1}', or pass 'CancellationToken.None' to opt out",
        "Work can continue after cancellation when a call omits an available token. Forward the token held by the instance, or explicitly opt out when the operation must run without cancellation.");
}
