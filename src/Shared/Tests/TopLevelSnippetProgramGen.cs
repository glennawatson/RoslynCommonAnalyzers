// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

using CsCheck;

namespace RoslynCommon.Analyzers.Tests;

/// <summary>
/// CsCheck generators for programs built by <see cref="CSharpProgramGen"/> plus file-level declarations: stub framework types the
/// rules look up by metadata name, and top-level types such as static extension containers that a nested snippet cannot declare.
/// </summary>
internal static class TopLevelSnippetProgramGen
{
    /// <summary>The most top-level snippets added to one program, before repeats are numbered apart.</summary>
    private const int MaxFileTypes = 3;

    /// <summary>The line a file-scoped namespace is declared with in programs from <see cref="CSharpProgramGen"/>.</summary>
    private const string FileScopedNamespace = "namespace Fuzz;";

    /// <summary>The block form that replaces <see cref="FileScopedNamespace"/> so more declarations can follow it.</summary>
    private const string BlockNamespace = "namespace Fuzz\n{";

    /// <summary>The placeholder a snippet uses for its unique number.</summary>
    private const string UniqueHole = "#";

    /// <summary>Gets a generator of programs that also declare stub types and a random choice of top-level snippets.</summary>
    /// <param name="globalUsings">Whole <c>global using</c> lines placed before the usings, or an empty string.</param>
    /// <param name="stubs">Declarations always added after the program, such as stub framework namespaces, or an empty string.</param>
    /// <param name="fileTypes">
    /// Top-level declaration snippets, of which a random few are added. Each must compile on its own at file level;
    /// <c>#</c> becomes a number unique within the program, so suffix every declared name with it.
    /// </param>
    /// <param name="classMembers">Extra member snippets for the sealed class, as for <see cref="CSharpProgramGen.ProgramWith(string[], string[])"/>.</param>
    /// <param name="statements">Extra statement snippets for its methods, as for <see cref="CSharpProgramGen.ProgramWith(string[], string[])"/>.</param>
    /// <returns>The generator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Gen<string> ProgramWith(string globalUsings, string stubs, string[] fileTypes, string[] classMembers, string[] statements) =>
        Gen.Select(
            CSharpProgramGen.ProgramWith(classMembers, statements),
            fileTypes.Length == 0 ? Gen.Const(Array.Empty<string>()) : Gen.OneOf(fileTypes).Array[0, MaxFileTypes],
            (program, picked) => Assemble(globalUsings, stubs, picked, program));

    /// <summary>Joins the global usings, the program, the stubs, and the numbered top-level snippets into one file.</summary>
    /// <param name="globalUsings">The global using lines.</param>
    /// <param name="stubs">The stub declarations.</param>
    /// <param name="picked">The chosen top-level snippets.</param>
    /// <param name="program">The generated program.</param>
    /// <returns>The file text.</returns>
    private static string Assemble(string globalUsings, string stubs, string[] picked, string program)
    {
        var builder = new StringBuilder();
        if (globalUsings.Length > 0)
        {
            _ = builder.Append(globalUsings).Append('\n');
        }

        if (program.Contains(FileScopedNamespace, StringComparison.Ordinal))
        {
            _ = builder.Append(program.Replace(FileScopedNamespace, BlockNamespace, StringComparison.Ordinal)).Append("}\n");
        }
        else
        {
            _ = builder.Append(program);
        }

        _ = builder.Append('\n').Append(stubs).Append('\n');
        for (var i = 0; i < picked.Length; i++)
        {
            _ = builder.Append('\n').Append(picked[i].Replace(UniqueHole, $"_f{i.ToString(CultureInfo.InvariantCulture)}", StringComparison.Ordinal)).Append('\n');
        }

        return builder.ToString();
    }
}
