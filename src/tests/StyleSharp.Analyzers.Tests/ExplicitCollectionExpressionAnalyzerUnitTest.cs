// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;

using VerifyExplicitCollection = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.Sst2101ExplicitCollectionExpressionAnalyzer,
    StyleSharp.Analyzers.CollectionExpressionCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Unit tests for SST2101 (use an explicit collection expression).</summary>
public class ExplicitCollectionExpressionAnalyzerUnitTest
{
    /// <summary>Verifies an explicit array initializer is replaced with a collection expression.</summary>
    /// <param name="style">The configured spacing style.</param>
    /// <param name="replacement">The expected collection expression.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    [Arguments("none", "[1, 2, 3]")]
    [Arguments("space", "[ 1, 2, 3 ]")]
    public async Task ExplicitArrayIsFixedAsync(string style, string replacement)
    {
        const string Source = """
                              public class C
                              {
                                  public int[] Values = {|SST2101:new[] { 1, 2, 3 }|};
                              }
                              """;
        var fixedSource = $$"""
                                   public class C
                                   {
                                       public int[] Values = {{replacement}};
                                   }
                                   """;
        var test = new VerifyExplicitCollection.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = fixedSource };
        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", $"root = true\n[*]\nstylesharp.collection_expression_spacing = {style}\n"));

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies an argument whose written type picks the overload is left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// A collection expression has no type of its own and takes one from the parameter, so dropping the
    /// written type here selects the other overload — code that still compiles and quietly does something
    /// else.
    /// </remarks>
    [Test]
    public async Task ArgumentThatPicksAnOverloadIsCleanAsync()
    {
        const string Source = """
                              public class C
                              {
                                  public void Take(object[] values)
                                  {
                                  }

                                  public void Take(string[] values)
                                  {
                                  }

                                  public void Call() => Take(new object[] { "a", "b" });
                              }
                              """;
        var test = new VerifyExplicitCollection.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = Source };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies an argument with only one candidate is still reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task ArgumentWithOneCandidateIsFixedAsync()
    {
        const string Source = """
                              public class C
                              {
                                  public void Take(int[] values)
                                  {
                                  }

                                  public void Call() => Take({|SST2101:new[] { 1, 2 }|});
                              }
                              """;
        const string FixedSource = """
                                   public class C
                                   {
                                       public void Take(int[] values)
                                       {
                                       }

                                       public void Call() => Take([1, 2]);
                                   }
                                   """;
        var test = new VerifyExplicitCollection.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies an initializer that opens on its own line keeps its braces out of the brackets.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>The indentation ahead of the brace is trivia the initializer carries, not part of the elements.</remarks>
    [Test]
    public async Task InitializerOpeningOnItsOwnLineIsFixedAsync()
    {
        const string Source = """
                              public class C
                              {
                                  public int[] Values = {|SST2101:new[]
                                  {
                                      1,
                                      2
                                  }|};
                              }
                              """;
        const string FixedSource = """
                                   public class C
                                   {
                                       public int[] Values = [
                                           1,
                                           2
                                       ];
                                   }
                                   """;
        var test = new VerifyExplicitCollection.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies an argument a generic call infers its type argument from is left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// A collection expression takes its type from the target, so replacing the creation leaves inference
    /// with nothing to work from and the call stops compiling with CS0411 or CS0311.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ArgumentSupplyingAnInferredTypeArgumentIsCleanAsync() =>
        VerifyExplicitCollection.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public static class Infer
            {
                public static void Single<T>(T value)
                {
                }

                public static void Sequence<T>(IEnumerable<T> values)
                {
                }

                public static void Pair<T>(T first, T second)
                {
                }
            }

            public class C
            {
                public void M()
                {
                    Infer.Single(new byte[] { 1, 2, 3 });
                    Infer.Sequence(new byte[] { 1, 2, 3 });
                    Infer.Pair(new byte[] { 1, 2, 3 }, new byte[] { 4, 5, 6 });
                }
            }
            """);

    /// <summary>Leaves collection creation alone when an implicitly typed lambda needs it for inference.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InferredLambdaReturnTypeIsPreservedAsync() =>
        VerifyExplicitCollection.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;
            using System.Linq;

            public class C
            {
                public void M(string[] values)
                {
                    _ = values.Select(value => new List<string> { value });
                    _ = values.Select(value => { return new List<string> { value }; });
                }
            }
            """);

    /// <summary>Verifies an argument whose parameter type is concrete is still reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ArgumentWithAConcreteParameterTypeIsStillReportedAsync() =>
        VerifyExplicitCollection.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public static class Concrete
            {
                public static void Take(byte[] values)
                {
                }

                public static void TakeList(List<int> values)
                {
                }
            }

            public class C
            {
                public void M()
                {
                    Concrete.Take({|SST2101:new byte[] { 1, 2, 3 }|});
                    Concrete.TakeList({|SST2101:new List<int> { 1, 2, 3 }|});
                }
            }
            """);

    /// <summary>Verifies a type parameter the receiver already fixed does not block the report.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TypeParameterFixedByTheReceiverIsStillReportedAsync() =>
        VerifyExplicitCollection.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public void M(List<byte[]> sink)
                {
                    sink.Add({|SST2101:new byte[] { 1, 2, 3 }|});
                }
            }
            """);

    /// <summary>Verifies dictionary-style and var initializers are not reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AmbiguousInitializersAreCleanAsync() =>
        VerifyExplicitCollection.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public void M()
                {
                    var values = new[] { 1, 2, 3 };
                    Dictionary<int, string> map = new Dictionary<int, string> { { 1, "one" } };
                }
            }
            """);
}
