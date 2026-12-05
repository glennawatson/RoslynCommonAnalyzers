// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Fuzzes the SES1301 to SES1310 injection analyzers with generated programs.</summary>
/// <remarks>
/// The upload and directory look-alike types stand in for IFormFile and DirectoryEntry, which the fuzz compilation
/// does not reference.
/// </remarks>
public class InjectionRulesSes1301ToSes1310FuzzTests
{
    /// <summary>The analyzers under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Ses1301ProcessArgumentsCompositionAnalyzer),
            typeof(Ses1302ShellExecuteFileNameAnalyzer),
            typeof(Ses1303RegexInjectionAnalyzer),
            typeof(Ses1304ArchiveEntryPathTraversalAnalyzer),
            typeof(Ses1305UploadFilenameInPathAnalyzer),
            typeof(Ses1307InsecureTempFileAnalyzer),
            typeof(Ses1308OverPermissiveUnixFileModeAnalyzer),
            typeof(Ses1310AnonymousLdapBindAnalyzer),
        ],
        []);

    /// <summary>Class members aimed at SES1301 to SES1310.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public System.Diagnostics.ProcessStartInfo Clone#(string repository)
        {
            var start = new System.Diagnostics.ProcessStartInfo("git");
            start.Arguments = $"clone {repository}";
            return start;
        }

        public System.Diagnostics.ProcessStartInfo Initializer#(string repository) =>
            new("git") { Arguments = "clone " + repository, UseShellExecute = false };

        public void StartWithArguments#(string repository) => System.Diagnostics.Process.Start("git", "clone " + repository);

        public void StartWithInterpolation#(string repository) => System.Diagnostics.Process.Start("git", $"clone {repository} --depth 1");
        """,
        """
        private const string Verb# = "clone";

        public System.Diagnostics.ProcessStartInfo ConstantArguments#() =>
            new("git") { Arguments = $"{Verb#} --depth 1" };

        public System.Diagnostics.ProcessStartInfo ConcatenatedConstants#() =>
            new("git") { Arguments = Verb# + " --depth 1" };

        public System.Diagnostics.ProcessStartInfo BareVariable#(string arguments) =>
            new("git") { Arguments = arguments };

        public System.Diagnostics.ProcessStartInfo ArgumentList#(string repository)
        {
            var start = new System.Diagnostics.ProcessStartInfo("git") { UseShellExecute = false };
            start.ArgumentList.Add("clone");
            start.ArgumentList.Add(repository);
            return start;
        }

        public void StartWithCollection#(string repository) => System.Diagnostics.Process.Start("git", new[] { "clone", repository });
        """,
        """
        public System.Diagnostics.ProcessStartInfo ShellVariable#(string fileName) =>
            new System.Diagnostics.ProcessStartInfo(fileName) { UseShellExecute = true };

        public System.Diagnostics.ProcessStartInfo ShellInitializer#(string fileName) =>
            new System.Diagnostics.ProcessStartInfo { FileName = fileName, UseShellExecute = true };

        public System.Diagnostics.ProcessStartInfo ShellConstant#() =>
            new System.Diagnostics.ProcessStartInfo("notepad") { UseShellExecute = true };

        public System.Diagnostics.ProcessStartInfo ShellOverride#(string fileName) =>
            new System.Diagnostics.ProcessStartInfo(fileName) { FileName = "notepad", UseShellExecute = true };

        public System.Diagnostics.ProcessStartInfo ShellOff#(string fileName) =>
            new System.Diagnostics.ProcessStartInfo(fileName) { UseShellExecute = false };

        public System.Diagnostics.ProcessStartInfo ShellSeparate#(string fileName)
        {
            var start = new System.Diagnostics.ProcessStartInfo();
            start.FileName = fileName;
            start.UseShellExecute = true;
            return start;
        }

        public System.Diagnostics.ProcessStartInfo ShellTargetTyped#(string fileName) =>
            new(fileName) { UseShellExecute = true };

        public System.Diagnostics.ProcessStartInfo ShellNoName#() =>
            new System.Diagnostics.ProcessStartInfo { UseShellExecute = true };
        """,
        """
        private const string Letters# = "^[a-z]+$";

        public bool StaticPattern#(string input, string userPattern) => System.Text.RegularExpressions.Regex.IsMatch(input, userPattern);

        public System.Text.RegularExpressions.Regex Construct#(string userPattern) => new(userPattern);

        public System.Text.RegularExpressions.Match StaticMatch#(string input, string userPattern) => System.Text.RegularExpressions.Regex.Match(input, userPattern);

        public System.Text.RegularExpressions.MatchCollection StaticMatches#(string input, string userPattern) =>
            System.Text.RegularExpressions.Regex.Matches(input, userPattern);

        public string StaticReplace#(string input, string userPattern) => System.Text.RegularExpressions.Regex.Replace(input, userPattern, "x");

        public string[] StaticSplit#(string input, string userPattern) => System.Text.RegularExpressions.Regex.Split(input, userPattern);

        public bool NamedPattern#(string input, string userPattern) => System.Text.RegularExpressions.Regex.IsMatch(input: input, pattern: userPattern);

        public bool InterpolatedPattern#(string input, string name) => System.Text.RegularExpressions.Regex.IsMatch(input, $"^{name}$");

        public bool EscapedPattern#(string input, string name) => System.Text.RegularExpressions.Regex.IsMatch(input, "^" + System.Text.RegularExpressions.Regex.Escape(name) + "$");

        public bool ConstantPattern#(string input) => System.Text.RegularExpressions.Regex.IsMatch(input, Letters#);

        public bool ConstantConcatenation#(string input) => System.Text.RegularExpressions.Regex.IsMatch(input, "^" + Letters#);

        public bool InstanceMatch#(System.Text.RegularExpressions.Regex regex, string input) => regex.IsMatch(input);
        """,
        """
        public void ZipPathCombine#(System.IO.Compression.ZipArchiveEntry entry, string destination, byte[] bytes) =>
            File.WriteAllBytes(Path.Combine(destination, entry.FullName), bytes);

        public void ZipConcatenation#(System.IO.Compression.ZipArchiveEntry entry, string destination) =>
            File.WriteAllText(destination + "/" + entry.FullName, "content");

        public void ZipCreate#(System.IO.Compression.ZipArchiveEntry entry, string destination)
        {
            using var stream = File.Create(Path.Combine(destination, entry.FullName));
            stream.WriteByte(1);
        }

        public void ZipFileNameOnly#(System.IO.Compression.ZipArchiveEntry entry, string destination, byte[] bytes) =>
            File.WriteAllBytes(Path.Combine(destination, Path.GetFileName(entry.FullName)), bytes);

        public void ZipContained#(System.IO.Compression.ZipArchiveEntry entry, string destination, byte[] bytes)
        {
            var root = Path.GetFullPath(destination);
            var target = Path.GetFullPath(Path.Combine(root, entry.FullName));
            if (!target.StartsWith(root, StringComparison.Ordinal))
            {
                throw new IOException("Outside the destination.");
            }

            File.WriteAllBytes(target, bytes);
        }

        public void ZipStoredName#(System.IO.Compression.ZipArchiveEntry entry, string destination, byte[] bytes)
        {
            var name = entry.FullName;
            File.WriteAllBytes(Path.Combine(destination, name), bytes);
        }
        """,
        """
        public void TarPathCombine#(System.Formats.Tar.TarEntry entry, string destination, byte[] bytes) =>
            File.WriteAllBytes(Path.Combine(destination, entry.Name), bytes);

        public void TarExtract#(System.Formats.Tar.TarEntry entry, string destination) =>
            entry.ExtractToFile(Path.Combine(destination, entry.Name), true);

        public void TarOpenWrite#(System.Formats.Tar.TarEntry entry, string destination)
        {
            using var stream = File.OpenWrite(destination + "\\" + entry.Name);
            stream.WriteByte(1);
        }

        public void TarFileStream#(System.Formats.Tar.TarEntry entry, string destination)
        {
            using var stream = new FileStream(Path.Combine(destination, entry.Name), FileMode.Create);
            stream.WriteByte(1);
        }
        """,
        """
        public interface IFormFile#
        {
            string FileName { get; }
        }

        public string StoragePath#(IFormFile# file, string root) => Path.Combine(root, file.FileName);

        public FileStream OpenUpload#(IFormFile# file) => File.Create(file.FileName);

        public string UrlFromUpload#(IFormFile# file) => "/uploads/" + file.FileName;

        public string ServerName#(IFormFile# file, string root) => Path.Combine(root, Path.GetFileName(file.FileName));

        public string ConcatenatedName#(IFormFile# file) => "upload-" + file.FileName;
        """,
        """
        public string TempFile#() => Path.GetTempFileName();

        public string QualifiedTempFile#() => System.IO.Path.GetTempFileName();

        public string RandomName#() => Path.GetRandomFileName();

        public string TempPath#() => Path.GetTempPath();

        public sealed class TempFactory#
        {
            public string GetTempFileName() => "temp";
        }

        public string OtherType#() => new TempFactory#().GetTempFileName();
        """,
        """
        private const UnixFileMode SharedMode# = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.GroupWrite;

        public void SetGroupWrite#(string path) =>
            File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.GroupWrite);

        public void SetOtherWrite#(string path) => File.SetUnixFileMode(path, UnixFileMode.OtherWrite);

        public void SetOwnerOnly#(string path) => File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite);

        public void SetReadable#(string path) => File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.GroupRead | UnixFileMode.OtherRead);

        public void SetConstant#(string path) => File.SetUnixFileMode(path, SharedMode#);

        public void SetDynamic#(string path, UnixFileMode mode) => File.SetUnixFileMode(path, mode);

        public void CreateShared#(string path) => Directory.CreateDirectory(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.OtherWrite);

        public void InfoShared#(string path)
        {
            const UnixFileMode mode = UnixFileMode.GroupWrite;
            new FileInfo(path).UnixFileMode = mode;
            new DirectoryInfo(path).UnixFileMode = UnixFileMode.UserWrite | UnixFileMode.OtherWrite;
        }

        public FileStreamOptions CreateOptions#() => new() { Mode = FileMode.Create, Access = FileAccess.Write, UnixCreateMode = UnixFileMode.OtherWrite };

        public FileStreamOptions OwnerOptions#() => new() { Mode = FileMode.Create, Access = FileAccess.Write, UnixCreateMode = UnixFileMode.UserWrite };
        """,
        """
        public enum AuthenticationTypes#
        {
            Secure,
            Anonymous,
        }

        public sealed class DirectoryEntry#
        {
            public DirectoryEntry#(string path)
            {
            }

            public DirectoryEntry#(string path, string? user, string? password)
            {
            }

            public DirectoryEntry#(string path, string? user, string? password, AuthenticationTypes# authenticationType)
            {
            }

            public AuthenticationTypes# AuthenticationType { get; set; }
        }

        public DirectoryEntry# AnonymousBind#(string path) => new DirectoryEntry#(path, "user", "password", AuthenticationTypes#.Anonymous);

        public DirectoryEntry# EmptyCredentials#() => new DirectoryEntry#("LDAP://ad.example.com", "", "");

        public DirectoryEntry# NullCredentials#() => new DirectoryEntry#("ldap://ad.example.com", null, null);

        public DirectoryEntry# SecureBind#(string path) => new DirectoryEntry#(path, "user", "password", AuthenticationTypes#.Secure);

        public DirectoryEntry# InitializerAnonymous#(string path) => new DirectoryEntry#(path) { AuthenticationType = AuthenticationTypes#.Anonymous };
        """,
    ];

    /// <summary>Statements aimed at SES1301 to SES1310.</summary>
    private static readonly string[] Statements =
    [
        "var start# = new System.Diagnostics.ProcessStartInfo(\"git\") { Arguments = \"clone \" + s };",
        "var shell# = new System.Diagnostics.ProcessStartInfo(s) { UseShellExecute = true };",
        "var regex# = new System.Text.RegularExpressions.Regex(s);",
        "var matches# = System.Text.RegularExpressions.Regex.IsMatch(\"abc\", \"^[a-z]+$\");",
        "var temp# = Path.GetTempFileName();",
        "File.SetUnixFileMode(s, UnixFileMode.GroupWrite);",
        "var combined# = Path.Combine(s, \"..\", \"child\");",
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
