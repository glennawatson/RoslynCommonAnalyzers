// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;

using VerifyEnumSwitchCoverage = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.EnumSwitchCoverageAnalyzer,
    StyleSharp.Analyzers.EnumSwitchCoverageCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Unit tests for enum switch coverage rules (SST2205/SST2206).</summary>
public class EnumSwitchCoverageAnalyzerUnitTest
{
    /// <summary>Verifies a switch carrying a region is reported but gains no section.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// The section is appended before the closing brace, which is where the <c>#endregion</c> closing a
    /// region over the last case sits — so the new section would land inside it.
    /// </remarks>
    [Test]
    public async Task SwitchCarryingADirectiveGainsNoSectionAsync()
    {
        const string Source = """
            public enum Level
            {
                Low,
                High
            }

            public sealed class C
            {
                public int M(Level level)
                {
                    {|SST2205:switch|} (level)
                    {
            #region Known
                        case Level.Low:
                            return 0;
            #endregion
                    }

                    return -1;
                }
            }
            """;
        await VerifyEnumSwitchCoverage.VerifyCodeFixAsync(Source, Source);
    }

    /// <summary>Verifies a switch statement missing an enum case is fixed.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task MissingSwitchStatementCaseIsFixedAsync()
    {
        const string Source = """
                              public enum Color
                              {
                                  Red,
                                  Blue
                              }

                              public sealed class C
                              {
                                  public void M(Color color)
                                  {
                                      {|SST2205:switch|} (color)
                                      {
                                          case Color.Red:
                                              break;
                                      }
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public enum Color
                                   {
                                       Red,
                                       Blue
                                   }

                                   public sealed class C
                                   {
                                       public void M(Color color)
                                       {
                                           switch (color)
                                           {
                                               case Color.Red:
                                                   break;
                                               case Color.Blue:
                                                   break;
                                           }
                                       }
                                   }
                                   """;
        var test = new VerifyEnumSwitchCoverage.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a switch expression missing an enum arm is fixed.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task MissingSwitchExpressionArmIsFixedAsync()
    {
        const string Source = """
                              public enum Color
                              {
                                  Red,
                                  Blue
                              }

                              public sealed class C
                              {
                                  public int M(Color color) => color {|SST2206:switch|}
                                  {
                                      Color.Red => 1
                                  };
                              }
                              """;
        const string FixedSource = """
                                   public enum Color
                                   {
                                       Red,
                                       Blue
                                   }

                                   public sealed class C
                                   {
                                       public int M(Color color) => color switch
                                       {
                                           Color.Red => 1,
                                           Color.Blue => throw new global::System.NotImplementedException()
                                       };
                                   }
                                   """;
        var test = new VerifyEnumSwitchCoverage.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a case label that casts a number to the enum counts as covering the value it has.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task CastLabelCoversTheValueItNamesAsync()
    {
        const string Source = """
                              public enum Color
                              {
                                  Red,
                                  Blue
                              }

                              public sealed class C
                              {
                                  public int M(Color color)
                                  {
                                      {|SST2205:switch|} (color)
                                      {
                                          case (Color)0:
                                              return 1;
                                      }

                                      return 0;
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public enum Color
                                   {
                                       Red,
                                       Blue
                                   }

                                   public sealed class C
                                   {
                                       public int M(Color color)
                                       {
                                           switch (color)
                                           {
                                               case (Color)0:
                                                   return 1;
                                               case Color.Blue:
                                                   break;
                                           }

                                           return 0;
                                       }
                                   }
                                   """;
        var test = new VerifyEnumSwitchCoverage.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a switch expression whose arms name every value through an <c>or</c> pattern is clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task OrPatternArmsCoverEveryValueAsync()
    {
        const string Source = """
                              public enum Color
                              {
                                  Red,
                                  Green,
                                  Blue
                              }

                              public sealed class C
                              {
                                  public string M(Color color) => color switch
                                  {
                                      Color.Red or Color.Green => "a",
                                      (Color.Blue) => "b"
                                  };
                              }
                              """;
        var test = new VerifyEnumSwitchCoverage.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a value named only under a guard gains a catch-all rather than a second label.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task ValueNamedOnlyUnderAGuardGainsACatchAllAsync()
    {
        const string Source = """
                              public enum Color
                              {
                                  Red,
                                  Blue
                              }

                              public sealed class C
                              {
                                  public int M(Color color, bool ready)
                                  {
                                      {|SST2205:switch|} (color)
                                      {
                                          case Color.Red when ready:
                                              return 1;
                                          case Color.Blue:
                                              return 2;
                                      }

                                      return 0;
                                  }
                              }
                              """;
        const string FixedSource = """
                                   public enum Color
                                   {
                                       Red,
                                       Blue
                                   }

                                   public sealed class C
                                   {
                                       public int M(Color color, bool ready)
                                       {
                                           switch (color)
                                           {
                                               case Color.Red when ready:
                                                   return 1;
                                               case Color.Blue:
                                                   return 2;
                                               default:
                                                   break;
                                           }

                                           return 0;
                                       }
                                   }
                                   """;
        var test = new VerifyEnumSwitchCoverage.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source, FixedCode = FixedSource };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies switches with a catch-all case are not reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task CatchAllSwitchesAreCleanAsync()
    {
        const string Source = """
                              public enum Color
                              {
                                  Red,
                                  Blue
                              }

                              public sealed class C
                              {
                                  public void Statement(Color color)
                                  {
                                      switch (color)
                                      {
                                          case Color.Red:
                                              break;
                                          default:
                                              break;
                                      }
                                  }

                                  public int Expression(Color color) => color switch
                                  {
                                      Color.Red => 1,
                                      _ => 2
                                  };
                              }
                              """;
        var test = new VerifyEnumSwitchCoverage.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net80, TestCode = Source };

        await test.RunAsync(CancellationToken.None);
    }
}
