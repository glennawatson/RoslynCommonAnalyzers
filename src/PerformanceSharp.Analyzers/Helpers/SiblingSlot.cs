// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>One argument slot of a bound method, and the type of the value a rule wants to pass there instead.</summary>
/// <param name="Method">The bound method.</param>
/// <param name="Index">The parameter position.</param>
/// <param name="ValueType">The type of the value to pass directly, or <see langword="null"/> when the rule's replacement type is fixed.</param>
internal readonly record struct SiblingSlot(IMethodSymbol Method, int Index, ITypeSymbol? ValueType);
