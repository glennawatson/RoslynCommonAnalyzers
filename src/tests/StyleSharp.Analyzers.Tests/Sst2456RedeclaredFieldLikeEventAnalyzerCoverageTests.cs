// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyRedeclared = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2456RedeclaredFieldLikeEventAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2456 hidden-member search.</summary>
public class Sst2456RedeclaredFieldLikeEventAnalyzerCoverageTests
{
    /// <summary>Checks a new event that hides a non-event base member is not reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NewEventHidingNonEventMemberIsCleanAsync() =>
        VerifyRedeclared.VerifyAnalyzerAsync("""
            using System;

            public class Base
            {
                public void Changed()
                {
                }
            }

            public class Derived : Base
            {
                public new event EventHandler Changed;

                public void Raise() => Changed?.Invoke(this, EventArgs.Empty);
            }
            """);
}
