// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace SecuritySharp.Analyzers;

/// <summary>
/// Scans regex pattern text for a nested or overlapping unbounded quantifier: an unbounded quantifier
/// (<c>*</c>, <c>+</c>, or <c>{n,}</c>) applied to a group whose body itself repeats or offers a top-level
/// alternation, as in <c>(a+)+</c>, <c>(.*)*</c>, or <c>(a|aa)+</c>.
/// </summary>
internal static class RegexNestedQuantifierScan
{
    /// <summary>The length of a regex escape sequence -- the backslash and the single character it escapes.</summary>
    private const int EscapeSequenceLength = 2;

    /// <summary>
    /// Returns whether a regex pattern nests or overlaps quantifiers. Every group start is examined, so a nested
    /// culprit is found too. Escapes and character classes are skipped so their literal metacharacters never
    /// register as structure.
    /// </summary>
    /// <param name="pattern">The constant pattern text.</param>
    /// <returns><see langword="true"/> when the pattern carries a nested or overlapping unbounded quantifier.</returns>
    internal static bool Contains(string pattern)
    {
        var length = pattern.Length;
        var i = 0;
        while (i < length)
        {
            if (TrySkipLiteralRun(pattern, ref i))
            {
                continue;
            }

            if (pattern[i] == '(')
            {
                var close = FindGroupClose(pattern, i);
                if (close < 0)
                {
                    return false; // unbalanced parentheses would fail to compile at runtime
                }

                if (IsUnboundedQuantifier(pattern, close + 1)
                    && BodyRepeatsOrAlternates(pattern, i + 1, close))
                {
                    return true;
                }

                i++; // step into the group so a nested group gets its own examination
                continue;
            }

            i++;
        }

        return false;
    }

    /// <summary>Returns the index of the closing parenthesis matching the group opened at <paramref name="open"/>.</summary>
    /// <param name="pattern">The pattern text.</param>
    /// <param name="open">The index of the group's opening parenthesis.</param>
    /// <returns>The index of the matching close, or -1 when the group is unbalanced.</returns>
    private static int FindGroupClose(string pattern, int open)
    {
        var length = pattern.Length;
        var depth = 0;
        var j = open;
        while (j < length)
        {
            if (TrySkipLiteralRun(pattern, ref j))
            {
                continue;
            }

            var c = pattern[j];
            if (c == '(')
            {
                depth++;
            }
            else if (c == ')')
            {
                depth--;
                if (depth == 0)
                {
                    return j;
                }
            }

            j++;
        }

        return -1;
    }

    /// <summary>Advances past an escape sequence or a character class starting at an index, whose metacharacters are literal.</summary>
    /// <param name="pattern">The pattern text.</param>
    /// <param name="index">The index under inspection, moved past the escape or class when one starts there.</param>
    /// <returns><see langword="true"/> when the index was advanced and the scan continues from the new position.</returns>
    private static bool TrySkipLiteralRun(string pattern, ref int index)
    {
        var c = pattern[index];
        if (c == '\\')
        {
            index += EscapeSequenceLength;
            return true;
        }

        if (c != '[')
        {
            return false;
        }

        index = SkipCharacterClass(pattern, index);
        return true;
    }

    /// <summary>Returns the index just past a character class opened at <paramref name="open"/>.</summary>
    /// <param name="pattern">The pattern text.</param>
    /// <param name="open">The index of the class's opening bracket.</param>
    /// <returns>The index after the closing bracket, or the pattern length when the class is unterminated.</returns>
    private static int SkipCharacterClass(string pattern, int open)
    {
        var length = pattern.Length;
        var j = open + 1;
        if (j < length && pattern[j] == '^')
        {
            j++;
        }

        if (j < length && pattern[j] == ']')
        {
            j++; // a ']' immediately after '[' or '[^' is a literal member, not the terminator
        }

        while (j < length)
        {
            var c = pattern[j];
            if (c == '\\')
            {
                j += EscapeSequenceLength;
                continue;
            }

            if (c == ']')
            {
                return j + 1;
            }

            j++;
        }

        return length;
    }

    /// <summary>Returns whether the character at <paramref name="index"/> begins an unbounded quantifier.</summary>
    /// <param name="pattern">The pattern text.</param>
    /// <param name="index">The index immediately following a group's closing parenthesis.</param>
    /// <returns><see langword="true"/> for <c>*</c>, <c>+</c>, or an open-ended <c>{n,}</c>.</returns>
    private static bool IsUnboundedQuantifier(string pattern, int index)
    {
        if (index >= pattern.Length)
        {
            return false;
        }

        var c = pattern[index];
        return c is '*' or '+' || (c == '{' && IsOpenEndedBrace(pattern, index));
    }

    /// <summary>Returns whether a brace quantifier at <paramref name="index"/> has no upper bound (<c>{n,}</c>).</summary>
    /// <param name="pattern">The pattern text.</param>
    /// <param name="index">The index of the opening brace.</param>
    /// <returns><see langword="true"/> for <c>{n,}</c>; <see langword="false"/> for <c>{n}</c>, <c>{n,m}</c>, or a literal brace.</returns>
    private static bool IsOpenEndedBrace(string pattern, int index)
    {
        var length = pattern.Length;
        var j = index + 1;
        var digitStart = j;
        while (j < length && pattern[j] >= '0' && pattern[j] <= '9')
        {
            j++;
        }

        if (j == digitStart || j >= length || pattern[j] != ',')
        {
            return false; // '{n}' exact, or not a real quantifier
        }

        j++; // skip ','
        return j < length && pattern[j] == '}'; // '{n,}' unbounded; '{n,m}' is bounded
    }

    /// <summary>Returns whether a group body repeats an atom or offers a top-level alternation.</summary>
    /// <param name="pattern">The pattern text.</param>
    /// <param name="start">The inclusive start index of the group body.</param>
    /// <param name="end">The exclusive end index of the group body (the closing parenthesis).</param>
    /// <returns><see langword="true"/> when the body carries a quantifier or a depth-zero <c>|</c>.</returns>
    private static bool BodyRepeatsOrAlternates(string pattern, int start, int end)
    {
        var depth = 0;
        var j = start;
        while (j < end)
        {
            if (TrySkipLiteralRun(pattern, ref j))
            {
                continue;
            }

            var c = pattern[j];
            if (c == '(')
            {
                depth++;
            }
            else if (c == ')')
            {
                depth -= depth > 0 ? 1 : 0;
            }
            else if (RepeatsOrTopLevelAlternates(pattern, j, c, depth))
            {
                return true;
            }

            j++;
        }

        return false;
    }

    /// <summary>Returns whether a body character is a quantifier or a depth-zero alternation.</summary>
    /// <param name="pattern">The pattern text.</param>
    /// <param name="index">The index of the character under inspection.</param>
    /// <param name="c">The character under inspection.</param>
    /// <param name="depth">The parenthesis nesting depth at <paramref name="index"/>.</param>
    /// <returns><see langword="true"/> for <c>*</c>, <c>+</c>, an open-ended <c>{n,}</c>, or a top-level <c>|</c>.</returns>
    private static bool RepeatsOrTopLevelAlternates(string pattern, int index, char c, int depth) =>
        c is '*' or '+'
            || (c == '{' && IsOpenEndedBrace(pattern, index))
            || (c == '|' && depth == 0);
}
