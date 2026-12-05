// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for matching task types by namespace and name.</summary>
public class TaskNamespaceTypesCoverageTests
{
    /// <summary>The source declaring look-alike task types in other namespaces.</summary>
    private const string Source = """
        namespace Threading.Tasks { public class Task { } }
        namespace System.Tasks { public class Task { } }
        namespace System.Other.Tasks { public class Task { } }
        namespace Outer.System.Threading.Tasks { public class Task { } }
        namespace Missing.Threading.Tasks { public class Task { } }
        namespace System.Threading.Tasks { public class Holder { public class Task { } } }
        namespace System.Threading.Tasks { public class Custom { } }
        """;

    /// <summary>Verifies only the framework type in the exact namespace chain matches.</summary>
    /// <param name="metadataName">The metadata name of the type to test.</param>
    /// <param name="name">The simple name to match.</param>
    /// <param name="expected">Whether the type matches.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("System.Threading.Tasks.Task", "Task", true)]
    [Arguments("System.Threading.Tasks.Task`1", "Task", true)]
    [Arguments("System.Threading.Tasks.Task", "ValueTask", false)]
    [Arguments("System.Threading.Tasks.ValueTask", "ValueTask", true)]
    [Arguments("Threading.Tasks.Task", "Task", false)]
    [Arguments("System.Tasks.Task", "Task", false)]
    [Arguments("System.Other.Tasks.Task", "Task", false)]
    [Arguments("Outer.System.Threading.Tasks.Task", "Task", false)]
    [Arguments("Missing.Threading.Tasks.Task", "Task", false)]
    [Arguments("System.Threading.Tasks.Holder+Task", "Task", false)]
    [Arguments("System.Threading.Tasks.Custom", "Task", false)]
    [Arguments("System.Threading.Tasks.Custom", "Custom", true)]
    public async Task OnlyTheTasksNamespaceChainMatchesAsync(string metadataName, string name, bool expected)
    {
        var (_, model) = SemanticModelFactory.Create(Source);
        var type = model.Compilation.GetTypeByMetadataName(metadataName)!;

        await Assert.That(TaskNamespaceTypes.IsNamed(type, name)).IsEqualTo(expected);
    }

    /// <summary>Verifies a type declared in the global namespace never matches.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlobalNamespaceTypeNeverMatchesAsync()
    {
        var (_, model) = SemanticModelFactory.Create("public class Task { }");
        var type = model.Compilation.GetTypeByMetadataName(nameof(Task))!;

        await Assert.That(TaskNamespaceTypes.IsNamed(type, nameof(Task))).IsFalse();
    }
}
