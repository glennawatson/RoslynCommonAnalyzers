// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeFileMode = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1308OverPermissiveUnixFileModeAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the assignment checks of <see cref="Ses1308OverPermissiveUnixFileModeAnalyzer"/>.</summary>
public class Ses1308OverPermissiveUnixFileModeAnalyzerCoverageTests
{
    /// <summary>Verifies an owner-only constant assigned to the creation mode is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OwnerOnlyAssignmentIsSilentAsync() =>
        VerifyAsync(
            """
            using System.IO;

            public class C
            {
                public void M(FileStreamOptions options) => options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            }
            """);

    /// <summary>Verifies a non-constant mode assigned to the creation mode is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonConstantAssignmentIsSilentAsync() =>
        VerifyAsync(
            """
            using System.IO;

            public class C
            {
                public void M(FileStreamOptions options, UnixFileMode mode) => options.UnixCreateMode = mode;
            }
            """);

    /// <summary>Verifies a same-named property on a user type is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserPropertyAssignmentIsSilentAsync() =>
        VerifyAsync(
            """
            using System.IO;

            public class Holder
            {
                public UnixFileMode UnixCreateMode { get; set; }
            }

            public class C
            {
                public void M(Holder holder) => holder.UnixCreateMode = UnixFileMode.OtherWrite;
            }
            """);

    /// <summary>Verifies a non-mode property of the same name is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonModePropertyAssignmentIsSilentAsync() =>
        VerifyAsync(
            """
            public class Holder
            {
                public int UnixCreateMode { get; set; }
            }

            public class C
            {
                public void M(Holder holder) => holder.UnixCreateMode = 2;
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeFileMode.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
