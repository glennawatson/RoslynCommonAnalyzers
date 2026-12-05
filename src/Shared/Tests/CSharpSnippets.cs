// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace RoslynCommon.Analyzers.Tests;

/// <summary>The C# snippets <see cref="CSharpProgramGen"/> assembles programs from.</summary>
/// <remarks>
/// Each snippet compiles on its own wherever its table says it may appear. A <c>#</c> is replaced with a number
/// unique within the program, so a snippet that declares a name must refer to it through the same <c>#</c>.
/// A <c>%</c> is replaced with the name of the containing type. A type uses each snippet at most once, so a
/// snippet that can only appear once per type, such as a constructor or an override, is safe.
/// Statements read only the method parameters <c>a</c> (<c>int</c>), <c>s</c> (<c>string</c>) and
/// <c>xs</c> (<c>int[]</c>), and always leave <c>a</c> assigned.
/// </remarks>
internal static class CSharpSnippets
{
    /// <summary>Gets the statements that compile in both synchronous and async methods.</summary>
    internal static string[] Statements { get; } =
    [
        """
        var total# = a + 1;
        a = total#;
        """,
        """
        if (a > 3)
        {
            a++;
        }
        else
        {
            a--;
        }
        """,
        """
        for (var i# = 0; i# < xs.Length; i#++)
        {
            a += xs[i#];
        }
        """,
        """
        var j# = 0;
        while (j# < a)
        {
            a -= 1;
            j#++;
        }
        """,
        """
        var first# = 0;
        while (first# < a)
        {
            var count# = Math.Min(a - first#, 7);
            first# += count#;
        }
        """,
        """
        var step# = 0;
        while (step# < xs.Length)
        {
            a += xs[step#];
            step# += 2;
        }
        """,
        """
        foreach (var x# in xs)
        {
            if (x# == a)
            {
                break;
            }
        }
        """,
        """
        using (var stream# = new MemoryStream())
        {
            a += (int)stream#.Length;
        }
        """,
        """
        using var writer# = new StringWriter();
        writer#.Write(s);
        """,
        "s = s.ToUpper() + s.Substring(0, 0);",
        """
        if (s == null)
        {
            throw new ArgumentNullException(nameof(s));
        }
        """,
        """
        var list# = new List<int>();
        list#.Add(a);
        a += list#.Count();
        """,
        """
        var query# = xs.Where(x => x > a).Select(x => x * 2).ToList();
        a += query#.Count;
        """,
        """
        try
        {
            a = checked(a + 1);
        }
        catch (OverflowException)
        {
            a = 0;
        }
        """,
        """
        switch (a)
        {
            case 1:
                a = 2;
                break;
            default:
                break;
        }
        """,
        """
        var builder# = new StringBuilder();
        builder#.Append(s).Append(a);
        s = builder#.ToString();
        """,
        """
        Func<int, int> add# = x => x + a;
        a = add#(a);
        """,
        """
        object boxed# = a;
        if (boxed# is int unboxed#)
        {
            a = unboxed#;
        }
        """,
        """
        var lookup# = new Dictionary<string, int>();
        if (lookup#.ContainsKey(s))
        {
            a = lookup#[s];
        }
        """,
        """
        lock (xs)
        {
            a++;
        }
        """,
        """s = string.Format("{0}", a);""",
        """
        var text# = s + a.ToString();
        if (text#.Length == 0)
        {
            a = 0;
        }
        """,
        """
        var buffer# = new int[4];
        a += buffer#.Length;
        """,
        "a = a == 5 ? 1 : a;",
        """
        var asObject# = xs as object;
        if (asObject# != null)
        {
            a++;
        }
        """,
        """
        int Offset#(int y) => y + 1;
        a = Offset#(a);
        """,
        """
        if (s.StartsWith("x") && s.EndsWith("y"))
        {
            a += s.IndexOf("z");
        }
        """,
        """
        if (a > 0)
        {
            var nested# = a * 2;
            a = nested#;
        }
        """,
        """s = $"{s}:{a}";""",
        """
        var label# = a switch
        {
            0 => "zero",
            < 0 => "negative",
            _ => "positive",
        };
        s += label#;
        """,
        """
        var (left#, right#) = (a, 1);
        a = left# + right#;
        """,
        """
        if (s is not null && s.Length > 0)
        {
            a += s[0];
        }
        """,
        """
        int[] values# = [1, 2, 3];
        a += values#[^1];
        """,
        "a += xs.Length > 1 ? xs[1..].Length : 0;",
        """
        var k# = 0;
        do
        {
            k#++;
        }
        while (k# < 3);
        a += k#;
        """,
        """
        if (int.TryParse(s, out var parsed#))
        {
            a = parsed#;
        }
        """,
        """
        var cache# = new Dictionary<int, string>();
        if (cache#.TryGetValue(a, out var hit#))
        {
            s = hit#;
        }
        """,
        """
        if (xs.Count() > 0 && xs.Any())
        {
            a += xs.First();
        }
        """,
        """
        if (s.ToLower() == "x")
        {
            a++;
        }
        """,
        """
        if (string.IsNullOrEmpty(s))
        {
            s = string.Empty;
        }
        """,
        "s = s ?? throw new ArgumentNullException(nameof(s));",
        "a += (int)Math.Pow(a, 2);",
        """
        var now# = DateTime.Now;
        a += now#.Second;
        """,
        """
        var random# = new Random();
        a += random#.Next(10);
        """,
        """
        try
        {
            a = int.Parse(s);
        }
        catch (Exception)
        {
            throw;
        }
        """,
        """
        const int Scale# = 3;
        a *= Scale#;
        """,
        """
        var range# = Enumerable.Range(0, 4).Select(index => index * a).Sum();
        a += range#;
        """,
        """
        var joined# = string.Concat(s, a.ToString(), "x");
        s = joined#;
        """,
        """
        var copy# = new List<int>(xs);
        copy#.Sort();
        a += copy#.Count;
        """,
        """
        foreach (var pair# in new Dictionary<string, int> { ["a"] = 1 })
        {
            a += pair#.Value;
        }
        """,
        """
        if (a.Equals(5) || a.GetHashCode() == 0)
        {
            s = a.ToString();
        }
        """,
        """
        var chars# = s.ToCharArray();
        Array.Reverse(chars#);
        s = new string(chars#);
        """,
    ];

