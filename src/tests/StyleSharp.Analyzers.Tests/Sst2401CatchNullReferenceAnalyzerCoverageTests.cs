// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyCatchNullReference = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2401CatchNullReferenceAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers filters and lookalike types in <see cref="Sst2401CatchNullReferenceAnalyzer"/>.</summary>
public class Sst2401CatchNullReferenceAnalyzerCoverageTests
{
    /// <summary>Verifies filters that never name the framework type, and a lookalike type, are left alone.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task FiltersWithoutTheFrameworkTypeAreCleanAsync()
    {
        const string Source = """
            namespace Foo
            {
                public class NullReferenceException : System.Exception
                {
                }
            }

            namespace Mine.System
            {
                public class NullReferenceException : global::System.Exception
                {
                }
            }

            public class C<TException>
                where TException : global::System.Exception
            {
                public void M()
                {
                    try
                    {
                    }
                    catch (TException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.Exception e) when (e is Foo.NullReferenceException)
                    {
                    }
                    catch (Foo.NullReferenceException)
                    {
                    }
                    catch (Mine.System.NullReferenceException)
                    {
                    }
                    catch (global::System.Exception e) when (e.Message.Length > 0)
                    {
                    }
                    catch
                    {
                    }
                }
            }
            """;
        var test = new VerifyCatchNullReference.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies an aliased exception type and a non-type constant named NullReferenceException in a filter are ignored.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task AliasedTypeAndNonTypeFilterSymbolAreCleanAsync()
    {
        const string Source = """
            namespace Aliased
            {
                using NullReferenceException = global::System.InvalidOperationException;

                public class AliasedCatch
                {
                    public void M()
                    {
                        try
                        {
                        }
                        catch (NullReferenceException)
                        {
                        }
                    }
                }
            }

            public class ConstantFilterCatch
            {
                private const int NullReferenceException = 1;

                public void M(int value)
                {
                    try
                    {
                    }
                    catch (global::System.Exception) when (value == NullReferenceException)
                    {
                    }
                }
            }
            """;
        var test = new VerifyCatchNullReference.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
