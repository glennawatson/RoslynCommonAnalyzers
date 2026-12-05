// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers;

/// <summary>
/// Records, once per compilation, where the name of an <c>async void</c> method is used as a value: a method group,
/// an event subscription or a <c>nameof</c>. SST1905 asks it for every method it reports, so a compilation with many
/// such methods walks its trees twice in total instead of once per method.
/// </summary>
/// <param name="compilation">The compilation being analyzed.</param>
/// <remarks>
/// The first walk collects the names of <c>async void</c> methods, and the second records only value uses of those
/// names, so the index holds a handful of entries rather than every identifier in the compilation. The match is by
/// name, as <see cref="MethodGroupUses"/> is: a same-named member elsewhere also counts as a use.
/// </remarks>
internal sealed class AsyncVoidMethodGroupIndex(Compilation compilation)
{
    /// <summary>Guards the build so it runs once however many callbacks ask at the same time.</summary>
    private readonly object _gate = new();

    /// <summary>The value uses of each <c>async void</c> method name, or null until first asked.</summary>
    private Dictionary<string, List<UseSite>>? _uses;

    /// <summary>Returns whether a method declaration is <c>async</c> and returns <c>void</c>.</summary>
    /// <param name="method">The method declaration.</param>
    /// <returns><see langword="true"/> for an <c>async void</c> method.</returns>
    internal static bool IsAsyncVoid(MethodDeclarationSyntax method) =>
        method.Modifiers.Any(SyntaxKind.AsyncKeyword)
            && method.ReturnType is PredefinedTypeSyntax { Keyword.RawKind: (int)SyntaxKind.VoidKeyword };

    /// <summary>Returns whether a method name is used as a value anywhere in the compilation.</summary>
    /// <param name="name">The method name.</param>
    /// <param name="cancellationToken">A token that cancels the build.</param>
    /// <returns><see langword="true"/> when a value use exists.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool IsUsedAsValue(string name, CancellationToken cancellationToken) =>
        (Volatile.Read(ref _uses) ?? Build(cancellationToken)).ContainsKey(name);

    /// <summary>Returns whether a method name is used as a value inside one of a type's declarations.</summary>
    /// <param name="name">The method name.</param>
    /// <param name="declarations">The declarations of the type that can name the method.</param>
    /// <param name="cancellationToken">A token that cancels the build.</param>
    /// <returns><see langword="true"/> when a value use sits inside a declaration.</returns>
    internal bool IsUsedAsValueWithin(string name, ImmutableArray<SyntaxReference> declarations, CancellationToken cancellationToken)
    {
        if (!(Volatile.Read(ref _uses) ?? Build(cancellationToken)).TryGetValue(name, out var sites))
        {
            return false;
        }

        foreach (var site in sites)
        {
            foreach (var declaration in declarations)
            {
                if (declaration.SyntaxTree == site.Tree && declaration.Span.Contains(site.Position))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Collects the name of an <c>async void</c> method.</summary>
    /// <param name="method">The visited method declaration.</param>
    /// <param name="names">The names collected so far.</param>
    /// <returns><see langword="true"/> to keep walking.</returns>
    private static bool CollectName(MethodDeclarationSyntax method, ref HashSet<string> names)
    {
        if (IsAsyncVoid(method))
        {
            _ = names.Add(method.Identifier.ValueText);
        }

        return true;
    }

    /// <summary>Records a collected name used other than as the callee of a call.</summary>
    /// <param name="name">The visited simple name.</param>
    /// <param name="state">The names to look for, the uses found and the tree being walked.</param>
    /// <returns><see langword="true"/> to keep walking.</returns>
    private static bool RecordUse(SimpleNameSyntax name, ref UseScan state)
    {
        var text = name.Identifier.ValueText;
        if (!state.Names.Contains(text) || MethodGroupUses.IsCallee(name))
        {
            return true;
        }

        if (!state.Uses.TryGetValue(text, out var sites))
        {
            sites = [];
            state.Uses.Add(text, sites);
        }

        sites.Add(new(state.Tree, name.SpanStart));
        return true;
    }

    /// <summary>Builds the index, keeping the result of a racing callback.</summary>
    /// <param name="cancellationToken">A token that cancels the build.</param>
    /// <returns>The published index.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private Dictionary<string, List<UseSite>> Build(CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            var uses = _uses;
            if (uses is not null)
            {
                return uses;
            }

            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var tree in compilation.SyntaxTrees)
            {
                cancellationToken.ThrowIfCancellationRequested();
                _ = DescendantTraversalHelper.VisitDescendants<MethodDeclarationSyntax, HashSet<string>>(tree.GetRoot(cancellationToken), ref names, CollectName);
            }

            uses = new(StringComparer.Ordinal);
            foreach (var tree in compilation.SyntaxTrees)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var scan = new UseScan(names, uses, tree);
                _ = DescendantTraversalHelper.VisitDescendants<SimpleNameSyntax, UseScan>(tree.GetRoot(cancellationToken), ref scan, RecordUse);
            }

            Volatile.Write(ref _uses, uses);
            return uses;
        }
    }

    /// <summary>One value use of a method name.</summary>
    /// <param name="Tree">The tree the use is in.</param>
    /// <param name="Position">The use's position.</param>
    private readonly record struct UseSite(SyntaxTree Tree, int Position);

    /// <summary>The state threaded through the use walk of one tree.</summary>
    /// <param name="Names">The <c>async void</c> method names to look for.</param>
    /// <param name="Uses">The uses found so far.</param>
    /// <param name="Tree">The tree being walked.</param>
    private readonly record struct UseScan(HashSet<string> Names, Dictionary<string, List<UseSite>> Uses, SyntaxTree Tree);
}