    /// <summary>Gets the statements that only compile inside an async method.</summary>
    internal static string[] AsyncStatements { get; } =
    [
        "await Task.Yield();",
        """
        await using var stream# = new MemoryStream();
        a += (int)stream#.Length;
        """,
        """
        var delay# = Task.Delay(1, cancellationToken);
        await delay#.ConfigureAwait(false);
        """,
        """
        var results# = await Task.WhenAll(Task.FromResult(a), Task.FromResult(1)).ConfigureAwait(false);
        a += results#.Length;
        """,
    ];

    /// <summary>Gets the statements that only compile outside an async method.</summary>
    internal static string[] SynchronousStatements { get; } =
    [
        """
        Span<byte> scratch# = stackalloc byte[16];
        a += scratch#.Length;
        """,
    ];

    /// <summary>Gets the members valid in a class.</summary>
    internal static string[] ClassMembers { get; } =
    [
        """
        private int _count#;

        public int Count# { get => _count#; set => _count# = value; }
        """,
        "public string Name# { get; set; } = string.Empty;",
        """
        private readonly int[] _values# = new int[] { 1, 2, 3 };

        public int Length# => _values#.Length;
        """,
        "public const int Limit# = 8;",
        """
        /// <summary>Adds one.</summary>
        /// <param name="value">The input.</param>
        /// <returns>The result.</returns>
        public int Next#(int value) => value + 1;
        """,
        """
        private readonly object _gate# = new object();

        public void Touch#()
        {
            lock (_gate#)
            {
                Console.WriteLine(1);
            }
        }
        """,
        """
        public string Describe#(string text, int count)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            return string.Format("{0}:{1}", text.ToUpper(), count);
        }
        """,
        """
        public event EventHandler? Changed#;

        public void Raise#() => Changed#?.Invoke(this, EventArgs.Empty);
        """,
        "public %()\n{\n}",
        "public override string ToString() => \"%\";",
        """
        public override bool Equals(object? obj) => ReferenceEquals(this, obj);

        public override int GetHashCode() => 0;
        """,
        "public int this[int index] => index;",
        "public int Id# { get; init; }",
        "public required string Key# { get; init; }",
        "public T Echo#<T>(T value) => value;",
        """
        [Obsolete("Use another member.")]
        public int Old#() => 1;
        """,
        """
        public async Task Wait#Async(CancellationToken cancellationToken)
        {
            await Task.Delay(1, cancellationToken).ConfigureAwait(false);
        }
        """,
        """
        public bool TryGet#(string key, out int value)
        {
            value = key.Length;
            return value > 0;
        }
        """,
        """
        private static readonly Dictionary<string, int> _map# = new Dictionary<string, int>();

        public static int Find#(string key) => _map#.ContainsKey(key) ? _map#[key] : -1;
        """,
        """
        public IEnumerable<int> Items#()
        {
            yield return 1;
            yield return 2;
        }
        """,
        """
        private string? _title#;

        public string Title#
        {
            get
            {
                return _title# ?? string.Empty;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                _title# = value;
            }
        }
        """,
    ];

