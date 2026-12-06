// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the base-chain walk of <see cref="Ses1007HomeRolledCryptographyAnalyzer"/>.</summary>
public class Ses1007HomeRolledCryptographyAnalyzerCoverageTests
{
    /// <summary>Verifies a class whose whole base chain is declared in source, as in a core library, ends the walk without a report.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SourceOnlyBaseChainIsSilentAsync()
    {
        const string Source = """
            namespace System
            {
                public class Object { }
                public class ValueType { }
                public struct Void { }
                public struct Boolean { }
                public struct Int32 { }
                public class String { }
            }

            namespace System.Security.Cryptography
            {
                public abstract class HashAlgorithm { }
            }

            public class Middle { }

            public class Mine : Middle { }
            """;
        var compilation = CSharpCompilation.Create("SourceCoreLibrary", [CSharpSyntaxTree.ParseText(Source)]);
        var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(new Ses1007HomeRolledCryptographyAnalyzer());

        var diagnostics = await compilation.WithAnalyzers(analyzers).GetAnalyzerDiagnosticsAsync(CancellationToken.None);

        await Assert.That(diagnostics).IsEmpty();
    }
}
