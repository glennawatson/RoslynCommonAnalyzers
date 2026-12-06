// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyPrivateSetter = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2332PrivateSetterOnlyWrittenDuringConstructionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2332 write search ignoring same-named members of other types.</summary>
public class Sst2332PrivateSetterOnlyWrittenDuringConstructionAnalyzerCoverageTests
{
    /// <summary>Checks a write to a same-named property on another type does not keep the private setter.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SameNamedPropertyOnAnotherTypeIsIgnoredAsync() =>
        VerifyPrivateSetter.VerifyAnalyzerAsync("""
            public class Other
            {
                public int Value { get; set; }
            }

            public class C
            {
                public C(int value)
                {
                    Value = value;
                }

                public int {|SST2332:Value|} { get; private set; }

                public void Touch(Other other)
                {
                    other.Value = 3;
                }
            }

            public class ReassignedInCollectionInitializer
            {
                public ReassignedInCollectionInitializer(int value)
                {
                    Value = value;
                }

                public int Value { get; private set; }

                public int[] Capture() => new int[] { (Value = 4) };
            }

            public class UnwrappedCollectionInitializerAssignment
            {
                public UnwrappedCollectionInitializerAssignment(int value)
                {
                    Value = value;
                }

                public int Value { get; private set; }

                public System.Collections.Generic.Dictionary<int, int> Capture() =>
                    new System.Collections.Generic.Dictionary<int, int> { { Value = 5, 1 } };
            }
            """);
}
