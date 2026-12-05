// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;

using CsCheck;

namespace RoslynCommon.Analyzers.Tests;

/// <summary>CsCheck generators for C# programs that compile without errors, used to fuzz every analyzer and code fix.</summary>
/// <remarks>
/// Programs are assembled from <see cref="CSharpSnippets"/>. Each type only receives members its kind can hold,
/// so any compile error after a code fix is a defect in the fix, not in the program.
/// </remarks>
internal static class CSharpProgramGen
{
    /// <summary>The placeholder a snippet uses for its unique number.</summary>
    private const string UniqueHole = "#";

    /// <summary>The placeholder a snippet uses for the name of its containing type.</summary>
    private const string TypeNameHole = "%";

    /// <summary>How a snippet writes a literal <c>#</c>, for a preprocessor directive.</summary>
    private const string EscapedHash = "##";

    /// <summary>How a snippet writes a literal <c>%</c>, for the remainder operator.</summary>
    private const string EscapedPercent = "%%";

    /// <summary>Stands in for an escaped <c>#</c> while holes are filled; no C# source contains it.</summary>
    private const string LiteralHashMarker = "\u0001";

    /// <summary>Stands in for an escaped <c>%</c> while holes are filled; no C# source contains it.</summary>
    private const string LiteralPercentMarker = "\u0002";

    /// <summary>The most members picked for a generated type, before repeats are dropped.</summary>
    private const int MaxMembers = 8;

    /// <summary>The most statements a generated method holds.</summary>
    private const int MaxStatements = 6;

    /// <summary>The most methods a generated type holds.</summary>
    private const int MaxMethods = 2;

    /// <summary>The lines a method body holds besides its statements: an optional await and the return.</summary>
    private const int MethodFrameLines = 2;

    /// <summary>The most types a generated program declares.</summary>
    private const int MaxTypes = 3;

    /// <summary>The using directives every program starts with.</summary>
    private const string Usings = """
        using System;
        using System.Collections.Generic;
        using System.IO;
        using System.Linq;
        using System.Text;
        using System.Threading;
        using System.Threading.Tasks;
        """;

    /// <summary>The kinds of type a program can declare, with the members each can hold.</summary>
    private static readonly TypeKind[] TypeKinds =
    [
        new("public sealed class %", "Owner", CSharpSnippets.ClassMembers, [], Methods.Instance),
        new("public class %", "Base", CSharpSnippets.OpenClassMembers, [], Methods.Instance),
        new("public abstract class %", "Shape", CSharpSnippets.AbstractClassMembers, [], Methods.Instance),
        new("public static class %", "Helpers", CSharpSnippets.StaticClassMembers, [], Methods.Static),
        new("public struct %", "Counter", CSharpSnippets.StructMembers, [], Methods.Instance),
        new("public readonly struct %", "Point", CSharpSnippets.ReadonlyStructMembers, CSharpSnippets.ReadonlyStructRequiredMembers, Methods.Instance),
        new("public sealed record %(int Value, string Name)", "Item", CSharpSnippets.RecordMembers, [], Methods.Instance),
        new("public sealed class % : IDisposable", "Resource", CSharpSnippets.ClassMembers, CSharpSnippets.DisposableRequiredMembers, Methods.Instance),
        new("public interface I%", "Service", CSharpSnippets.InterfaceMembers, [], Methods.None),
        new("public enum %", "Kind", CSharpSnippets.EnumMembers, [], Methods.None),
    ];

    /// <summary>Which methods a kind of type can hold.</summary>
    private enum Methods
    {
        /// <summary>No generated methods; an interface or enum.</summary>
        None = 0,

        /// <summary>Instance methods.</summary>
        Instance = 1,

        /// <summary>Static methods; a static class.</summary>
        Static = 2,
    }

    /// <summary>Gets a generator of whole, compiling C# programs.</summary>
    internal static Gen<string> Program =>
        Gen.Select(Gen.Bool, TypeGen(CSharpSnippets.Statements).Array[1, MaxTypes], static (fileScoped, types) => RenderProgram(fileScoped, types, []));

    /// <summary>Gets a generator of programs that always hold a sealed class drawing on extra snippets aimed at the rules under test.</summary>
    /// <param name="classMembers">
    /// Extra member snippets for the sealed class. Each must compile on its own in a sealed class; <c>#</c> is a unique
    /// number and <c>%</c> the class name.
    /// </param>
    /// <param name="statements">
    /// Extra statement snippets for its methods. Each must compile in both a synchronous and an async method that take
    /// <c>int a, string s, int[] xs</c>; <c>#</c> is a unique suffix for locals.
    /// </param>
    /// <returns>The generator.</returns>
    /// <remarks>In every snippet, write <c>##</c> for a literal <c>#</c> (a directive) and <c>%%</c> for a literal <c>%</c> (modulo).</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Gen<string> ProgramWith(string[] classMembers, string[] statements) =>
        ProgramWith(classMembers, statements, []);

