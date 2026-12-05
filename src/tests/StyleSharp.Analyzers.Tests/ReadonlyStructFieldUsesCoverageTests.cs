// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the copy-free member classification of a readonly struct field.</summary>
public class ReadonlyStructFieldUsesCoverageTests
{
    /// <summary>Verifies which member kinds read the value without a defensive copy.</summary>
    /// <param name="memberName">The member to classify.</param>
    /// <param name="expected">Whether the member is copy free.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Field", true)]
    [Arguments("ReadonlyGetter", true)]
    [Arguments("MutatingGetter", false)]
    [Arguments("SetOnly", false)]
    [Arguments("ReadonlyMethod", true)]
    [Arguments("MutatingMethod", false)]
    public async Task MemberKindsDecideCopyFreedomAsync(string memberName, bool expected)
    {
        var (_, model) = SemanticModelFactory.Create(
            """
            struct Value
            {
                public int Field;
                public readonly int ReadonlyGetter { get => 1; }
                public int MutatingGetter { get => 1; }
                public int SetOnly { set { } }
                public readonly int ReadonlyMethod() => 1;
                public int MutatingMethod() => 1;
            }
            """);
        var member = model.Compilation.GetTypeByMetadataName("Value")!.GetMembers(memberName)[0];

        await Assert.That(ReadonlyStructFieldUses.IsCopyFreeMember(member)).IsEqualTo(expected);
    }

    /// <summary>Verifies a missing symbol and a symbol of another kind are not copy free.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingOrOtherSymbolsAreNotCopyFreeAsync()
    {
        var (_, model) = SemanticModelFactory.Create("struct Value { }");

        await Assert.That(ReadonlyStructFieldUses.IsCopyFreeMember(null)).IsFalse();
        await Assert.That(ReadonlyStructFieldUses.IsCopyFreeMember(model.Compilation.GetTypeByMetadataName("Value"))).IsFalse();
    }
}
