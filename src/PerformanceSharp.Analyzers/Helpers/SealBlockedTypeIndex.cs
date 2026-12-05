// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace PerformanceSharp.Analyzers;

/// <summary>Answers whether a class may be sealed, building the compilation's <see cref="SealBlockedTypes"/> once, on first demand.</summary>
/// <param name="compilation">The compilation being analyzed.</param>
internal sealed class SealBlockedTypeIndex(Compilation compilation)
{
    /// <summary>Guards the one-time build of the blocked set.</summary>
    private readonly object _gate = new();

    /// <summary>The compilation the blocked set is built from.</summary>
    private readonly Compilation _compilation = compilation;

    /// <summary>The blocked set, or <see langword="null"/> until the first candidate asks for it.</summary>
    private SealBlockedTypes? _blocked;

    /// <summary>Returns whether something derives from, or constrains to, a class.</summary>
    /// <param name="type">The class definition.</param>
    /// <param name="cancellationToken">A token that cancels the build.</param>
    /// <returns><see langword="true"/> when the class may not be sealed.</returns>
    /// <remarks>
    /// The first caller pays for the whole-compilation scan and every caller after it pays for a hash
    /// lookup, so a rule stays linear in the size of the compilation however many candidates it
    /// finds. A cancelled build stores nothing, so the next caller starts it again.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool IsBlocked(INamedTypeSymbol type, CancellationToken cancellationToken) =>
        (Volatile.Read(ref _blocked) ?? Build(cancellationToken)).Contains(type);

    /// <summary>Builds the blocked set under the lock, unless another caller already has.</summary>
    /// <param name="cancellationToken">A token that cancels the build.</param>
    /// <returns>The finished set.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private SealBlockedTypes Build(CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            var blocked = _blocked;
            if (blocked is null)
            {
                blocked = SealBlockedTypes.Build(_compilation, cancellationToken);
                Volatile.Write(ref _blocked, blocked);
            }

            return blocked;
        }
    }
}
