// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Diagnostic descriptors for the allocation and GC rules (PSH10xx). These target
/// avoidable heap work: delegate and closure allocations, throwaway empty arrays,
/// and objects that burden the garbage collector for no benefit.
/// </summary>
internal static class AllocationRules
{
    /// <summary>PSH1000 — a capture-free anonymous function should be <c>static</c>.</summary>
    public static readonly DiagnosticDescriptor MakeAnonymousFunctionStatic = Create(
        "PSH1000",
        "Anonymous functions without captures should be static",
        "Add 'static' to this anonymous function",
        "Marking a capture-free anonymous function static keeps its delegate cached and stops a later edit from silently capturing state, which would allocate a closure per call.");

    /// <summary>PSH1001 — a zero-length array allocation should reuse the shared empty array.</summary>
    public static readonly DiagnosticDescriptor UseArrayEmpty = Create(
        "PSH1001",
        "Avoid allocating zero-length arrays",
        "Replace this zero-length array allocation with {0}",
        "A zero-length array allocation creates a new object per evaluation; Array.Empty<T>() and the empty collection expression [] (which compiles to it) return one shared array.");

    /// <summary>PSH1002 — a finalizer has an empty body and only slows down garbage collection.</summary>
    public static readonly DiagnosticDescriptor RemoveEmptyFinalizer = Create(
        "PSH1002",
        "Empty finalizers should be removed",
        "Remove this empty finalizer; it only burdens the garbage collector",
        "An empty finalizer does no cleanup yet forces the runtime to track the object on the finalization queue, so it should be removed.");

    /// <summary>PSH1003 reports a readonly reference to a struct that is not readonly.</summary>
    public static readonly DiagnosticDescriptor InParameterWithNonReadonlyStruct = Create(
        "PSH1003",
        "'in' parameters should use readonly structs",
        "'{0}' is passed by readonly reference, but '{1}' is not a readonly struct; calling a non-readonly member can copy it",
        "Calling a non-readonly member of a struct passed by 'in' or 'ref readonly' can make a defensive copy. "
        + "Reading fields or calling readonly members does not require this copy. Make the struct readonly or pass it by value.");

    /// <summary>PSH1004 — a constant inline array argument is reallocated on every call.</summary>
    public static readonly DiagnosticDescriptor HoistConstantArrayArguments = Create(
        "PSH1004",
        "Constant arrays passed as arguments should be hoisted",
        "Hoist this constant array into a static readonly field so it is allocated once",
        "An inline array of constants passed as an argument allocates an identical array on every call; a static readonly field allocates it once and reuses it.");

    /// <summary>PSH1005 — a struct without equality members boxes through <c>ValueType.Equals</c>.</summary>
    public static readonly DiagnosticDescriptor ValueTypeEqualityBoxes = Create(
        "PSH1005",
        "Structs should define equality members to avoid boxing comparisons",
        "Add equality members to '{0}'; the inherited ValueType.Equals boxes and may reflect on every comparison",
        "A struct compared through the inherited ValueType equality boxes both operands and can reflect over fields; implement IEquatable<T> with overrides, or declare a record struct.");

    /// <summary>PSH1006 — a concurrent-dictionary factory captures state instead of using its argument.</summary>
    public static readonly DiagnosticDescriptor ConcurrentDictionaryClosureCapture = Create(
        "PSH1006",
        "ConcurrentDictionary factories should use the lambda argument",
        "Use the factory lambda's own parameter instead of capturing '{0}'",
        "A GetOrAdd or AddOrUpdate factory lambda that captures the key variable allocates a closure on every call; using the lambda's own key parameter lets the delegate be cached.");

    /// <summary>PSH1007 — a large readonly struct parameter is copied when passed by value.</summary>
    public static readonly DiagnosticDescriptor PassLargeReadonlyStructByIn = Create(
        "PSH1007",
        "Pass large readonly structs by 'in' reference",
        "Pass '{0}' by 'in' reference; copying '{1}' (~{2} bytes) per call costs more than the indirection",
        "Passing a large readonly struct by value copies it on every call; 'in' passes a reference. Only structs over a configurable size are reported; well-known cheap types never are.");

    /// <summary>PSH1008 — <c>GC.SuppressFinalize</c> is called for a type that can never have a finalizer.</summary>
    public static readonly DiagnosticDescriptor UselessSuppressFinalize = Create(
        "PSH1008",
        "Remove SuppressFinalize calls for finalizer-free types",
        "'{0}' is sealed and has no finalizer, so this GC.SuppressFinalize call does nothing",
        "GC.SuppressFinalize only matters for objects the GC registered for finalization; on a sealed type with no finalizer the call is pure per-dispose overhead.");

