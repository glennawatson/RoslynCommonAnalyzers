// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the syntax and symbol checks in <see cref="LookupGuardHelper"/>.</summary>
public class LookupGuardHelperCoverageTests
{
    /// <summary>The types the method probe runs against.</summary>
    private const string Source = """
        public class Base { public bool TryGetValue(int key, out int value) { value = 0; return true; } }

        public class Derived : Base { }

        public interface IProbe { bool TryAdd(int key, int value); }

        public class Impl : IProbe { bool IProbe.TryAdd(int key, int value) => true; }

        public class StaticOnly { public static bool TryGetValue(int key, out int value) { value = 0; return true; } }

        public class WrongReturn { public int TryGetValue(int key, out int value) { value = 0; return 1; } }

        public class WrongCount { public bool TryGetValue(int key) => true; }

        public class WrongRef { public bool TryGetValue(int key, int value) => true; }

        public class Hidden { private bool TryGetValue(int key, out int value) { value = 0; return true; } }

        public class Plain { }

        public interface IUnrelated { void Other(); }

        public class UnrelatedImpl : IUnrelated { public void Other() { } }

        public class Site { public void M() { } }
        """;

    /// <summary>Verifies which expressions are side-effect-free receivers.</summary>
    /// <param name="text">The expression text.</param>
    /// <param name="expected">Whether it is a simple receiver.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("a", true)]
    [Arguments("this", true)]
    [Arguments("a.b.c", true)]
    [Arguments("this.a", true)]
    [Arguments("a.b()", false)]
    [Arguments("a[0]", false)]
    [Arguments("a?.b", false)]
    [Arguments("a.b<int>", false)]
    [Arguments("1", false)]
    public async Task SimpleReceiverShapesAreRecognizedAsync(string text, bool expected) =>
        await Assert.That(LookupGuardHelper.IsSimpleReceiver(SyntaxFactory.ParseExpression(text))).IsEqualTo(expected);

    /// <summary>Verifies which expressions are side-effect-free keys.</summary>
    /// <param name="text">The expression text.</param>
    /// <param name="expected">Whether it is a simple key.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("1", true)]
    [Arguments("\"x\"", true)]
    [Arguments("a", true)]
    [Arguments("a.b", true)]
    [Arguments("a + b", false)]
    [Arguments("Make()", false)]
    public async Task SimpleKeyShapesAreRecognizedAsync(string text, bool expected) => await Assert.That(LookupGuardHelper.IsSimpleKey(SyntaxFactory.ParseExpression(text))).IsEqualTo(expected);

    /// <summary>Verifies only unnamed by-value arguments can be moved verbatim.</summary>
    /// <param name="call">The call whose single argument is inspected.</param>
    /// <param name="expected">Whether the argument is plain.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("f(x)", true)]
    [Arguments("f(ref x)", false)]
    [Arguments("f(out x)", false)]
    [Arguments("f(in x)", false)]
    [Arguments("f(name: x)", false)]
    public async Task PlainArgumentsAreRecognizedAsync(string call, bool expected)
    {
        var invocation = (InvocationExpressionSyntax)SyntaxFactory.ParseExpression(call);

        await Assert.That(LookupGuardHelper.IsPlainArgument(invocation.ArgumentList.Arguments[0])).IsEqualTo(expected);
    }

    /// <summary>Verifies the method probe looks through base types and interfaces and rejects near misses.</summary>
    /// <param name="typeName">The type to probe.</param>
    /// <param name="methodName">The method to look for.</param>
    /// <param name="secondParameterIsOut">Whether the second parameter must be <see langword="out"/>.</param>
    /// <param name="expected">Whether a matching accessible method exists.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("Base", "TryGetValue", true, true)]
    [Arguments("Derived", "TryGetValue", true, true)]
    [Arguments("Impl", "TryAdd", false, true)]
    [Arguments("StaticOnly", "TryGetValue", true, false)]
    [Arguments("WrongReturn", "TryGetValue", true, false)]
    [Arguments("WrongCount", "TryGetValue", true, false)]
    [Arguments("UnrelatedImpl", "TryAdd", false, false)]
    [Arguments("WrongRef", "TryGetValue", true, false)]
    [Arguments("WrongRef", "TryGetValue", false, true)]
    [Arguments("Hidden", "TryGetValue", true, false)]
    [Arguments("Plain", "TryGetValue", true, false)]
    public async Task MethodProbeFindsOnlyAccessibleMatchesAsync(string typeName, string methodName, bool secondParameterIsOut, bool expected)
    {
        var tree = CSharpSyntaxTree.ParseText(Source);
        var compilation = CSharpCompilation.Create("Lookups", [tree], [RuntimeMetadataReferences.CoreLibrary]);
        var model = compilation.GetSemanticModel(tree);
        var type = compilation.GetTypeByMetadataName(typeName);
        await Assert.That(type).IsNotNull();

        var site = await compilation.GetTypeByMetadataName("Site")!.GetMembers("M")[0].DeclaringSyntaxReferences[0].GetSyntaxAsync();

        await Assert.That(LookupGuardHelper.TypeExposesAccessibleMethod(type!, methodName, secondParameterIsOut, model, site.SpanStart))
            .IsEqualTo(expected);
    }
}
