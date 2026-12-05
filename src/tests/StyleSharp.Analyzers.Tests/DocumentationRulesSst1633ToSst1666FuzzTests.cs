// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the Documentation analyzers SST1633 to SST1666 and their code fixes with generated programs.</summary>
public class DocumentationRulesSst1633ToSst1666FuzzTests
{
    /// <summary>The analyzers and code fixes of SST1633 to SST1666.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(DocumentationCommentStyleAnalyzer),
            typeof(DocumentationTextAnalyzer),
            typeof(ExtensionBlockDocumentationAnalyzer),
            typeof(MemberDocumentationAnalyzer),
            typeof(PropertyValueDocumentationAnalyzer),
            typeof(Sst1633FileHeaderAnalyzer),
            typeof(Sst1644DocumentationHeaderBlankLineAnalyzer),
            typeof(Sst1648InheritDocAnalyzer),
            typeof(Sst1653SingleLineSummaryAnalyzer),
            typeof(Sst1658NoRepeatedWordsAnalyzer),
            typeof(Sst1660ParameterDocumentationOrderAnalyzer),
            typeof(Sst1661CodeTagContentAnalyzer),
            typeof(Sst1662ThrownExceptionDocumentationAnalyzer),
            typeof(Sst1665ExceptionDescriptionAnalyzer),
            typeof(Sst1666DocumentationElementOrderAnalyzer),
        ],
        [
            typeof(ConstructorSummaryCodeFixProvider),
            typeof(DestructorSummaryCodeFixProvider),
            typeof(DocumentationPeriodCodeFixProvider),
            typeof(DocumentationStubCodeFixProvider),
            typeof(PropertySummaryCodeFixProvider),
            typeof(RestrictedPropertySummaryCodeFixProvider),
            typeof(Sst1628TextBeginsWithCapitalCodeFixProvider),
            typeof(Sst1633FileHeaderCodeFixProvider),
            typeof(Sst1653SingleLineSummaryCodeFixProvider),
            typeof(Sst1658NoRepeatedWordsCodeFixProvider),
            typeof(Sst1659EmptyCommentCodeFixProvider),
            typeof(Sst1660ParameterDocumentationOrderCodeFixProvider),
            typeof(Sst1661CodeTagContentCodeFixProvider),
            typeof(Sst1662ThrownExceptionDocumentationCodeFixProvider),
            typeof(Sst1666DocumentationElementOrderCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1633 to SST1666.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        /// <summary>
        /// Spans two lines.
        /// </summary>
        public void TwoLine#() { }

        /// <summary>
        /// First line
        /// second line
        /// third line
        /// </summary>
        public int Three#;

        /// <summary>The summary.</summary>
        public void One#() { }

        /// <summary>
        /// </summary>
        public void Empty#() { }

        /// <summary/>
        public void SelfClosing#() { }

        /// <summary>   </summary>
        public void Blank#() { }
        """,
        """
        /// <summary>lowercase start without a period</summary>
        public void Lower#() { }

        /// <summary>Ends with a question?</summary>
        public void Question#() { }

        /// <summary>Ends with an exclamation!</summary>
        public void Exclaim#() { }

        /// <summary>Does the the thing a a lot.</summary>
        public void Repeat#() { }

        /// <summary>Text with <see cref="string"/> and <c>code</c> in it</summary>
        public void Inline#() { }

        /// <summary>
        /// First paragraph.
        /// <para>Second paragraph.</para>
        /// </summary>
        public void Paragraph#() { }

        /// <summary>Uses &amp; and &lt;T&gt; and <![CDATA[raw <text>]]>.</summary>
        public void Entities#() { }
        """,
        """
        /// <summary>Order.</summary>
        /// <param name="second">The second.</param>
        /// <param name="first">The first.</param>
        public void Order#(int first, int second) { }

        /// <summary>Missing.</summary>
        /// <param name="first">The first.</param>
        public void Missing#(int first, int second) { }

        /// <summary>Extra.</summary>
        /// <param name="first">The first.</param>
        /// <param name="ghost">Nothing.</param>
        public void Extra#(int first) { }

        /// <summary>Generic.</summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="value">The value.</param>
        public void Generic#<T>(T value) { }

        /// <summary>Duplicate.</summary>
        /// <param name="v">One.</param>
        /// <param name="v">Two.</param>
        public void Dup#(int v) { }

        /// <summary>Empty param.</summary>
        /// <param name="v"></param>
        public void EmptyParam#(int v) { }

        /// <summary>Ref and out.</summary>
        /// <param name="o">The out.</param>
        /// <param name="r">The ref.</param>
        public void ByRef#(ref int r, out int o) { o = r; }
        """,
        """
        /// <summary>Throws.</summary>
        /// <exception cref="ArgumentNullException">When null.</exception>
        public void Throws#(string t)
        {
            if (t is null)
            {
                throw new ArgumentNullException(nameof(t));
            }
        }

        /// <summary>Undocumented.</summary>
        public void Undocumented#(string t) { throw new InvalidOperationException("x"); }

        /// <summary>Empty description.</summary>
        /// <exception cref="InvalidOperationException"></exception>
        public void EmptyDesc#() { throw new InvalidOperationException(); }

        /// <summary>Wrong exception.</summary>
        /// <exception cref="NotSupportedException">Never.</exception>
        public void Wrong#() { throw new InvalidOperationException(); }

        /// <summary>Rethrow.</summary>
        public void Rethrow#()
        {
            try
            {
                Console.Write("");
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>Guard helpers.</summary>
        public void Helper#(string t)
        {
            ArgumentNullException.ThrowIfNull(t);
            ArgumentException.ThrowIfNullOrEmpty(t);
        }

        /// <summary>Expression.</summary>
        public int Expr#(int v) => v > 0 ? v : throw new ArgumentOutOfRangeException(nameof(v));

        /// <summary>Async throws.</summary>
        public async Task Async#(string t) { await Task.Yield(); throw new InvalidOperationException(); }

        /// <summary>Base exception documented.</summary>
        /// <exception cref="Exception">Any.</exception>
        public void Base#() { throw new ArgumentException("x"); }

        public void NoDocs#() { throw new InvalidOperationException(); }

        /// <summary>Gets a value.</summary>
        /// <value>The value.</value>
        public int ThrowingProp# { get { throw new NotSupportedException(); } }
        """,
        """
        /// <summary>Gets the name.</summary>
        public string Name# { get; } = "";

        /// <summary>Gets or sets the count.</summary>
        /// <value>The count.</value>
        public int Count# { get; set; }

        /// <summary>Sets the flag.</summary>
        public bool Flag# { set { } }

        /// <summary>Gets or sets a value indicating whether it is on.</summary>
        public bool On# { get; set; }

        /// <summary>The thing.</summary>
        public int Thing# { get; private set; }

        /// <summary>Gets the item.</summary>
        /// <value></value>
        public int Item# => 1;

        public int Undocumented# { get; set; }
        """,
        """
        public sealed class Docs#
        {
            /// <summary>Initializes a new instance of the <see cref="Docs#"/> class.</summary>
            public Docs#() { }

            /// <summary>Wrong constructor summary.</summary>
            public Docs#(int x) { }

            /// <summary>Finalizes an instance.</summary>
            ~Docs#() { }

            /// <summary>Wrong static summary.</summary>
            static Docs#() { }

            /// <summary>Gets or sets the value.</summary>
            public int Value { get; private set; }

            /// <summary>Gets the thing.</summary>
            /// <param name="i">The index.</param>
            public int this[int i] => i;

            /// <summary>Raised.</summary>
            public event EventHandler? Raised;

            /// <summary>Operator.</summary>
            public static Docs# operator +(Docs# l, Docs# r) => l;

            /// <summary>Implicit.</summary>
            public static implicit operator int(Docs# d) => 0;

            public Docs#(string undocumented) { }
        }
        """,
        """
        public class DocBase#
        {
            /// <summary>Base.</summary>
            public virtual void Run() { }

            /// <summary>Property.</summary>
            public virtual int P => 0;
        }
        public sealed class DocDerived# : DocBase#
        {
            /// <inheritdoc/>
            public override void Run() { }

            /// <inheritdoc cref="DocBase#.P"/>
            public override int P => 1;

            /// <inheritdoc />
            /// <remarks>Extra.</remarks>
            public void NotAnOverride() { }

            /// <summary>Has summary.</summary><inheritdoc/>
            public void Both() { }
        }
        public interface IDoc#
        {
            /// <summary>Member.</summary>
            void M();
        }
        public sealed class ImplDoc# : IDoc#
        {
            /// <inheritdoc/>
            public void M() { }
        }
        """,
        """
        /// <summary>Uses <c>code</c> and <c></c> empty and <c> </c>.</summary>
        /// <remarks><code></code><code>int x = 1;</code></remarks>
        public void Code#() { }

        /// <summary>
        /// <code>
        /// var x = 1;
        /// </code>
        /// </summary>
        public void CodeBlock#() { }

        /// <summary>Plain <code>inline block</code> text.</summary>
        public void CodeInline#() { }
        """,
        """
        /// <returns>The value.</returns>
        /// <param name="v">The value.</param>
        /// <summary>Out of order.</summary>
        /// <remarks>Remarks.</remarks>
        public int OrderA#(int v) => v;

        /// <remarks>Remarks first.</remarks>
        /// <summary>Summary after.</summary>
        /// <example>Example.</example>
        /// <seealso cref="Console"/>
        /// <exception cref="ArgumentException">Bad.</exception>
        public void OrderB#() { }

        /// <summary>In order.</summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="v">The value.</param>
        /// <returns>The value.</returns>
        /// <exception cref="ArgumentException">Bad.</exception>
        /// <remarks>Remarks.</remarks>
        /// <example>Example.</example>
        /// <seealso cref="Console"/>
        public T OrderC#<T>(T v) => v;
        """,
        """
        ///
        /// <summary>Leading blank.</summary>
        ///
        public void LeadingBlank#() { }

        /// <summary>Attribute follows.</summary>
        [Obsolete("Old")]
        public void Attributed#() { }

        // Ordinary comment between.
        /// <summary>After an ordinary comment.</summary>
        public void AfterComment#() { }

        /// <summary>Before an ordinary comment.</summary>
        // Ordinary comment after.
        public void BeforeComment#() { }
        """,
        """
        /** <summary>Delimited doc.</summary> */
        public void Delimited#() { }

        /**
         * <summary>Multi-line delimited.</summary>
         * <param name="v">The v.</param>
         */
        public void Delimited2#(int v) { }
        """,
        """
        /// <summary>Broken <b>unclosed</summary>
        public void Broken#() { }

        /// <summary>Unclosed
        public void Unclosed#() { }

        /// <param name="v">Param without a summary.</param>
        public void NoSummary#(int v) { }

        /// <summary>Bad entity &bogus; here.</summary>
        public void Entity#() { }
        """,
        """
        /// <summary>Record.</summary>
        /// <param name="X">The x.</param>
        public record Rec#(int X, string Y);

        /// <summary>Generic type.</summary>
        /// <typeparam name="T">The type.</typeparam>
        public class Gen#<T> { }

        /// <summary>Enum.</summary>
        public enum En#
        {
            /// <summary>First.</summary>
            A,
            B,
        }

        /// <summary>Delegate.</summary>
        /// <param name="x">The x.</param>
        public delegate void Del#(int x);

        /// <summary>Constant.</summary>
        public const int Const# = 1;

        /// <summary>Struct.</summary>
        public struct Struct# { public int Field; }

        /// <summary>Interface.</summary>
        public interface IFace# { int Get(); }
        """,
        """
        public partial class PartDoc#
        {
            /// <summary>Declaration.</summary>
            public partial void Run();
        }
        public partial class PartDoc#
        {
            /// <inheritdoc/>
            public partial void Run() { }
        }
        """,
        """
        public sealed class Explicit# : IDisposable, IComparable<int>
        {
            /// <inheritdoc/>
            void IDisposable.Dispose() { }

            /// <summary>Compare.</summary>
            int IComparable<int>.CompareTo(int other) => 0;
        }
        """,
    ];

    /// <summary>Statements aimed at SST1633 to SST1666.</summary>
    private static readonly string[] Statements =
    [
        """
        // A plain comment.
        var plain# = a;
        a = plain#;
        """,
        """
        /// <summary>A stray documentation comment on a local.</summary>
        var stray# = a + 1;
        a = stray#;
        """,
        """
        /* A block comment. */
        a += xs.Length; // trailing comment
        """,
        """
        ///
        a += 1;
        """,
    ];

    /// <summary>Whole top-level declarations aimed at SST1633 to SST1666.</summary>
    private static readonly string[] Types =
    [
        """
        /// <summary>Extension block documentation.</summary>
        public static class DocumentedExtensions#
        {
            /// <summary>Receiver block.</summary>
            /// <param name="value">The receiver.</param>
            extension(string value)
            {
                /// <summary>Gets the length.</summary>
                public int Len# => value.Length;

                /// <summary>Checks blank.</summary>
                /// <returns>True when blank.</returns>
                public bool IsBlank#() => value.Length == 0;

                public int Undocumented#() => 1;
            }

            extension(int)
            {
                /// <summary>Zero.</summary>
                public static int Zero# => 0;
            }
        }
        """,
        """
        /// <summary>Classic extension.</summary>
        public static class DocumentedClassic#
        {
            /// <summary>Doubles the value.</summary>
            /// <param name="value">The value.</param>
            /// <returns>The double.</returns>
            public static int Twice#(this int value) => value * 2;

            public static int Undocumented#(this int value) => value;
        }
        """,
        """
        ##region Documented region
        /// <summary>Documented in a region.</summary>
        public struct RegionStruct#
        {
            /// <summary>The field.</summary>
            public int Field;
        }
        ##endregion
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements, Types), Set, cancellationToken);
}
