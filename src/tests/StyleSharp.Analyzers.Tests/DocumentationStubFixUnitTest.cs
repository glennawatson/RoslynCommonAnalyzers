// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using RoslynCommon.Analyzers.Tests;

using Verify = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.MemberDocumentationAnalyzer,
    StyleSharp.Analyzers.DocumentationStubCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Unit tests for the documentation stub code fixes (SST1611/1615/1617/1618).</summary>
public class DocumentationStubFixUnitTest
{
    /// <summary>Verifies the fix inserts a <c>&lt;param&gt;</c> stub for an undocumented parameter (SST1611).</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ParameterAsync()
    {
        const string Source = """
            /// <summary>A container.</summary>
            public class C
            {
                /// <summary>Does a thing.</summary>
                public void M(int {|SST1611:value|}) { }
            }
            """;

        // The stub is a scaffold; the now-empty <param> raises SST1614 to be filled in.
        const string FixedSource = """
            /// <summary>A container.</summary>
            public class C
            {
                /// <summary>Does a thing.</summary>
                /// <param name="value"></param>
                public void M(int {|SST1614:value|}) { }
            }
            """;

        await Verify.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies the fix inserts a <c>&lt;returns&gt;</c> stub for a non-void member (SST1615).</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ReturnsAsync()
    {
        const string Source = """
            /// <summary>A container.</summary>
            public class C
            {
                /// <summary>Gets a value.</summary>
                public int {|SST1615:M|}() => 0;
            }
            """;
        const string FixedSource = """
            /// <summary>A container.</summary>
            public class C
            {
                /// <summary>Gets a value.</summary>
                /// {|SST1616:<returns></returns>|}
                public int M() => 0;
            }
            """;

        await Verify.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies returns documentation stays inside a block comment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BlockCommentReturnsStayInsideCommentAsync()
    {
        const string Source = """
            /// <summary>A container.</summary>
            public class C
            {
                /** <summary>
                 * Gets a value.
                 * </summary> */
                public int {|SST1615:M|}() => 1;
            }
            """;
        const string FixedSource = """
            /// <summary>A container.</summary>
            public class C
            {
                /** <summary>
                 * Gets a value.
                 * </summary> {|SST1616:<returns></returns>|} */
                public int M() => 1;
            }
            """;
        await Verify.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies the generated task description is nonempty and precedes remarks.</summary>
    /// <param name="returnType">The non-generic task type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Task")]
    [Arguments("ValueTask")]
    public async Task AsyncTaskReturnsAreDocumentedAsync(string returnType)
    {
        var source = $$"""
            using System.Threading.Tasks;

            /// <summary>A container.</summary>
            public class C
            {
                /// <summary>Performs asynchronous work.</summary>
                /// <remarks>Work starts immediately.</remarks>
                public async {{returnType}} {|SST1615:RunAsync|}() => await Task.Yield();
            }
            """;
        var fixedSource = $$"""
            using System.Threading.Tasks;

            /// <summary>A container.</summary>
            public class C
            {
                /// <summary>Performs asynchronous work.</summary>
                /// <returns>A task that represents the asynchronous operation.</returns>
                /// <remarks>Work starts immediately.</remarks>
                public async {{returnType}} RunAsync() => await Task.Yield();
            }
            """;

        await Verify.VerifyCodeFixAsync(source, fixedSource);
    }

    /// <summary>Verifies the fix inserts a <c>&lt;typeparam&gt;</c> stub (SST1618).</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TypeParameterAsync()
    {
        const string Source = """
            /// <summary>A container.</summary>
            public class C
            {
                /// <summary>Does a thing.</summary>
                public void M<{|SST1618:T|}>() { }
            }
            """;
        const string FixedSource = """
            /// <summary>A container.</summary>
            public class C
            {
                /// <summary>Does a thing.</summary>
                /// <typeparam name="T"></typeparam>
                public void M<{|SST1622:T|}>() { }
            }
            """;

        await Verify.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies the fix removes a stray <c>&lt;returns&gt;</c> from a void member (SST1617).</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task RemoveReturnsAsync()
    {
        const string Source = """
            /// <summary>A container.</summary>
            public class C
            {
                /// <summary>Does a thing.</summary>
                /// <returns>Nothing.</returns>
                public void {|SST1617:M|}() { }
            }
            """;
        const string FixedSource = """
            /// <summary>A container.</summary>
            public class C
            {
                /// <summary>Does a thing.</summary>
                public void M() { }
            }
            """;

        await Verify.VerifyCodeFixAsync(Source, FixedSource);
    }

    /// <summary>Verifies a stub the member already documents is not written a second time.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    /// <remarks>
    /// The diagnostic belongs to the tree it was reported on. Another fix can document the member first, and
    /// a second element with the same name does not compile.
    /// </remarks>
    [Test]
    public async Task StubAlreadyPresentIsNotInsertedAgainAsync()
    {
        const string Source = """
            /// <summary>A container.</summary>
            public class C
            {
                /// <summary>Does a thing.</summary>
                /// <param name="value">The value.</param>
                public void M(int value) { }
            }
            """;

        using var workspace = new AdhocWorkspace();
        var project = workspace
            .AddProject("Stub", LanguageNames.CSharp)
            .AddMetadataReference(RuntimeMetadataReferences.CoreLibrary);
        var document = project.AddDocument("C.cs", Source);
        var root = await document.GetSyntaxRootAsync(CancellationToken.None);
        var member = root!.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();

        var updated = await DocumentationStubCodeFixProvider.InsertElementAsync(
            document,
            member,
            "<param name=\"value\"></param>",
            CancellationToken.None);

        await Assert.That((await updated.GetTextAsync(CancellationToken.None)).ToString()).IsEqualTo(Source);
    }
}