    /// <summary>Gets a generator of programs holding a sealed class with extra snippets, plus extra top-level types.</summary>
    /// <param name="classMembers">Extra member snippets for the sealed class, as for <see cref="ProgramWith(string[], string[])"/>.</param>
    /// <param name="statements">Extra statement snippets for its methods, as for <see cref="ProgramWith(string[], string[])"/>.</param>
    /// <param name="types">
    /// Whole top-level type declarations placed in the program's namespace, such as a static class of extension methods or
    /// an extension block. Each must compile on its own; <c>#</c> is a unique number.
    /// </param>
    /// <returns>The generator.</returns>
    /// <remarks>In every snippet, write <c>##</c> for a literal <c>#</c> (a directive) and <c>%%</c> for a literal <c>%</c> (modulo).</remarks>
    internal static Gen<string> ProgramWith(string[] classMembers, string[] statements, string[] types)
    {
        var target = new TypeKind("public sealed class %", "Target", [.. CSharpSnippets.ClassMembers, .. classMembers], [], Methods.Instance);
        string[] pool = [.. CSharpSnippets.Statements, .. statements];
        var topLevel = types.Length == 0 ? Gen.Const(Array.Empty<string>()) : Gen.OneOf(types).Array[0, MaxTypes - 1];
        return Gen.Select(
            Gen.Bool,
            TypeGen(target, pool),
            TypeGen(pool).Array[0, MaxTypes - 1],
            topLevel,
            static (fileScoped, first, rest, extra) => RenderProgram(fileScoped, [first, .. rest], extra));
    }

    /// <summary>Gets a generator of one type of any kind: some of its members, and some methods.</summary>
    /// <param name="statements">The statement snippets methods draw on.</param>
    /// <returns>The generator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Gen<GeneratedType> TypeGen(string[] statements) =>
        from kind in Gen.OneOf(TypeKinds)
        from type in TypeGen(kind, statements)
        select type;

    /// <summary>Gets a generator of one type of a given kind: some of its members, and some methods.</summary>
    /// <param name="kind">The kind of type.</param>
    /// <param name="statements">The statement snippets methods draw on.</param>
    /// <returns>The generator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Gen<GeneratedType> TypeGen(TypeKind kind, string[] statements) =>
        from members in Gen.OneOf(kind.Members).Array[1, MaxMembers]
        from methods in kind.Methods == Methods.None ? Gen.Const(Array.Empty<string>()) : MethodGen(kind.Methods == Methods.Static, statements).Array[0, MaxMethods]
        select new GeneratedType(kind, [.. kind.Required, .. Distinct(members), .. methods]);

    /// <summary>Gets a generator of one method whose body is a run of statements.</summary>
    /// <param name="isStatic">Whether the method is declared in a static class.</param>
    /// <param name="statements">The statement snippets to draw on.</param>
    /// <returns>The generator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Gen<string> MethodGen(bool isStatic, string[] statements) =>
        Gen.Select(
            Gen.Bool,
            Gen.OneOf(statements).Array[0, MaxStatements],
            Gen.OneOf(CSharpSnippets.SynchronousStatements).Array[0, 1],
            Gen.OneOf(CSharpSnippets.AsyncStatements).Array[0, 1],
            (isAsync, statements, synchronous, asynchronous) =>
                RenderMethod(isStatic, isAsync, isAsync ? [.. statements, .. asynchronous] : [.. statements, .. synchronous]));

    /// <summary>Keeps the first copy of each snippet, so a type never declares the same member twice.</summary>
    /// <param name="snippets">The picked snippets.</param>
    /// <returns>The snippets without repeats, in their first order.</returns>
    private static string[] Distinct(string[] snippets)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var kept = new List<string>(snippets.Length);
        foreach (var snippet in snippets)
        {
            if (seen.Add(snippet))
            {
                kept.Add(snippet);
            }
        }