    /// <summary>PSH1009 — a variable-length <c>stackalloc</c> should be bounded by a constant guard.</summary>
    public static readonly DiagnosticDescriptor UnboundedStackalloc = Create(
        "PSH1009",
        "Bound variable-length stackalloc with a constant guard",
        "Guard this stackalloc with a constant length check, falling back to the heap or a pool above it",
        UnboundedStackallocDescription);

    /// <summary>PSH1010 — returning a reference-typed array to the pool should clear it.</summary>
    public static readonly DiagnosticDescriptor ClearPooledReferenceArrays = Create(
        "PSH1010",
        "Clear reference-typed arrays when returning them to the pool",
        "Pass 'clearArray: true' so the pooled array does not keep these '{0}' references alive",
        ClearPooledReferenceArraysDescription);

    /// <summary>PSH1011 — a capturing lambda passed to an API with a state-taking overload should use it.</summary>
    public static readonly DiagnosticDescriptor UseStateOverload = Create(
        "PSH1011",
        "Pass state to callbacks through the state-taking overload",
        "Use the '{0}' overload with a state argument so this lambda does not capture",
        UseStateOverloadDescription);

    /// <summary>PSH1012 — equality through an unconstrained type parameter boxes value types.</summary>
    public static readonly DiagnosticDescriptor UseEqualityComparerDefault = Create(
        "PSH1012",
        "Compare type parameter values with EqualityComparer<T>.Default",
        "Use EqualityComparer<{0}>.Default.Equals for this comparison; Equals through object boxes value types",
        UseEqualityComparerDefaultDescription);

    /// <summary>PSH1013 — constant UTF-8 bytes should be a span property, not a byte array field.</summary>
    public static readonly DiagnosticDescriptor UseUtf8SpanProperty = Create(
        "PSH1013",
        "Expose constant UTF-8 data as a ReadOnlySpan<byte> property",
        "Change '{0}' to a static ReadOnlySpan<byte> property so its bytes stay in the assembly's data section",
        UseUtf8SpanPropertyDescription);

    /// <summary>PSH1014 — a struct whose instance state is immutable should be declared readonly.</summary>
    public static readonly DiagnosticDescriptor MakeStructReadonly = Create(
        "PSH1014",
        "Declare immutable structs as readonly",
        "Add 'readonly' to '{0}'; all of its instance state is already immutable",
        MakeStructReadonlyDescription);

    /// <summary>PSH1015 — a value type cast through object boxes just to unbox.</summary>
    public static readonly DiagnosticDescriptor BoxingRoundTripCast = Create(
        "PSH1015",
        "Avoid casting value types through object",
        "Casting this '{0}' value through object boxes it; cast directly",
        BoxingRoundTripCastDescription);

    /// <summary>PSH1016 — an enum flag is tested through Enum.HasFlag.</summary>
    public static readonly DiagnosticDescriptor UseBitwiseFlagTest = Create(
        "PSH1016",
        "Test enum flags with bitwise operators",
        "Replace this HasFlag call with a bitwise flag test",
        UseBitwiseFlagTestDescription);

    /// <summary>PSH1017 — a property returns a fresh copy of a collection on every read.</summary>
    public static readonly DiagnosticDescriptor PropertyCopiesCollection = Create(
        "PSH1017",
        "Properties should not copy a collection on every read",
        "'{0}' allocates a copy of the collection every time it is read; expose a method or a read-only view instead",
        PropertyCopiesCollectionDescription);

    /// <summary>PSH1018 — an array is allocated to feed a params parameter.</summary>
    public static readonly DiagnosticDescriptor RedundantParamsArray = Create(
        "PSH1018",
        "Do not build an array for a params parameter",
        "'{0}' takes params; pass the arguments directly instead of allocating the array",
        RedundantParamsArrayDescription);

    /// <summary>PSH1019 — slice arrays with AsSpan instead of the range indexer.</summary>
    public static readonly DiagnosticDescriptor UseAsSpanOverRangeIndexer = Create(
        "PSH1019",
        "Slice arrays with AsSpan instead of the range indexer",
        "'{0}' allocates a copy; 'AsSpan' or 'AsMemory' slices in place",
        UseAsSpanOverRangeIndexerDescription);

    /// <summary>PSH1020 — prefer a jagged array over a multidimensional one.</summary>
    public static readonly DiagnosticDescriptor PreferJaggedArrays = Create(
        "PSH1020",
        "Prefer a jagged array over a multidimensional one",
        "'{0}' is multidimensional; a jagged array indexes faster",
        PreferJaggedArraysDescription);

    /// <summary>PSH1021 — an explicit call that forces the garbage collector the runtime tunes itself.</summary>
    public static readonly DiagnosticDescriptor AvoidForcedGarbageCollection = Create(
        "PSH1021",
        "Do not force garbage collection",
        "Remove this 'GC.{0}' call; forcing collection stalls every thread and defeats the self-tuning garbage collector",
        AvoidForcedGarbageCollectionDescription);