    /// <summary>Gets the members valid only in an unsealed class.</summary>
    internal static string[] OpenClassMembers { get; } =
    [
        .. ClassMembers,
        "public virtual int Weight# => 1;",
        """
        protected virtual void OnChanged#(string name)
        {
            Console.WriteLine(name);
        }
        """,
    ];

    /// <summary>Gets the members valid in a static class.</summary>
    internal static string[] StaticClassMembers { get; } =
    [
        """
        private static int _count#;

        public static int Count# { get => _count#; set => _count# = value; }
        """,
        """
        private static readonly float[] Table# = new float[] { 0F, 1F };

        public static ReadOnlySpan<float> Values# => Table#;
        """,
        """
        public const int Limit# = 8;

        public static int Size# => Limit#;
        """,
        """
        public static int Next#(int value)
        {
            return value + 1;
        }
        """,
        "public static string Join#(string left, string right) => left + right;",
        "static %()\n{\n}",
        "public static int Twice#(this int value) => value * 2;",
        """
        public static bool IsBlank#(this string? text)
        {
            return string.IsNullOrWhiteSpace(text);
        }
        """,
        """
        private static readonly object Gate# = new object();

        public static void Locked#()
        {
            lock (Gate#)
            {
                Console.WriteLine(2);
            }
        }
        """,
    ];

    /// <summary>Gets the members valid in a record with a <c>Value</c> and <c>Name</c> primary constructor.</summary>
    internal static string[] RecordMembers { get; } =
    [
        "public int Doubled# => Value * 2;",
        "public string Upper# => Name.ToUpper();",
        "public % With#(int value) => this with { Value = value };",
        "public const int Limit# = 8;",
    ];

    /// <summary>Gets the members valid in an interface.</summary>
    internal static string[] InterfaceMembers { get; } =
    [
        "int Value# { get; }",
        "void Run#();",
        "Task<int> Run#Async(CancellationToken cancellationToken);",
        "event EventHandler? Changed#;",
        "string Describe#(string text) => text;",
    ];

    /// <summary>Gets the members valid in an abstract class.</summary>
    internal static string[] AbstractClassMembers { get; } =
    [
        .. ClassMembers,
        "public abstract int Size# { get; }",
        "protected abstract void Apply#(int value);",
    ];

    /// <summary>Gets the members a readonly struct always has: a value and the constructor that sets it.</summary>
    internal static string[] ReadonlyStructRequiredMembers { get; } =
    [
        """
        public readonly int Value;

        public %(int value)
        {
            Value = value;
        }
        """,
    ];

    /// <summary>Gets the members valid in a readonly struct, which may read its <c>Value</c>.</summary>
    internal static string[] ReadonlyStructMembers { get; } =
    [
        "public int Twice# => Value * 2;",
        "public readonly string Label# = \"%\";\n\npublic %(int value, string label)\n{\n    Value = value;\n    Label# = label;\n}",
        "public override string ToString() => \"%\";",
        "public bool IsZero#() => Value == 0;",
    ];

    /// <summary>Gets the members of an enum, each with its trailing comma.</summary>
    internal static string[] EnumMembers { get; } =
    [
        "None#,",
        "First# = 1,",
        "/// <summary>A documented value.</summary>\nDocumented#,",
        "lower#,",
    ];

    /// <summary>Gets the members every disposable class must have, alongside its other members.</summary>
    internal static string[] DisposableRequiredMembers { get; } =
    [
        """
        private readonly MemoryStream _stream = new MemoryStream();

        public void Dispose()
        {
            _stream.Dispose();
        }
        """,
    ];

    /// <summary>Gets the members valid in a struct; none has an initializer, which would need an explicit constructor.</summary>
    internal static string[] StructMembers { get; } =
    [
        "public int Value#;",
        """
        public int Count# { readonly get; private set; }

        public void Increment#() => Count#++;
        """,
        """
        public int Total#;

        public readonly int Peek#() => Total# + 1;
        """,
    ];
}
