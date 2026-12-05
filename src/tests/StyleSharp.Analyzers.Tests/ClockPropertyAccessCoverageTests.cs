// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the clock property spelling and binding helpers.</summary>
public class ClockPropertyAccessCoverageTests
{
    /// <summary>The source holding the member accesses the binding tests inspect.</summary>
    private const string Source = """
        using System;

        class Clock
        {
            public static int Now => 1;
            public static DateTime DateTime => default;
        }

        class Stamp
        {
            public int Now => 1;
            public DateTime DateTime => default;
        }

        class User
        {
            void M(Stamp stamp)
            {
                var offset = DateTimeOffset.Now;
                var a = Clock.Now;
                var b = stamp.Now;
                var c = Clock.DateTime;
                var d = stamp.DateTime;
                var e = offset.DateTime;
                var f = DateTimeOffset.Now.DateTime;
            }
        }
        """;

    /// <summary>Verifies the spelling match classifies each shape, including look-alike receivers.</summary>
    /// <param name="text">The member access text.</param>
    /// <param name="expected">The expected shape as its underlying value: 0 none, 1 now, 2 today, 3 offset local date time.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Foo.Now", 0)]
    [Arguments("DateTime.Now", 1)]
    [Arguments("DateTimeOffset.Now", 1)]
    [Arguments("Foo.Today", 0)]
    [Arguments("DateTime.Today", 2)]
    [Arguments("DateTimeOffset.Now.DateTime", 3)]
    [Arguments("Foo.Now.DateTime", 0)]
    [Arguments("DateTimeOffset.UtcNow.DateTime", 0)]
    [Arguments("offset.DateTime", 0)]
    [Arguments("DateTime.UtcNow", 0)]
    public async Task LocalInstantSpellingIsClassifiedAsync(string text, int expected)
    {
        var access = (MemberAccessExpressionSyntax)SyntaxFactory.ParseExpression(text);

        await Assert.That((int)ClockPropertyAccess.MatchLocalInstantSpelling(access)).IsEqualTo(expected);
    }

    /// <summary>Verifies a spelling that names no local-instant shape never binds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoneShapeNeverBindsAsync()
    {
        var (root, model) = SemanticModelFactory.Create(Source);
        var access = Find(root, "Clock.Now");
        var types = ClockPropertyAccess.ClockTypes.Resolve(model.Compilation);

        await Assert.That(ClockPropertyAccess.BindsToLocalInstant(model, access, ClockPropertyAccess.LocalInstant.None, types, CancellationToken.None)).IsFalse();
    }

    /// <summary>Verifies the clock binding rejects instance properties and static properties of other types.</summary>
    /// <param name="text">The member access text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Clock.Now")]
    [Arguments("stamp.Now")]
    public async Task NonFrameworkClockDoesNotBindAsync(string text)
    {
        var (root, model) = SemanticModelFactory.Create(Source);
        var access = Find(root, text);
        var types = ClockPropertyAccess.ClockTypes.Resolve(model.Compilation);

        await Assert.That(ClockPropertyAccess.BindsToClock(model, access, types, CancellationToken.None)).IsFalse();
    }

    /// <summary>Verifies the offset local DateTime binding rejects every shape that is not the framework's own.</summary>
    /// <param name="text">The member access text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Clock.DateTime")]
    [Arguments("stamp.DateTime")]
    [Arguments("offset.DateTime")]
    public async Task OffsetLocalDateTimeRejectsOtherShapesAsync(string text)
    {
        var (root, model) = SemanticModelFactory.Create(Source);
        var access = Find(root, text);
        var types = ClockPropertyAccess.ClockTypes.Resolve(model.Compilation);

        await Assert.That(ClockPropertyAccess.BindsToLocalInstant(model, access, ClockPropertyAccess.LocalInstant.OffsetLocalDateTime, types, CancellationToken.None)).IsFalse();
    }

    /// <summary>Verifies the offset local DateTime binding is false when no clock type resolved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OffsetLocalDateTimeWithoutClockTypesIsFalseAsync()
    {
        var (root, model) = SemanticModelFactory.Create(Source);
        var access = Find(root, "DateTimeOffset.Now.DateTime");
        var types = new ClockPropertyAccess.ClockTypes(null, null);

        await Assert.That(ClockPropertyAccess.BindsToLocalInstant(model, access, ClockPropertyAccess.LocalInstant.OffsetLocalDateTime, types, CancellationToken.None)).IsFalse();
    }

    /// <summary>Verifies the framework <c>DateTimeOffset.Now.DateTime</c> read binds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FrameworkOffsetLocalDateTimeBindsAsync()
    {
        var (root, model) = SemanticModelFactory.Create(Source);
        var access = Find(root, "DateTimeOffset.Now.DateTime");
        var types = ClockPropertyAccess.ClockTypes.Resolve(model.Compilation);

        await Assert.That(ClockPropertyAccess.BindsToLocalInstant(model, access, ClockPropertyAccess.LocalInstant.OffsetLocalDateTime, types, CancellationToken.None)).IsTrue();
    }

    /// <summary>Finds the first member access whose text matches.</summary>
    /// <param name="root">The root to search.</param>
    /// <param name="text">The access text.</param>
    /// <returns>The matching member access.</returns>
    /// <exception cref="InvalidOperationException">No member access has the given text.</exception>
    private static MemberAccessExpressionSyntax Find(SyntaxNode root, string text)
    {
        foreach (var node in root.DescendantNodes())
        {
            if (node is MemberAccessExpressionSyntax access && access.ToString() == text)
            {
                return access;
            }
        }

        throw new InvalidOperationException($"No member access '{text}' was found.");
    }
}