    /// <summary>PSH1022 — a parameterless <c>new EventArgs()</c> should reuse the shared <c>EventArgs.Empty</c> singleton.</summary>
    public static readonly DiagnosticDescriptor PreferEventArgsEmpty = Create(
        "PSH1022",
        "Use EventArgs.Empty instead of allocating a new EventArgs",
        "Use 'EventArgs.Empty' instead of allocating a new 'EventArgs'",
        PreferEventArgsEmptyDescription);

    /// <summary>PSH1023 — a local anonymous type allocates where a tuple would not.</summary>
    public static readonly DiagnosticDescriptor PreferTupleOverAnonymousType = Create(
        "PSH1023",
        "Use a tuple instead of an anonymous type for a local value",
        "Use a tuple instead of allocating an anonymous type",
        PreferTupleOverAnonymousTypeDescription);

    /// <summary>PSH1024 — a temporary array is built only to be copied into a BitArray.</summary>
    public static readonly DiagnosticDescriptor PreferBitArraySpanConstructor = Create(
        "PSH1024",
        "Build a BitArray from a span instead of a temporary array",
        "This array exists only to be copied into the BitArray; pass a span to the '{0}' overload instead",
        PreferBitArraySpanConstructorDescription);

    /// <summary>PSH1025 — a union case is a value type, which the union's object payload boxes.</summary>
    public static readonly DiagnosticDescriptor BoxingUnionCase = Create(
        "PSH1025",
        "Avoid a value-typed union case",
        "Union case '{0}' is a value type, so every value of this case is boxed into the union's payload",
        BoxingUnionCaseDescription);

    /// <summary>The PSH1025 rule description.</summary>
    private const string BoxingUnionCaseDescription =
        "A union is itself a value type, but it stores whichever case it holds in a single object-typed payload field. A case that is a value "
        + "type therefore boxes every time a value of that case is created, which turns a type that reads as allocation-free into one that "
        + "allocates per instance — the opposite of what the shape suggests, and most costly in the per-item and per-notification types unions "
        + "are reached for. Prefer reference-typed cases, wrap the value in a small sealed record so the allocation is explicit and shared, or "
        + "keep the hand-rolled tagged type where the boxing would dominate.";

    /// <summary>The PSH1024 rule description.</summary>
    private const string PreferBitArraySpanConstructorDescription =
        "'new BitArray(new[] { … })' allocates an array that the constructor immediately copies out of and then drops, so the array is pure "
        + "garbage: it exists for the duration of one call and never escapes. The span constructors read the same values without an "
        + "intermediate collection, and the source can be a 'stackalloc' or a collection expression targeting the span, which keeps the values "
        + "off the heap entirely. Reported only where the argument is an array created inline at the call — an array the caller already holds is "
        + "not a temporary and passing it is fine — and only when the referenced framework actually offers a span constructor, so the suggestion "
        + "always has somewhere to go.";

    /// <summary>The PSH1022 rule description.</summary>
    private const string PreferEventArgsEmptyDescription =
        "A parameterless 'new EventArgs()' carries no state, so every raise allocates an object indistinguishable from the shared "
        + "'EventArgs.Empty' singleton the runtime exposes for exactly this; reusing it makes raising an event allocation-free. A derived "
        + "EventArgs that carries data is a different type and is never reported.";

    /// <summary>The PSH1023 rule description.</summary>
    private const string PreferTupleOverAnonymousTypeDescription =
        "An anonymous type is a class, so every 'new { A = ..., B = ... }' is a heap allocation and a garbage-collector visit later. A "
        + "tuple carrying the same named members is a struct that lives on the stack, and it deconstructs, which the anonymous type cannot. "
        + "The rule reports only a local that stays inside its method, where the type is a private detail and the swap is safe; an anonymous "
        + "type that reaches a query provider, a serializer, or anything typed as 'object' is left alone.";

    /// <summary>The PSH1009 rule description.</summary>
    private const string UnboundedStackallocDescription =
        "A stackalloc whose length comes from data can blow the stack on adversarial or unexpected input; the resilient shape tests the "
        + "length against a constant first and takes a heap or pooled buffer above it, keeping the stack fast path for small sizes.";

    /// <summary>The PSH1010 rule description.</summary>
    private const string ClearPooledReferenceArraysDescription =
        "ArrayPool keeps returned arrays indefinitely; when the elements are reference types (or structs holding references), a non-cleared "
        + "return pins every referenced object graph in memory until the array is rented and overwritten again.";

    /// <summary>The PSH1011 rule description.</summary>
    private const string UseStateOverloadDescription =
        "A lambda that captures locals or 'this' allocates a closure object and a fresh delegate on every call; APIs that accept a "
        + "callback-and-state pair exist so a static lambda can receive the data through the state argument and the delegate can be "
        + "cached. Reported only when the invoked member has a sibling overload that adds a state parameter.";

