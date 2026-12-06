// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Composition.Hosting;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Editing;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests UTC-clock fixes against stale syntax and lookalike clock types.</summary>
public class Sst2011RecordInstantsInUtcCodeFixProviderTests
{
    /// <summary>Checks registration and batch edits require a UTC property with the same result type.</summary>
    /// <param name="expression">The original expression.</param>
    /// <param name="members">Members of the lookalike clock.</param>
    /// <param name="expected">The replacement expression, or null when rejected.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("1", "", null)]
    [Arguments("DateTime.Other", "public static int Other => 1;", null)]
    [Arguments("DateTime.Now", "public static int Now => 1;", null)]
    [Arguments("DateTime.Now", "public static int Now => 1; public static string UtcNow => null;", null)]
    [Arguments("DateTime.Now", "public static int Now => 1; public static int UtcNow;", null)]
    [Arguments("DateTime.Now", "public static int Now => 1; public static int UtcNow => 2;", "DateTime.UtcNow")]
    [Arguments("DateTime.Today", "public static int Today => 1; public static DateTime UtcNow => null; public int Date => 2;", "DateTime.UtcNow.Date")]
    public async Task ReplacementMustBindToEquivalentPropertyTypeAsync(string expression, string members, string? expected)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("UtcClock", LanguageNames.CSharp).WithMetadataReferences(RuntimeMetadataReferences.Platform)
            .AddDocument("Test.cs", $"class C {{ object M() => {expression}; }} class DateTime {{ {members} }}");
        var root = (await document.GetSyntaxRootAsync())!;
        var model = (await document.GetSemanticModelAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, "SST2011", expression);
        using var container = new ContainerConfiguration().WithPart<Sst2011RecordInstantsInUtcCodeFixProvider>().CreateContainer();
        var provider = container.GetExport<CodeFixProvider>();
        var actions = new List<CodeAction>();
        await provider.RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions.Count).IsEqualTo(expected is null ? 0 : 1);
        var edit = Sst2011RecordInstantsInUtcCodeFixProvider.TryRewrite(root, model, diagnostic);
        await Assert.That(edit is not null).IsEqualTo(expected is not null);
        await Assert.That(edit?.Replacement.ToString()).IsEqualTo(expected);
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<Sst2011RecordInstantsInUtcCodeFixProvider>(editor, diagnostic, CancellationToken.None);
        var expectedSource = $"class C {{ object M() => {expected ?? expression}; }} class DateTime {{ {members} }}";
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(expectedSource);
    }

    /// <summary>Verifies clock property lookup rejects missing, non-property, non-public, indexed, and mismatched-staticness members.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetClockPropertyTypeRejectsNonMatchingShapesAsync()
    {
        const string Source = """
            public class FakeClock
            {
                public static int UtcNow => 1;
                public int InstanceProp => 2;
                private static int Hidden => 3;
                public static int Field;
                public int this[int index] => index;
            }
            """;
        var compilation = CSharpCompilation.Create(
            nameof(GetClockPropertyTypeRejectsNonMatchingShapesAsync),
            [CSharpSyntaxTree.ParseText(Source)],
            [RuntimeMetadataReferences.CoreLibrary]);
        var type = compilation.GetTypeByMetadataName("FakeClock")!;

        await Assert.That(Sst2011RecordInstantsInUtcCodeFixProvider.GetClockPropertyType(type, "Missing", isStatic: true)).IsNull();
        await Assert.That(Sst2011RecordInstantsInUtcCodeFixProvider.GetClockPropertyType(type, "Field", isStatic: true)).IsNull();
        await Assert.That(Sst2011RecordInstantsInUtcCodeFixProvider.GetClockPropertyType(type, "Hidden", isStatic: true)).IsNull();
        await Assert.That(Sst2011RecordInstantsInUtcCodeFixProvider.GetClockPropertyType(type, "this[]", isStatic: false)).IsNull();
        await Assert.That(Sst2011RecordInstantsInUtcCodeFixProvider.GetClockPropertyType(type, "InstanceProp", isStatic: true)).IsNull();
        await Assert.That(Sst2011RecordInstantsInUtcCodeFixProvider.GetClockPropertyType(type, "UtcNow", isStatic: true)).IsNotNull();
    }
}
