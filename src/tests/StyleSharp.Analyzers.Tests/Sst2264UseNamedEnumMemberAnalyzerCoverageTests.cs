// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyNamedEnum = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2264UseNamedEnumMemberAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the literal kinds and binding checks of <see cref="Sst2264UseNamedEnumMemberAnalyzer"/>.</summary>
public class Sst2264UseNamedEnumMemberAnalyzerCoverageTests
{
    /// <summary>Verifies a cast is left alone when the replacement member name would bind to something else.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ShadowedEnumNameIsCleanAsync() => VerifyNamedEnum.VerifyAnalyzerAsync(
            """
            internal enum Mode
            {
                Off = 0,
                On = 1,
            }

            internal class C
            {
                public Mode M(int Mode)
                {
                    return {|SST2264:(Mode)1|};
                }
            }
            """);

    /// <summary>Verifies a literal that is not an integral value is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FloatingPointLiteralIsCleanAsync() => VerifyNamedEnum.VerifyAnalyzerAsync(
            """
            internal enum Mode
            {
                Off = 0,
                On = 1,
            }

            internal class C
            {
                public Mode M()
                {
                    return (Mode)1.0;
                }
            }
            """);

    /// <summary>Verifies every integral literal and underlying type combination resolves to its member.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task IntegralUnderlyingTypesAreReportedAsync() => VerifyNamedEnum.VerifyAnalyzerAsync(
            """
            internal enum ByteMode : byte { Zero = 0, One = 1 }

            internal enum SByteMode : sbyte { Zero = 0, One = 1 }

            internal enum ShortMode : short { Zero = 0, One = 1 }

            internal enum UShortMode : ushort { Zero = 0, One = 1 }

            internal enum UIntMode : uint { Zero = 0, One = 1 }

            internal enum LongMode : long { Zero = 0, One = 1 }

            internal enum ULongMode : ulong { Zero = 0, One = 1 }

            internal class C
            {
                public void M()
                {
                    _ = {|SST2264:(ByteMode)1|};
                    _ = {|SST2264:(SByteMode)1|};
                    _ = {|SST2264:(ShortMode)1|};
                    _ = {|SST2264:(UShortMode)1|};
                    _ = {|SST2264:(UIntMode)1u|};
                    _ = {|SST2264:(LongMode)1L|};
                    _ = {|SST2264:(ULongMode)1UL|};
                }
            }
            """);

    /// <summary>Verifies keyword-named enum members and generic-nested enum rebinding mismatches stay clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task KeywordEnumMemberAndGenericNestedEnumMismatchAreCleanAsync() => VerifyNamedEnum.VerifyAnalyzerAsync(
            """
            internal enum KeywordMode
            {
                @default = 0,
            }

            internal class Box<T>
            {
                public enum Nested
                {
                    Zero = 0,
                }

                public object M() => (Box<int>.Nested)0;
            }

            internal class C
            {
                public KeywordMode M() => (KeywordMode)0;
            }
            """);
}