        return [.. kept];
    }

    /// <summary>Renders one method around a list of statements.</summary>
    /// <param name="isStatic">Whether the method is static.</param>
    /// <param name="isAsync">Whether the method is async.</param>
    /// <param name="statements">The statements, each still holding its <c>#</c> hole.</param>
    /// <returns>The method source, with its own <c>#</c> hole for its name.</returns>
    private static string RenderMethod(bool isStatic, bool isAsync, string[] statements)
    {
        var lines = new List<string>(statements.Length + MethodFrameLines);
        if (isAsync)
        {
            lines.Add("await Task.Delay(1, cancellationToken).ConfigureAwait(false);");
        }

        // Each statement gets its own suffix after the method's number, so locals stay distinct in the body.
        for (var i = 0; i < statements.Length; i++)
        {
            lines.Add(ProtectLiterals(statements[i]).Replace(UniqueHole, $"{UniqueHole}_{i}", StringComparison.Ordinal));
        }

        lines.Add("return a;");
        var modifiers = isStatic ? "public static" : "public";
        var signature = isAsync
            ? $"{modifiers} async Task<int> RunAsync#(int a, string s, int[] xs, CancellationToken cancellationToken)"
            : $"{modifiers} int Run#(int a, string s, int[] xs)";
        return $"{signature}\n{{\n{Indent(string.Join("\n", lines))}\n}}";
    }

    /// <summary>Renders a program from its types, numbering every snippet and naming every type.</summary>
    /// <param name="fileScoped">Whether to use a file-scoped namespace.</param>
    /// <param name="types">The generated types.</param>
    /// <param name="topLevel">Whole top-level type snippets, each still holding its <c>#</c> hole.</param>
    /// <returns>The program source.</returns>
    private static string RenderProgram(bool fileScoped, GeneratedType[] types, string[] topLevel)
    {
        var unique = 0;
        var declarations = new string[types.Length + topLevel.Length];
        for (var t = 0; t < types.Length; t++)
        {
            var kind = types[t].Kind;
            var name = $"{kind.NamePrefix}{t.ToString(CultureInfo.InvariantCulture)}";
            var members = new string[types[t].Members.Length];
            for (var m = 0; m < members.Length; m++)
            {
                members[m] = ProtectLiterals(types[t].Members[m])
                    .Replace(UniqueHole, unique.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
                    .Replace(TypeNameHole, name, StringComparison.Ordinal);
                unique++;
            }

            var header = kind.Declaration.Replace(TypeNameHole, name, StringComparison.Ordinal);
            declarations[t] = $"/// <summary>A generated type.</summary>\n{header}\n{{\n{Indent(string.Join("\n\n", members))}\n}}";
        }

        for (var t = 0; t < topLevel.Length; t++)
        {
            declarations[types.Length + t] = ProtectLiterals(topLevel[t]).Replace(UniqueHole, unique.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
            unique++;
        }

        var body = string.Join("\n\n", declarations);

        // A file-scoped namespace cannot hold a nested namespace (CS8955), so a snippet that declares one forces the block form.
        var program = fileScoped && !DeclaresNamespace(topLevel)
            ? $"{Usings}\n\nnamespace Fuzz;\n\n{body}\n"
            : $"{Usings}\n\nnamespace Fuzz\n{{\n{Indent(body)}\n}}\n";
        return program
            .Replace(LiteralHashMarker, UniqueHole, StringComparison.Ordinal)
            .Replace(LiteralPercentMarker, TypeNameHole, StringComparison.Ordinal);
    }

    /// <summary>Returns whether any top-level snippet declares a namespace of its own.</summary>
    /// <param name="topLevel">The top-level type snippets.</param>
    /// <returns><see langword="true"/> when a snippet starts with a <c>namespace</c> declaration.</returns>
    private static bool DeclaresNamespace(string[] topLevel)
    {
        foreach (var snippet in topLevel)
        {
            if (snippet.AsSpan().TrimStart().StartsWith("namespace ", StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Hides the escaped <c>##</c> and <c>%%</c> from hole filling; <see cref="RenderProgram"/> turns them back into one character.</summary>
    /// <param name="snippet">The snippet.</param>
    /// <returns>The snippet with its escapes replaced by markers.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string ProtectLiterals(string snippet) =>
        snippet
            .Replace(EscapedHash, LiteralHashMarker, StringComparison.Ordinal)
            .Replace(EscapedPercent, LiteralPercentMarker, StringComparison.Ordinal);

    /// <summary>Indents every non-empty line by one level.</summary>
    /// <param name="text">The text to indent.</param>
    /// <returns>The indented text.</returns>
    private static string Indent(string text)
    {
        var lines = text.Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            if (lines[i].Length > 0)
            {
                lines[i] = $"    {lines[i]}";
            }
        }

        return string.Join("\n", lines);
    }

    /// <summary>A kind of type: how it is declared and the members it can legally hold.</summary>
    /// <param name="Declaration">The declaration line, with <c>%</c> for the type name.</param>
    /// <param name="NamePrefix">The type name before its number.</param>
    /// <param name="Members">The member snippets this kind can hold.</param>
    /// <param name="Required">The member snippets this kind always has.</param>
    /// <param name="Methods">Which generated methods this kind can hold.</param>
    private sealed record TypeKind(string Declaration, string NamePrefix, string[] Members, string[] Required, Methods Methods);

    /// <summary>One generated type: its kind and its member snippets, each still holding its holes.</summary>
    /// <param name="Kind">The kind of type.</param>
    /// <param name="Members">The member snippets.</param>
    private sealed record GeneratedType(TypeKind Kind, string[] Members);
}
