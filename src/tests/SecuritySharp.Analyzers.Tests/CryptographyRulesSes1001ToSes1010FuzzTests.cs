// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Fuzzes the SES1001 to SES1010 cryptography analyzers and the SES1005 code fix with generated programs.</summary>
public class CryptographyRulesSes1001ToSes1010FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Ses1001ConstantAeadNonceAnalyzer),
            typeof(Ses1003Pbkdf2IterationCountAnalyzer),
            typeof(Ses1004GuidAsSecretAnalyzer),
            typeof(Ses1005NonConstantTimeSecretComparisonAnalyzer),
            typeof(Ses1007HomeRolledCryptographyAnalyzer),
            typeof(Ses1008UntrustedXmlSignatureKeyAnalyzer),
            typeof(Ses1010HandRolledKeyWrapAnalyzer),
        ],
        [typeof(Ses1005NonConstantTimeSecretComparisonCodeFixProvider)]);

    /// <summary>Class members aimed at SES1001 to SES1010.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public void ZeroNonce#(byte[] key, byte[] plaintext, byte[] ciphertext, byte[] tag)
        {
            using var aes = new System.Security.Cryptography.AesGcm(key, 16);
            aes.Encrypt(new byte[12], plaintext, ciphertext, tag);
        }
        """,
        """
        public void LiteralNonce#(byte[] key, byte[] plaintext, byte[] ciphertext, byte[] tag)
        {
            using var aes = new System.Security.Cryptography.AesGcm(key, 16);
            aes.Encrypt(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 }, plaintext, ciphertext, tag);
        }
        """,
        """
        public void NamedNonce#(byte[] key, byte[] plaintext, byte[] ciphertext, byte[] tag)
        {
            using var chacha = new System.Security.Cryptography.ChaCha20Poly1305(key);
            chacha.Encrypt(plaintext: plaintext, nonce: new byte[12], ciphertext: ciphertext, tag: tag);
        }
        """,
        """
        private static readonly byte[] SharedNonce# = new byte[12];

        public void StaticNonce#(byte[] key, byte[] plaintext, byte[] ciphertext, byte[] tag)
        {
            using var ccm = new System.Security.Cryptography.AesCcm(key);
            ccm.Encrypt(SharedNonce#, plaintext, ciphertext, tag);
        }
        """,
        """
        public byte[] RandomNonce#(byte[] key, byte[] plaintext, byte[] ciphertext, byte[] tag)
        {
            using var aes = new System.Security.Cryptography.AesGcm(key, 16);
            var nonce = System.Security.Cryptography.RandomNumberGenerator.GetBytes(12);
            aes.Encrypt(nonce, plaintext, ciphertext, tag);
            return nonce;
        }
        """,
        """
        public void ComputedNonce#(byte[] key, byte[] plaintext, byte[] ciphertext, byte[] tag, int counter)
        {
            using var aes = new System.Security.Cryptography.AesGcm(key, 16);
            aes.Encrypt(new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, (byte)counter }.AsSpan(), plaintext, ciphertext, tag);
        }
        """,
        """
        public void InferredNonce#(byte[] key, byte[] plaintext, byte[] ciphertext, byte[] tag, byte first)
        {
            using var aes = new System.Security.Cryptography.AesGcm(key, 16);
            aes.Encrypt(new byte[] { first, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 }, plaintext, ciphertext, tag);
        }
        """,
        """
        public byte[] WeakPbkdf2#(byte[] password, byte[] salt) =>
            System.Security.Cryptography.Rfc2898DeriveBytes.Pbkdf2(password, salt, 1000, System.Security.Cryptography.HashAlgorithmName.SHA256, 32);
        """,
        """
        private const int Rounds# = 5_000;

        public byte[] ConstPbkdf2#(string password, byte[] salt) =>
            System.Security.Cryptography.Rfc2898DeriveBytes.Pbkdf2(password, salt, Rounds#, System.Security.Cryptography.HashAlgorithmName.SHA1, 20);
        """,
        """
        public byte[] NamedPbkdf2#(byte[] password, byte[] salt) =>
            System.Security.Cryptography.Rfc2898DeriveBytes.Pbkdf2(
                outputLength: 32,
                hashAlgorithm: System.Security.Cryptography.HashAlgorithmName.SHA512,
                iterations: 10,
                salt: salt,
                password: password);
        """,
        """
        public byte[] StrongPbkdf2#(byte[] password, byte[] salt) =>
            System.Security.Cryptography.Rfc2898DeriveBytes.Pbkdf2(password, salt, 600_000, System.Security.Cryptography.HashAlgorithmName.SHA256, 32);
        """,
        """
        public byte[] DynamicPbkdf2#(byte[] password, byte[] salt, int iterations) =>
            System.Security.Cryptography.Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, System.Security.Cryptography.HashAlgorithmName.SHA256, 32);
        """,
        """
        public string CreateToken#() => Guid.NewGuid().ToString();

        public string CreateSessionId#() => Guid.NewGuid().ToString("N");

        public Guid CreateSalt#() => Guid.NewGuid();

        public string CreateCorrelationId#() => Guid.NewGuid().ToString();

        public string Tokenizer#() => Guid.NewGuid().ToString();
        """,
        """
        private string _secret# = Guid.NewGuid().ToString();

        public string ApiKey# { get; } = Guid.NewGuid().ToString("N");

        public string Identifier# { get; } = Guid.NewGuid().ToString("N");
        """,
        """
        public void UseToken#(string token)
        {
        }

        public void PassGuid#() => UseToken#(Guid.NewGuid().ToString());

        public void AssignGuid#()
        {
            var resetToken = Guid.NewGuid();
            string api_key;
            api_key = Guid.NewGuid().ToString();
            var correlationId = Guid.NewGuid();
            Console.WriteLine(resetToken.ToString() + api_key + correlationId);
        }
        """,
        """
        public bool VerifyBytes#(byte[] mac, byte[] expectedMac) => mac.SequenceEqual(expectedMac);

        public bool VerifyEnumerable#(byte[] mac, byte[] expectedMac) => Enumerable.SequenceEqual(mac, expectedMac);

        public bool VerifyComparer#(byte[] mac, byte[] expectedMac) => mac.SequenceEqual(expectedMac, EqualityComparer<byte>.Default);

        public bool VerifyOrdinary#(byte[] expected, byte[] actual) => expected.SequenceEqual(actual);
        """,
        """
        public bool VerifySpan#(ReadOnlySpan<byte> tag, ReadOnlySpan<byte> expectedTag) => tag.SequenceEqual(expectedTag);

        public bool VerifyMutableSpan#(Span<byte> signature, Span<byte> expectedSignature) => signature.SequenceEqual(expectedSignature);
        """,
        """
        public bool IsTrueCard#(ReadOnlySpan<byte> card)
        {
            var token = card.Trim((byte)' ');
            return token.SequenceEqual("T"u8) || MemoryExtensions.SequenceEqual(("F"u8), token);
        }

        public bool MatchesToken#(ReadOnlySpan<byte> token, ReadOnlySpan<byte> expectedToken) => token.SequenceEqual(expectedToken);
        """,
        """
        public void StoreTokens#(params string[] token)
        {
        }

        public void StoreMixed#(int count, params Guid[] secret)
        {
        }

        public void PassParams#()
        {
            StoreTokens#(Guid.NewGuid().ToString(), Guid.NewGuid().ToString());
            StoreTokens#(new[] { Guid.NewGuid().ToString() });
            StoreMixed#(2, Guid.NewGuid(), Guid.NewGuid());
            StoreMixed#(count: 1, secret: Guid.NewGuid());
        }
        """,
        """
        public bool VerifyToken#(string token, string expectedToken) => token == expectedToken;

        public bool VerifyTokenNot#(string token, string expectedToken) => token != expectedToken;

        public bool VerifyTokenEquals#(string token, string expectedToken) => token.Equals(expectedToken);

        public bool VerifyTokenStatic#(string token, string expectedToken) => string.Equals(token, expectedToken);

        public bool VerifyTokenOrdinal#(string token, string expectedToken) => string.Equals(token, expectedToken, StringComparison.Ordinal);

        public bool VerifyTokenNamed#(string token, string expectedToken) => string.Equals(a: token, b: expectedToken);

        public bool VerifyTokenConstant#(string token) => token == "";

        public bool VerifyTokenNull#(string? token) => token == null;

        public bool VerifyOrdinaryStrings#(string expected, string actual) => expected == actual;
        """,
        """
        private static byte[] ComputeHmac#(byte[] key) => key;

        public bool VerifyArrays#(byte[] hash, byte[] other) => hash == other;

        public bool VerifyArrayEquals#(byte[] secret, byte[] other) => secret.Equals(other);

        public bool VerifyCall#(byte[] key, byte[] other) => ComputeHmac#(key).SequenceEqual(other);

        public bool VerifyMixed#(byte[] key, string text) => ComputeHmac#(key).Length == text.Length;

        public bool VerifyFixedTime#(byte[] mac, byte[] expectedMac) =>
            System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(mac, expectedMac);
        """,
        """
        public abstract class MyMac# : System.Security.Cryptography.HMAC
        {
        }

        public abstract class ChainedMac# : MyMac#
        {
        }
        """,
        """
        public sealed class MyHash# : System.Security.Cryptography.HashAlgorithm
        {
            public override void Initialize()
            {
            }

            protected override void HashCore(byte[] array, int ibStart, int cbSize)
            {
            }

            protected override byte[] HashFinal() => [];
        }
        """,
        """
        public sealed class MyDerive# : System.Security.Cryptography.DeriveBytes
        {
            public override byte[] GetBytes(int cb) => new byte[cb];

            public override void Reset()
            {
            }
        }

        public abstract class MySymmetric# : System.Security.Cryptography.SymmetricAlgorithm
        {
        }

        public abstract class MyAsymmetric# : System.Security.Cryptography.AsymmetricAlgorithm
        {
        }

        public abstract class MyKeyedHash# : System.Security.Cryptography.KeyedHashAlgorithm
        {
            protected MyKeyedHash#()
                : base()
            {
            }
        }

        public sealed class UnrelatedAlgorithm#
        {
            public byte[] ComputeHash(byte[] data) => data;
        }
        """,
        """
        public sealed class SignedXml#
        {
            public bool CheckSignature() => true;

            public bool CheckSignature(System.Security.Cryptography.AsymmetricAlgorithm key) => key is not null;

            public bool CheckSignature(bool verifySignatureOnly) => verifySignatureOnly;
        }

        public bool VerifyEmbeddedKey#(SignedXml# signedXml) => signedXml.CheckSignature();

        public bool VerifyTrustedKey#(SignedXml# signedXml, System.Security.Cryptography.AsymmetricAlgorithm key) => signedXml.CheckSignature(key);

        public bool VerifyFlag#(SignedXml# signedXml) => signedXml.CheckSignature(true);
        """,
        """
        private const ulong KeyWrapInitialValue# = 0xA6A6A6A6A6A6A6A6;

        public ulong ReadInitialValue#() => KeyWrapInitialValue#;

        public byte[] InitialBytes#() => new byte[] { 0xA6, 0xA6, 0xA6, 0xA6, 0xA6, 0xA6, 0xA6, 0xA6 };

        public int[] InitialInts#() => new int[8] { 0xA6, 0xA6, 0xA6, 0xA6, 0xA6, 0xA6, 0xA6, 0xA6 };

        public byte[] ShortBytes#() => new byte[] { 0xA6, 0xA6, 0xA6, 0xA6 };

        public byte[] MixedBytes#() => new byte[] { 0xA6, 0xA6, 0xA6, 0xA6, 0xA6, 0xA6, 0xA6, 0xA7 };

        public ulong OtherValue#() => 0xA5A5A5A5A5A5A5A5;

        public byte[] WrapWithAes#(System.Security.Cryptography.Aes aes, byte[] data) => aes.EncryptCbc(data, new byte[16]);
        """,
    ];

    /// <summary>Statements aimed at SES1001 to SES1010.</summary>
    private static readonly string[] Statements =
    [
        "var iterations# = 1000;\nvar derived# = System.Security.Cryptography.Rfc2898DeriveBytes.Pbkdf2(s, new byte[16], iterations#, System.Security.Cryptography.HashAlgorithmName.SHA256, 32);",
        "var weak# = System.Security.Cryptography.Rfc2898DeriveBytes.Pbkdf2(s, new byte[16], 10, System.Security.Cryptography.HashAlgorithmName.SHA256, 32);",
        "var token# = Guid.NewGuid().ToString();",
        "var sessionKey# = Guid.NewGuid();",
        "var mac# = new byte[16];\nvar expectedMac# = new byte[16];\nvar same# = mac#.SequenceEqual(expectedMac#);",
        "var secret# = s;\nvar matches# = secret# == s;",
        "var wrapValue# = 0xA6A6A6A6A6A6A6A6UL;",
        "var nonce# = new byte[12];\nvar nonceMatches# = nonce#.Length == a;",
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
