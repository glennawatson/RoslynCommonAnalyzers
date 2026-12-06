// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyGeneralException = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2409ThrowsGeneralExceptionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers lookalike exception types in <see cref="Sst2409ThrowsGeneralExceptionAnalyzer"/>.</summary>
public class Sst2409ThrowsGeneralExceptionAnalyzerCoverageTests
{
    /// <summary>Verifies exception types that only share a name with a reserved framework type are not reported.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task LookalikeExceptionTypesAreCleanAsync()
    {
        const string Source = """
            using Exception = Other.CustomFailure;

            namespace Foo
            {
                public class ApplicationException : System.Exception
                {
                }
            }

            namespace System.Foo
            {
                public class SystemException : System.Exception
                {
                }
            }

            namespace Mine.System
            {
                public class NullReferenceException : global::System.Exception
                {
                }
            }

            namespace Other
            {
                public class CustomFailure : System.Exception
                {
                }
            }

            public class C
            {
                public void M(int value)
                {
                    if (value == 0)
                    {
                        throw new Foo.ApplicationException();
                    }

                    if (value == 1)
                    {
                        throw new System.Foo.SystemException();
                    }

                    if (value == 2)
                    {
                        throw new Mine.System.NullReferenceException();
                    }

                    throw new Exception();
                }
            }
            """;
        var test = new VerifyGeneralException.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
