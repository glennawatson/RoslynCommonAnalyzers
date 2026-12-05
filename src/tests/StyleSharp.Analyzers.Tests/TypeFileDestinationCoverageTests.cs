// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the destination checks that run before a type is moved into its own file.</summary>
public class TypeFileDestinationCoverageTests
{
    /// <summary>The name of the document being moved.</summary>
    private const string SourceName = "Original.cs";

    /// <summary>The name of the file the type would move to.</summary>
    private const string MovedName = "Moved.cs";

    /// <summary>The source text of the document being moved.</summary>
    private const string ClassSource = "class C { }";

    /// <summary>The name of the first logical folder.</summary>
    private const string FirstFolder = "First";

    /// <summary>Verifies a document with no path takes its destination from the project directory and its logical folders.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task PathComesFromProjectDirectoryAndFoldersAsync()
    {
        var directory = Path.Combine(Path.GetTempPath(), "TypeFileDestinationCoverage");
        using var workspace = new AdhocWorkspace();
        var project = AddProject(workspace, Path.Combine(directory, "Project.csproj"));
        var document = project.AddDocument(SourceName, ClassSource, [FirstFolder, "Second"]);

        var path = TypeFileDestination.GetPath(document, MovedName);

        await Assert.That(path).IsEqualTo(Path.GetFullPath(Path.Combine(directory, FirstFolder, "Second", MovedName)));
    }

    /// <summary>Verifies there is no physical destination when neither the document nor the project has a usable path.</summary>
    /// <param name="projectPath">The project path, or null for a project without one.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments(null)]
    [Arguments("Project.csproj")]
    public async Task NoPhysicalDestinationWithoutADirectoryAsync(string? projectPath)
    {
        using var workspace = new AdhocWorkspace();
        var project = AddProject(workspace, projectPath);
        var document = project.AddDocument(SourceName, ClassSource);

        await Assert.That(TypeFileDestination.GetPath(document, MovedName)).IsNull();
    }

    /// <summary>Verifies a same-named document in a different logical folder does not occupy the destination.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SameNameInAnotherFolderLeavesDestinationAvailableAsync()
    {
        using var workspace = new AdhocWorkspace();
        var project = AddProject(workspace, null);
        project = project.AddDocument(MovedName, "class D { }", ["Other"]).Project;
        var document = project.AddDocument(SourceName, ClassSource, [FirstFolder]);

        await Assert.That(TypeFileDestination.IsAvailable(document, MovedName)).IsTrue();
    }

    /// <summary>Verifies a same-named document in the same logical folder occupies the destination.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SameNameInTheSameFolderOccupiesDestinationAsync()
    {
        using var workspace = new AdhocWorkspace();
        var project = AddProject(workspace, null);
        project = project.AddDocument(MovedName, "class D { }", [FirstFolder]).Project;
        var document = project.AddDocument(SourceName, ClassSource, [FirstFolder]);

        await Assert.That(TypeFileDestination.IsAvailable(document, MovedName)).IsFalse();
    }

    /// <summary>Adds a project to the workspace, with an optional project file path.</summary>
    /// <param name="workspace">The workspace to add to.</param>
    /// <param name="filePath">The project file path, or null.</param>
    /// <returns>The new project.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Project AddProject(AdhocWorkspace workspace, string? filePath) =>
        workspace.AddProject(ProjectInfo.Create(ProjectId.CreateNewId(), VersionStamp.Create(), "Destination", "Destination", LanguageNames.CSharp, filePath));
}
