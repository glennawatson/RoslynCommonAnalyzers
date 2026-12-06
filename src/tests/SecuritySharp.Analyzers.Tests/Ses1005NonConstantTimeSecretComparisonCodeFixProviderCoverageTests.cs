// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = SecuritySharp.Analyzers.Tests.CSharpCodeFixVerifier<
    SecuritySharp.Analyzers.Ses1005NonConstantTimeSecretComparisonAnalyzer,
    SecuritySharp.Analyzers.Ses1005NonConstantTimeSecretComparisonCodeFixProvider>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for how <see cref="Ses1005NonConstantTimeSecretComparisonCodeFixProvider"/> qualifies the replacement type.</summary>
public class Ses1005NonConstantTimeSecretComparisonCodeFixProviderCoverageTests
{
    /// <summary>Verifies an alias import does not count as importing the namespace, so the type is qualified.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AliasImportStillQualifiesTypeAsync() =>
        VerifyFixAsync(
            """
            using System.Linq;
            using Crypto = System.Security.Cryptography;

            public class C
            {
                public bool Verify(byte[] mac, byte[] expectedMac) => {|SES1005:mac.SequenceEqual(expectedMac)|};
            }
            """,
            """
            using System.Linq;
            using Crypto = System.Security.Cryptography;

            public class C
            {
                public bool Verify(byte[] mac, byte[] expectedMac) => global::System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(mac, expectedMac);
            }
            """);

    /// <summary>Verifies a global import does not count as importing the namespace, so the type is qualified.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GlobalImportStillQualifiesTypeAsync() =>
        VerifyFixAsync(
            """
            global using System.Security.Cryptography;
            using System.Linq;

            public class C
            {
                public bool Verify(byte[] mac, byte[] expectedMac) => {|SES1005:mac.SequenceEqual(expectedMac)|};
            }
            """,
            """
            global using System.Security.Cryptography;
            using System.Linq;

            public class C
            {
                public bool Verify(byte[] mac, byte[] expectedMac) => global::System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(mac, expectedMac);
            }
            """);

    /// <summary>Verifies a static import of another type does not count as importing the namespace.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StaticImportStillQualifiesTypeAsync() =>
        VerifyFixAsync(
            """
            using System.Linq;
            using static System.Math;

            public class C
            {
                public bool Verify(byte[] mac, byte[] expectedMac) => {|SES1005:mac.SequenceEqual(expectedMac)|};
            }
            """,
            """
            using System.Linq;
            using static System.Math;

            public class C
            {
                public bool Verify(byte[] mac, byte[] expectedMac) => global::System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(mac, expectedMac);
            }
            """);

    /// <summary>Verifies no fix is offered when a user type of the same name hides the imported framework type.</summary>
    /// <param name="members">The members the user's look-alike type declares.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("")]
    [Arguments("public static bool FixedTimeEquals(byte[] left, byte[] right) => true;")]
    public Task LookalikeTypeHidingTheImportGetsNoFixAsync(string members)
    {
        var source = $$"""
            using System.Linq;
            using System.Security.Cryptography;

            public static class CryptographicOperations
            {
                {{members}}
            }

            public class C
            {
                public bool Verify(byte[] mac, byte[] expectedMac) => {|SES1005:mac.SequenceEqual(expectedMac)|};
            }
            """;
        return VerifyFixAsync(source, source);
    }

    /// <summary>Runs a code-fix verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <param name="fixedSource">The expected fixed source.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyFixAsync(string source, string fixedSource)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, FixedCode = fixedSource, };

        await test.RunAsync(CancellationToken.None);
    }
}
