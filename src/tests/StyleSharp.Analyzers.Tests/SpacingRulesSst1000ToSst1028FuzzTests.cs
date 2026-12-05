// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the spacing analyzer and code fix from SST1000 to SST1028 with generated programs.</summary>
public class SpacingRulesSst1000ToSst1028FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [typeof(SpacingAnalyzer)],
        [typeof(SpacingCodeFixProvider)]);

    /// <summary>Class members aimed at SST1000 to SST1028.</summary>
    private static readonly string[] ClassMembers =
    [
        "public int Keywords#(int x){if(x>0){return x;}else{return -x;}}",
        "public int Loop#(int[] xs){var total=0;foreach(var x in xs){total+=x;}for(var i=0;i<xs.Length;i++){total+=i;}while(total>100){total-=1;}return total;}",
        "public int Switch#(int x){switch(x){case 1:return 1;default:return 0;}}",
        "public int Using#(){using(var s=new MemoryStream()){return(int)s.Length;}}",
        "public int Lock#(){lock(this){return 1;}}",
        "public int Catch#(){try{return 1;}catch(Exception){return 2;}finally{Console.WriteLine();}}",
        "public int  DoubleSpace#( int  x ,int y )  =>  x+y;",
        "public int Commas#(int x,int y,int z)=>x+y+z;",
        "public int SpaceBeforeComma#(int x , int y) => x + y;",
        "public int Semicolon#(int x) { var y = x ; return y ; }",
        "public int NoSpaceAfterSemicolon#() { for (var i = 0;i < 3;i++) { } return 0; }",
        "public int Call#(int x) => Math.Max (x, 1);",
        "public int CallInside#(int x) => Math.Max( x, 1 );",
        "public int Cast#(object o) => (int) o;",
        "public int CastSpaced#(object o) => ( int )o;",
        "public int Index#(int[] xs) => xs [0];",
        "public int IndexSpaced#(int[] xs) => xs[ 0 ];",
        "public int[] ArrayType#() => new int [3];",
        "public int[] ArrayInit#() => new int[] {1,2,3};",
        "public List <int> GenericSpaced#() => new List <int> ();",
        "public List<int> GenericInside#() => new List< int >();",
        "public int Unary#(int x) => - x + + x + ~ x;",
        "public bool Not#(bool x) => ! x;",
        "public int Increment#(int x) { x ++; -- x; return x; }",
        "public int Binary#(int x) => x+1-2*3/4;",
        "public bool Compare#(int x) => x>1&&x<5||x==3;",
        "public int Ternary#(bool x) => x?1:2;",
        "public int TernarySpaced#(bool x) => x ? 1 :2;",
        "public string? NullCoalesce#(string? x) => x??\"d\";",
        "public int? NullConditional#(string? x) => x ?.Length;",
        "public int MemberAccess#(string x) => x . Length;",
        "public int Lambda#(int x) { Func<int,int> f = y=>y+1; return f(x); }",
        "public int LambdaParens#(int x) { Func<int,int> f = (y)=>y+1; return f(x); }",
        "public int Arrow#(int x)=>x;",
        "public int Attribute#([System.Diagnostics.CodeAnalysis.NotNull]int x) => x;",
        "[Obsolete ]public int Bracket#() => 0;",
        "[ Obsolete ] public int BracketInside#() => 0;",
        "public int Tuple#() { var t = ( 1,2 ); return t.Item1; }",
        "public (int,int) TupleType#() => (1,2);",
        "public int Nullable#(int ? x) => x ?? 0;",
        "public string Pointer#(string? x) => x!;",
        "public int Generics#<T> (T x) where T:class => 1;",
        "public int Where#<T>(T x) where T : class,new() => 1;",
        "public int Colon#(int x) { label: x++; goto label; }",
        "public void Inherits#() { }",
        "public class Derived# :object { }",
        "public class Derived2#:object { }",
        "public class Derived3# : IDisposable,IComparable { public void Dispose() { } public int CompareTo(object? o) => 0; }",
        "public class Ctor# { public Ctor# () : base () { } }",
        "public class Ctor2# { public Ctor2#(int x) :this() { } public Ctor2#() { } }",
        "public event EventHandler? Changed#  ;",
        "public int Prop# { get;set; }",
        "public int Prop2# {get; set;}",
        "public int Prop3# { get => 1 ;}",
        "public int Prop4#{get;set;}",
        "public int Init#{get;init;}",
        "public int Operator#(int x) { return x<<1>>1; }",
        "public bool Generic#<T>(T a, T b) where T : IEquatable<T> => a.Equals( b );",
        "public int Await#() { var t = Task.FromResult(1); return t.Result; }",
        "public async Task<int> AwaitSpaced#() { return await  Task.FromResult(1); }",
        "public async Task<int> AwaitNone#() { return await(Task.FromResult(1)); }",
        "public int New#() { var l = new List<int>{1}; return l.Count; }",
        "public int NewParens#() { var o = new object( ); return o.GetHashCode(); }",
        "public int Typeof#() => typeof( int ).Name.Length;",
        "public int Sizeof#() => sizeof (int);",
        "public int Default#() => default (int);",
        "public int Nameof#() => nameof (Nameof#).Length;",
        "public int Checked#(int x) => checked (x + 1);",
        "public string Interpolated#(int x) => $\"{ x }\";",
        "public string InterpolatedFormat#(int x) => $\"{x :D3}\";",
        "public int Range#(int[] xs) => xs[1 ..].Length;",
        "public int Index2#(int[] xs) => xs[^ 1];",
        "public int Comment#(int x) {// comment\n return x; }",
        "public int Block#(int x) {/* a */return x;/* b */}",
        """
        public int Tabs#(int x)
        {
        	var y = x;
        	return y;
        }
        """,
        """
        public int TrailingWhitespace#(int x)
        {
            return x;
        }
        """,
        """
        public int MultiLine#(int x,
                              int y)
        {
            return x
                + y;
        }
        """,
        """
        public int Chain#(string x)
        {
            return x
                .Trim()
                .Length;
        }
        """,
        """
        public int Initializer#()
        {
            var l = new List<int> { 1 ,2 , 3 };
            var d = new Dictionary<int,int> { [1]=2 };
            return l.Count + d.Count;
        }
        """,
        """
        public int Positional#()
        {
            var (a,b) = (1,2);
            return a+b;
        }
        """,
        """
        public int Patterns#(object o)
        {
            if (o is int n&&n>0) return n;
            if (o is string{Length:>0}) return 1;
            return o switch{int i=>i,_=>0};
        }
        """,
        """
        public int LocalFunction#(int x)
        {
            int Local(int y)=>y+1;
            return Local(x);
        }
        """,
        "public static int operator +(% a,% b)=>0;",
        "public static implicit operator long(% value)=>0;",
        "public int Modulo#(int x) => x %% 3 + x%%2;",
    ];

    /// <summary>Statements aimed at SST1000 to SST1028.</summary>
    private static readonly string[] Statements =
    [
        "if(a>0){a++;}else{a--;}",
        "if (a>0)a++;",
        "for(var i#=0;i#<xs.Length;i#++){a+=xs[i#];}",
        "foreach(var x# in xs){a+=x#;}",
        "while(a>100){a-=1;}",
        "do{a++;}while(a<5);",
        "switch(a){case 1:a=2;break;default:a=0;break;}",
        "try{a+=s.Length;}catch(Exception){a=0;}finally{a++;}",
        "using(var stream# = new MemoryStream()){a+=(int)stream#.Length;}",
        "lock(xs){a++;}",
        "a = a+1 ;",
        "a=a+1;",
        "a  =  a  +  1;",
        "a = Math.Max (a, 1);",
        "a = Math.Max( a, 1 );",
        "a = Math.Max(a,1);",
        "a = Math.Max(a , 1);",
        "a = (int) (a + 1);",
        "a = ( int )a;",
        "a = xs [0];",
        "a = xs[ 0 ];",
        "var arr# = new int [3];",
        "var arr# = new int[] {1,2,3};",
        "var list# = new List <int> ();",
        "var list# = new List< int >();",
        "a = - a + + a;",
        "var flag# = ! (a > 1);",
        "a ++;",
        "-- a;",
        "a = a>1?1:2;",
        "a = a>1 ? 1 :2;",
        "var text# = s??\"d\";",
        "var length# = s ?.Length;",
        "a += s . Length;",
        "Func<int,int> f# = y=>y+1;",
        "Func<int,int> f# = ( y )=>y+1;",
        "var tuple# = ( 1,2 );",
        "var tuple# = (1 , 2);",
        "int ? nullable# = a;",
        "var type# = typeof( int );",
        "var size# = sizeof (int);",
        "var def# = default (int);",
        "var name# = nameof (a);",
        "var text# = $\"{ a }\";",
        "var text# = $\"{a :D3}\";",
        "var slice# = xs[1 ..];",
        "var last# = xs[^ 1];",
        "// comment\na++;",
        "/* a */a++;/* b */",
        "a++;// trailing",
        "a++ ;",
        "a++;;",
        "for(var i# = 0;i# < 3;i#++){a++;}",
        "for (var i# = 0 ; i# < 3 ; i#++) { a++; }",
        "var list# = new List<int>{ 1 ,2 , 3 };",
        "var dict# = new Dictionary<int,int> { [1]=2 };",
        "var (first#,second#) = (1,2);\na = first#+second#;",
        "if (s is string{Length:>0}) a++;",
        "var result# = a switch{1=>1,_=>0};",
        "int Local#(int y)=>y+1;\na = Local#(a);",
        "label#: a++;\nif (a < 3) goto label#;",
        "var obj# = new object( );",
        "var text# = string.Join( \",\" ,xs);",
        "var query# = from x# in xs where x#>1 select x#;\na += query#.Count();",
        """
        a = a
            + 1;
        """,
        """
        a = a +
            1;
        """,
        "\ta++;",
        "a++;   ",
        """
        var multi# = new[]
        {
            1,
            2 ,
            3
        };
        a += multi#.Length;
        """,
        """
        var chained# = s
            .Trim()
            .Length;
        a += chained#;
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
