// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Fuzzes the SES1401 to SES1406 serialization and reflection analyzers with generated programs.</summary>
public class SerializationRulesSes1401ToSes1406FuzzTests
{
    /// <summary>The analyzers under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Ses1401NonConstantTypeActivationAnalyzer),
            typeof(Ses1402UnsafeAssemblyLoadAnalyzer),
            typeof(Ses1404NonConstantActivatorTypeNameAnalyzer),
            typeof(Ses1406NonPublicReflectionAnalyzer),
        ],
        []);

    /// <summary>Class members aimed at SES1401 to SES1406.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public object? ActivateByName#(string typeName) => Activator.CreateInstance(Type.GetType(typeName, throwOnError: true)!);

        public object? ActivateConstant#() => Activator.CreateInstance(Type.GetType("System.Text.StringBuilder")!);

        public object? ActivateTypeof#() => Activator.CreateInstance(typeof(StringBuilder));

        public StringBuilder ActivateGeneric#() => Activator.CreateInstance<StringBuilder>();

        public object? ActivateStored#(string typeName)
        {
            var type = Type.GetType(typeName);
            return Activator.CreateInstance(type!);
        }

        public object? ActivateFromAssembly#(System.Reflection.Assembly assembly, string typeName) =>
            Activator.CreateInstance(assembly.GetType(typeName)!);
        """,
        """
        public sealed class Serializer#
        {
            public object? Deserialize(string text, Type type) => null;
        }

        public object? DeserializeByName#(Serializer# serializer, string text, string typeName) =>
            serializer.Deserialize(text, Type.GetType(typeName)!);

        public object? DeserializeConstant#(Serializer# serializer, string text) =>
            serializer.Deserialize(text, Type.GetType("System.String")!);

        public object? DeserializeJson#(string json, string typeName) =>
            System.Text.Json.JsonSerializer.Deserialize(json, Type.GetType(typeName)!);

        public object? DeserializeTypeof#(string json) => System.Text.Json.JsonSerializer.Deserialize(json, typeof(string));
        """,
        """
        public System.Reflection.Assembly LoadPath#(string path) => System.Reflection.Assembly.LoadFrom(path);

        public System.Reflection.Assembly LoadFile#(string path) => System.Reflection.Assembly.LoadFile(path);

        public System.Reflection.Assembly LoadUnsafe#(string path) => System.Reflection.Assembly.UnsafeLoadFrom(path);

        public System.Reflection.Assembly LoadConstant#() => System.Reflection.Assembly.LoadFrom("plugins/known.dll");

        public System.Reflection.Assembly LoadBytes#(byte[] raw) => System.Reflection.Assembly.Load(raw);

        public System.Reflection.Assembly LoadByName#(string name) => System.Reflection.Assembly.Load(name);

        public System.Reflection.Assembly LoadByAssemblyName#() => System.Reflection.Assembly.Load(new System.Reflection.AssemblyName("System.Runtime"));
        """,
        """
        private const string KnownPath# = "plugins/other.dll";

        public System.Reflection.Assembly LoadConstField#() => System.Reflection.Assembly.LoadFile(KnownPath#);

        public System.Reflection.Assembly LoadStream#(System.Runtime.Loader.AssemblyLoadContext context, Stream stream) => context.LoadFromStream(stream);

        public System.Reflection.Assembly LoadEmbedded#(System.Runtime.Loader.AssemblyLoadContext context, System.Reflection.Assembly host) =>
            context.LoadFromStream(host.GetManifestResourceStream("Embedded.Plugin.dll")!);

        public System.Reflection.Assembly LoadViaVariable#(System.Runtime.Loader.AssemblyLoadContext context, System.Reflection.Assembly host)
        {
            var stream = host.GetManifestResourceStream("Embedded.Plugin.dll")!;
            return context.LoadFromStream(stream);
        }

        public System.Reflection.Assembly LoadDefault#(Stream stream) => System.Runtime.Loader.AssemblyLoadContext.Default.LoadFromStream(stream);
        """,
        """
        public object? NameFromInput#(string typeName) => Activator.CreateInstance("MyAssembly", typeName);

        public object? NameFromFile#(string assemblyFile, string typeName) => Activator.CreateInstanceFrom(assemblyFile, typeName);

        public object? NameNamed#(string typeName) => Activator.CreateInstance(typeName: typeName, assemblyName: "MyAssembly");

        public object? NameConstant#() => Activator.CreateInstance("MyAssembly", "My.Type");

        public object? NameCombined#(string suffix) => Activator.CreateInstance("MyAssembly", "My." + suffix);

        public object? NameWithArguments#(string typeName) =>
            Activator.CreateInstance("MyAssembly", typeName, false, System.Reflection.BindingFlags.Default, null, null, null, null);

        public object? NameByType#(Type type) => Activator.CreateInstance(type);

        public object? NameStatic#() => Activator.CreateInstance(typeof(List<int>), 4);
        """,
        """
        private const System.Reflection.BindingFlags HiddenFlags# = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

        private static readonly System.Reflection.BindingFlags RuntimeFlags# = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

        public System.Reflection.MethodInfo? HiddenMethod#(Type type) =>
            type.GetMethod("Hidden", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        public System.Reflection.FieldInfo? HiddenField#(Type type) =>
            type.GetField("_hidden", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

        public System.Reflection.PropertyInfo? HiddenProperty#(Type type) => type.GetProperty("Hidden", HiddenFlags#);

        public System.Reflection.MemberInfo[] HiddenMember#(Type type) => type.GetMember("Hidden", HiddenFlags#);

        public System.Reflection.ConstructorInfo[] HiddenConstructors#(Type type) => type.GetConstructors(HiddenFlags#);

        public System.Reflection.EventInfo? HiddenEvent#(Type type) => type.GetEvent("Hidden", HiddenFlags#);

        public System.Reflection.MethodInfo[] HiddenMethods#(Type type) => type.GetMethods(HiddenFlags#);

        public object? HiddenInvoke#(Type type, object target) =>
            type.InvokeMember("Hidden", HiddenFlags# | System.Reflection.BindingFlags.InvokeMethod, null, target, null);

        public System.Reflection.MethodInfo? HiddenTypeInfo#(Type type) =>
            System.Reflection.IntrospectionExtensions.GetTypeInfo(type).GetMethod("Hidden", HiddenFlags#);

        public System.Reflection.MethodInfo? RuntimeFlagsMethod#(Type type) => type.GetMethod("Hidden", RuntimeFlags#);

        public System.Reflection.MethodInfo? PublicMethod#(Type type) =>
            type.GetMethod("Visible", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        public System.Reflection.MethodInfo? NoFlags#(Type type) => type.GetMethod("Visible");

        public System.Reflection.MethodInfo? LocalFlags#(Type type)
        {
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.NonPublic;
            return type.GetMethod("Hidden", flags);
        }
        """,
    ];

    /// <summary>Statements aimed at SES1401 to SES1406.</summary>
    private static readonly string[] Statements =
    [
        "var type# = Type.GetType(s);\nvar instance# = type# is null ? null : Activator.CreateInstance(type#);",
        "var assembly# = System.Reflection.Assembly.GetExecutingAssembly();\nvar types# = assembly#.GetTypes().Length + a;",
        "var hidden# = typeof(string).GetMethod(\"Hidden\", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);",
        "var handle# = Activator.CreateInstance(\"mscorlib\", s);",
        "var loaded# = System.Reflection.Assembly.LoadFrom(s);",
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