    /// <summary>The PSH1012 rule description.</summary>
    private const string UseEqualityComparerDefaultDescription =
        "When a type parameter carries no IEquatable constraint, Equals binds to Object.Equals and boxes the argument (and both operands "
        + "for the static overload) on every value-type instantiation; EqualityComparer<T>.Default.Equals compares without boxing and "
        + "the JIT devirtualizes it.";

    /// <summary>The PSH1013 rule description.</summary>
    private const string UseUtf8SpanPropertyDescription =
        "A static readonly byte array built from a UTF-8 literal is a mutable heap object with a startup cost and a field indirection on "
        + "every read; a static ReadOnlySpan<byte> property returning the literal compiles to a direct pointer into the assembly's data "
        + "section. Reported only when every use already reads the field like a span.";

    /// <summary>The PSH1014 rule description.</summary>
    private const string MakeStructReadonlyDescription =
        "When a struct is not declared readonly the compiler defensively copies it before calling its members through 'in' parameters, "
        + "ref readonly locals, and readonly fields, even if every field is already readonly; the readonly modifier proves immutability "
        + "and removes those hidden copies.";

    /// <summary>The PSH1015 rule description.</summary>
    private const string BoxingRoundTripCastDescription =
        "A cast to object followed by an immediate cast back to a value type allocates a box that is thrown away as soon as it is "
        + "unboxed; when a direct conversion between the two value types exists, casting directly converts with no allocation.";

    /// <summary>The PSH1016 rule description.</summary>
    private const string UseBitwiseFlagTestDescription =
        "Enum.HasFlag boxes both the value and the argument on runtimes without the JIT intrinsic (.NET Framework, and any "
        + "netstandard2.0 consumer running there) and hides the comparison behind a virtual call; a bitwise AND test compiles to a "
        + "register comparison everywhere and is never slower.";

    /// <summary>The PSH1017 rule description.</summary>
    private const string PropertyCopiesCollectionDescription =
        "A property reads like a field, so callers use it in a loop and in a condition without expecting to pay for it. One that ends in "
        + "'ToArray', 'ToList' or a clone allocates and copies the whole collection on every read, turning 'for (var i = 0; i < Items.Count; "
        + "i++) Use(Items[i]);' into a quadratic copy. Return a cached 'ReadOnlyCollection<T>' or an 'ImmutableArray<T>', or make it a "
        + "method so the cost is visible at the call site. A property that copies a genuinely small fixed-size collection can be excluded "
        + "with 'performancesharp.PSH1017.excluded_properties'.";

    /// <summary>The RedundantParamsArray rule description.</summary>
    private const string RedundantParamsArrayDescription =
        "Writing the array out by hand at a params call site allocates exactly the array the compiler would have produced anyway, and hides "
        + "which overload is being called. Passing the arguments directly lets the compiler pick the params overload — and on a call with no "
        + "arguments at all it can reuse the empty array instead of allocating a fresh one.";

    /// <summary>The PSH1019 rule description.</summary>
    private const string UseAsSpanOverRangeIndexerDescription =
        "The range indexer on an array allocates a new array and copies the elements into it. 'AsSpan(range)' and 'AsMemory(range)' "
        + "return a view over the original — no allocation, no copy — and every API that takes a span accepts one.";

    /// <summary>The PSH1020 rule description.</summary>
    private const string PreferJaggedArraysDescription =
        "The CLR gives single-dimensional arrays a fast, bounds-check-elided access path that multidimensional arrays do not get: every "
        + "'a[i, j]' goes through a slower helper. A jagged array is an array of single-dimensional arrays, so each row gets the fast path.";

    /// <summary>The PSH1021 rule description.</summary>
    private const string AvoidForcedGarbageCollectionDescription =
        "GC.Collect forces a blocking garbage collection that suspends every managed thread, and GC.WaitForPendingFinalizers blocks the "
        + "caller until the finalizer queue drains; both override the runtime's self-tuning collection heuristics and almost always lower "
        + "throughput. Let the garbage collector schedule collection itself and remove the call, keeping it only for the rare diagnostic or "
        + "benchmarking scenario that genuinely needs a deterministic collection.";

    /// <summary>Creates a Warning-severity Allocations descriptor whose help link points at the rule's docs page.</summary>
    /// <param name="id">The diagnostic id.</param>
    /// <param name="title">The rule title.</param>
    /// <param name="messageFormat">The message format.</param>
    /// <param name="description">The rule description.</param>
    /// <returns>The descriptor.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DiagnosticDescriptor Create(string id, string title, string messageFormat, string description) =>
        DescriptorFactory.Create(id, title, messageFormat, "Allocations", description);
}
