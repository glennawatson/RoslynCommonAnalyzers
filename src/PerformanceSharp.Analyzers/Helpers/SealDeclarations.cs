// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>What a class's declarations say about whether it can take the <c>sealed</c> modifier.</summary>
internal enum SealDeclarations
{
    /// <summary>No declaration is a class, struct, interface or record declaration in source.</summary>
    NotDeclaredInSource = 0,

    /// <summary>A declaration has a member a sealed class may not have.</summary>
    DeclaresRejectingMember = 1,

    /// <summary>The declarations allow the class to be sealed.</summary>
    Sealable = 2,
}
