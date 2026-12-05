// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1409ThrowHelperAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the helper-receiver lookup in <see cref="Psh1409ThrowHelperAnalyzer"/>.</summary>
public class Psh1409ThrowHelperAnalyzerCoverageTests
{
    /// <summary>Verifies a helper type declared directly in scope, not through an alias, is used as the receiver.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DirectlyDeclaredHelperTypeIsAcceptedAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System;

                       internal static class ArgumentNullExceptionHelper
                       {
                           public static void ThrowIfNull(object argument, string paramName = null)
                           {
                               if (argument == null)
                               {
                                   throw new ArgumentNullException(paramName);
                               }
                           }
                       }

                       public class C
                       {
                           public void M(string name)
                           {
                               {|PSH1409:if (name is null)
                               {
                                   throw new ArgumentNullException(nameof(name));
                               }|}
                           }
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a namespace that shares a helper alias name is skipped and the framework helper is used.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NamespaceSharingAHelperAliasNameIsSkippedAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System;

                       namespace ArgumentNullExceptionHelper
                       {
                           public class Marker
                           {
                           }
                       }

                       public class C
                       {
                           public void M(string name)
                           {
                               {|PSH1409:if (name is null)
                               {
                                   throw new ArgumentNullException(nameof(name));
                               }|}
                           }
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
