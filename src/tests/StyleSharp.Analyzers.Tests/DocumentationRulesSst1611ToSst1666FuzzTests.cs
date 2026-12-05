// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST1611 to SST1666 documentation analyzers and their code fixes with generated programs.</summary>
public class DocumentationRulesSst1611ToSst1666FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(MemberDocumentationAnalyzer),
            typeof(Sst1633FileHeaderAnalyzer),
            typeof(Sst1649FileNameAnalyzer),
            typeof(Sst1653SingleLineSummaryAnalyzer),
            typeof(Sst1658NoRepeatedWordsAnalyzer),
            typeof(Sst1661CodeTagContentAnalyzer),
            typeof(Sst1662ThrownExceptionDocumentationAnalyzer),
            typeof(Sst1664SummaryParagraphAnalyzer),
            typeof(Sst1666DocumentationElementOrderAnalyzer),
        ],
        [
            typeof(ConstructorSummaryCodeFixProvider),
            typeof(DestructorSummaryCodeFixProvider),
            typeof(DocumentationPeriodCodeFixProvider),
            typeof(DocumentationStubCodeFixProvider),
            typeof(Sst1633FileHeaderCodeFixProvider),
            typeof(Sst1649FileNameCodeFixProvider),
            typeof(Sst1653SingleLineSummaryCodeFixProvider),
            typeof(Sst1658NoRepeatedWordsCodeFixProvider),
            typeof(Sst1661CodeTagContentCodeFixProvider),
            typeof(Sst1662ThrownExceptionDocumentationCodeFixProvider),
            typeof(Sst1664SummaryParagraphCodeFixProvider),
            typeof(Sst1666DocumentationElementOrderCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1611 to SST1666.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        /// <summary>Adds numbers.</summary>
        /// <param name="left">The left.</param>
        public int Add#(int left, int right) => left + right;

        /// <summary>Gets one.</summary>
        public int One#() => 1;

        /// <summary>Does nothing.</summary>
        public void Nothing#()
        {
        }

        /// <summary>Picks one.</summary>
        public T Pick#<T>(T first, T second) => first;
        """,
        """
        /// <summary>Takes everything and documents it all.</summary>
        /// <param name="value">The value.</param>
        /// <returns>The value.</returns>
        public int Complete#(int value) => value;

        /// <summary>Takes in a reference.</summary>
        /// <param name="value">The value.</param>
        public void Reference#(ref int value) => value++;

        /// <summary>Asynchronous work.</summary>
        public async Task<int> Work#(int value)
        {
            await Task.Delay(1);
            return value;
        }

        /// <summary>A type that inherits its documentation.</summary>
        public sealed class Inherited#
        {
            /// <inheritdoc/>
            public override string ToString() => "x";
        }
        """,
        """
        public sealed class Widget#
        {
            /// <summary>Makes a widget.</summary>
            public Widget#()
            {
            }

            /// <summary>Makes a widget from a value.</summary>
            private Widget#(int value)
            {
            }

            /// <summary>Static setup.</summary>
            static Widget#()
            {
            }

            /// <summary>Cleans up.</summary>
            ~Widget#()
            {
            }
        }
        """,
        """
        public sealed class Gadget#<T>
        {
            /// <summary>Makes a gadget.</summary>
            public Gadget#()
            {
            }

            /// <summary>Releases it.</summary>
            ~Gadget#()
            {
            }
        }

        public struct Gizmo#
        {
            private int _value;

            /// <summary>Sets it.</summary>
            public Gizmo#(int value)
            {
                _value = value;
            }
        }
        """,
        """
        /// <summary>No period here</summary>
        public int NoPeriod#;

        /// <summary>Has a period.</summary>
        public int WithPeriod#;

        /// <summary>
        /// Ends with a question?
        /// </summary>
        public int Question#;

        /// <summary>Ends with <c>code</c></summary>
        public int Code#;

        /// <summary>Gets the value</summary>
        /// <returns>The value</returns>
        public int Value#() => 1;

        /// <summary>Is it set</summary>
        public bool IsSet# { get; set; }
        """,
        """
        /// <summary>
        /// Short text.
        /// </summary>
        public int Short#() => 1;

        /// <summary>
        /// Returns <see langword="null"/> never.
        /// </summary>
        public string? Never#() => null;

        /** <summary>
         * Block style.
         * </summary> */
        public int Block#() => 1;

        /// <summary>
        /// This summary runs over several lines but is still long enough to stay at or above the one hundred character limit.
        /// </summary>
        public int Long#() => 1;
        """,
        """
        /// <summary>Gets the the value.</summary>
        public int Value#;

        /// <summary>The end. End of story.</summary>
        public int Fine#;

        /// <summary>Uses <c>the the</c> in code and <see cref="int"/> int.</summary>
        public int Code#;

        /// <summary>
        /// Spans the
        /// the lines.
        /// </summary>
        public int Wrapped#;

        /// <summary>Takes a value.</summary>
        /// <param name="value">The The input.</param>
        public int Parameter#(int value) => value;
        """,
        """
        /// <summary>Returns <code>value + 1</code>.</summary>
        public int Increment#(int value) => value + 1;

        /// <summary>
        /// Example:
        /// <c>
        /// var x = 1;
        /// var y = 2;
        /// </c>
        /// </summary>
        public int Multi#() => 1;

        /// <summary>Plain <c>ok</c>.</summary>
        public int Fine#() => 1;

        /// <summary>Empty <c></c> and <code></code> tags.</summary>
        public int Empty#() => 1;
        """,
        """
        /// <summary>Checks the text.</summary>
        /// <param name="text">The text.</param>
        public void Check#(string? text)
        {
            if (text is null)
            {
                throw new ArgumentNullException(nameof(text));
            }
        }

        /// <summary>Documented throw.</summary>
        /// <exception cref="InvalidOperationException">Always.</exception>
        public void Documented#() => throw new InvalidOperationException();

        /// <summary>Throw expression.</summary>
        /// <param name="text">The text.</param>
        /// <returns>The text.</returns>
        public string Coalesce#(string? text) => text ?? throw new ArgumentNullException(nameof(text));

        /// <summary>Throws several kinds.</summary>
        /// <param name="value">The value.</param>
        public void Several#(int value)
        {
            if (value > 1)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            throw new InvalidOperationException("x");
        }

        /// <summary>A lambda throws.</summary>
        /// <returns>The action.</returns>
        public Action Lambda#() => () => throw new InvalidOperationException();

        /// <inheritdoc/>
        public void Inherited#() => throw new NotSupportedException();
        """,
        """
        public sealed class Guarded#
        {
            /// <summary>Makes it.</summary>
            /// <param name="value">The value.</param>
            public Guarded#(string value)
            {
                if (value.Length == 0)
                {
                    throw new ArgumentException("empty", nameof(value));
                }
            }

            /// <summary>Adds them.</summary>
            /// <param name="left">The left.</param>
            /// <param name="right">The right.</param>
            /// <returns>The sum.</returns>
            public static Guarded# operator +(Guarded# left, Guarded# right) => throw new NotSupportedException();

            /// <summary>Converts a number.</summary>
            /// <param name="value">The value.</param>
            /// <returns>The converted value.</returns>
            public static explicit operator Guarded#(int value) => throw new NotImplementedException();
        }
        """,
        """
        /// <summary>
        /// Stores the running total.
        ///
        /// The total is reset when the batch closes.
        /// </summary>
        public int Total#;

        /// <summary>
        /// First paragraph with <c>code</c>.
        ///
        /// Second paragraph.
        /// </summary>
        public int Nested#;

        /// <summary>
        ///
        /// Only a leading blank line.
        /// </summary>
        public int Leading#;

        /// <summary>
        /// One paragraph.
        ///
        /// Two paragraphs.
        ///
        /// Three paragraphs.
        /// </summary>
        public int Three#;
        """,
        """
        /// <summary>Returns the supplied value.</summary>
        /// <returns>The supplied value.</returns>
        /// <param name="value">The value to return.</param>
        public int Echo#(int value) => value;

        /// <remarks>Notes.</remarks>
        /// <summary>Reordered.</summary>
        public int Remarks#;

        /// <summary>Generic.</summary>
        /// <param name="value">The value.</param>
        /// <typeparam name="T">The type.</typeparam>
        public T Pick#<T>(T value) => value;

        /** <returns>The result.</returns>
         * <summary>Block order.</summary> */
        public int BlockOrder#() => 1;

        /// <summary>Sorted by kind.</summary>
        /// <exception cref="InvalidOperationException">Never.</exception>
        /// <param name="value">The value.</param>
        public int Exception#(int value) => value;

        /// <example>Use it.</example>
        /// <summary>Example before summary.</summary>
        /// <seealso cref="int"/>
        public int Example#() => 1;
        """,
    ];

    /// <summary>Statements aimed at SST1611 to SST1666.</summary>
    private static readonly string[] Statements =
    [
        """
        // A plain comment.
        var documented# = a + 1;
        a = documented#;
        """,
        """
        /// <summary>A local function.</summary>
        int Local#(int value) => value + 1;

        a = Local#(a);
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
