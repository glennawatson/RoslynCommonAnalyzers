// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the layout arithmetic in <see cref="StructSizeEstimator"/>.</summary>
public class StructSizeEstimatorCoverageTests
{
    /// <summary>The name of the compilation the structs are measured in.</summary>
    private const string AssemblyName = "Sizes";

    /// <summary>The structs whose estimated sizes are checked.</summary>
    private const string Source = """
        public enum ByteEnum : byte { A }

        public struct SDecimal { public decimal Value; }

        public struct SMixed { public bool Flag; public long Number; }

        public struct SSmall { public bool Flag; public int Number; }

        public struct SChars { public char Letter; public short Number; public ushort Other; public sbyte Tiny; }

        public struct SWord { public int First; public float Second; public uint Third; }

        public struct SDouble { public double Value; public ulong Other; }

        public struct SNative { public System.IntPtr First; public System.UIntPtr Second; }

        public struct SRef { public string Text; public bool Flag; }

        public struct SEnum { public ByteEnum Kind; }

        public struct SEmpty { }

        public struct SConstOnly { public const int Value = 1; public static int Shared; }

        public struct SInner { public byte Value; }

        public struct SNested { public SInner First; public SInner Second; }

        public struct SPadded { public byte First; public int Second; public byte Third; }

        public struct SGeneric<T> { public T Value; }

        public unsafe struct SPointer { public int* Value; }

        public unsafe struct SFunctionPointer { public delegate*<void> Value; }

        public struct D0 { public byte Value; }
        public struct D1 { public D0 Value; }
        public struct D2 { public D1 Value; }
        public struct D3 { public D2 Value; }
        public struct D4 { public D3 Value; }
        public struct D5 { public D4 Value; }
        public struct D6 { public D5 Value; }
        public struct D7 { public D6 Value; }
        public struct D8 { public D7 Value; }
        public struct D9 { public D8 Value; }
        public struct D10 { public D9 Value; }

        public class RefType { }
        """;

    /// <summary>Verifies the estimated size of each kind of field layout.</summary>
    /// <param name="typeName">The metadata name of the type to measure.</param>
    /// <param name="expected">The expected size in bytes, or <see cref="StructSizeEstimator.Unknown"/>.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("SDecimal", 16)]
    [Arguments("SMixed", 16)]
    [Arguments("SSmall", 8)]
    [Arguments("SChars", 8)]
    [Arguments("SWord", 12)]
    [Arguments("SDouble", 16)]
    [Arguments("SNative", 16)]
    [Arguments("SRef", 16)]
    [Arguments("SEnum", 1)]
    [Arguments("SEmpty", 1)]
    [Arguments("SConstOnly", 1)]
    [Arguments("SNested", 2)]
    [Arguments("SPadded", 12)]
    [Arguments("SGeneric`1", StructSizeEstimator.Unknown)]
    [Arguments("SPointer", 8)]
    [Arguments("SFunctionPointer", 8)]
    [Arguments("D10", StructSizeEstimator.Unknown)]
    [Arguments("D5", 1)]
    [Arguments("RefType", 8)]
    [Arguments("ByteEnum", 1)]
    public async Task EstimateFollowsSequentialLayoutAsync(string typeName, int expected)
    {
        var options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true);
        var compilation = CSharpCompilation.Create(
            AssemblyName,
            [CSharpSyntaxTree.ParseText(Source)],
            [RuntimeMetadataReferences.CoreLibrary],
            options);
        var type = compilation.GetTypeByMetadataName(typeName);
        await Assert.That(type).IsNotNull();

        var cache = new ConcurrentDictionary<ITypeSymbol, int>(SymbolEqualityComparer.Default);
        var first = StructSizeEstimator.Estimate(type!, cache);
        var second = StructSizeEstimator.Estimate(type!, cache);

        await Assert.That(first).IsEqualTo(expected);
        await Assert.That(second).IsEqualTo(expected);
        await Assert.That(cache.Count).IsEqualTo(1);
    }

    /// <summary>Verifies a type that is not a named type cannot be measured.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ArrayOfStructsIsAPointerAsync()
    {
        var compilation = CSharpCompilation.Create(
            AssemblyName,
            [CSharpSyntaxTree.ParseText(Source)],
            [RuntimeMetadataReferences.CoreLibrary]);
        var element = compilation.GetTypeByMetadataName("SMixed");
        await Assert.That(element).IsNotNull();

        var array = compilation.CreateArrayTypeSymbol(element!);
        var cache = new ConcurrentDictionary<ITypeSymbol, int>(SymbolEqualityComparer.Default);

        await Assert.That(StructSizeEstimator.Estimate(array, cache)).IsEqualTo(StructSizeEstimator.PointerSize);
    }

    /// <summary>Verifies an open type parameter, which has no layout, cannot be measured.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TypeParameterIsUnknownAsync()
    {
        var compilation = CSharpCompilation.Create(
            AssemblyName,
            [CSharpSyntaxTree.ParseText(Source)],
            [RuntimeMetadataReferences.CoreLibrary]);
        var generic = compilation.GetTypeByMetadataName("SGeneric`1");
        await Assert.That(generic).IsNotNull();

        var parameter = generic!.TypeParameters[0];
        var cache = new ConcurrentDictionary<ITypeSymbol, int>(SymbolEqualityComparer.Default);

        await Assert.That(StructSizeEstimator.Estimate(parameter, cache)).IsEqualTo(StructSizeEstimator.Unknown);
    }
}
