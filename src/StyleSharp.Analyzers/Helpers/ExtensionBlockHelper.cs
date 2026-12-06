// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers;

/// <summary>
/// Version-tolerant detection of C# 14 extension blocks (<c>extension(Receiver) { … }</c>). An
/// extension block parses as a <see cref="TypeDeclarationSyntax"/> whose kind is none of the standard
/// type kinds, so it is recognised structurally without naming the <c>ExtensionBlockDeclaration</c>
/// syntax kind (which does not exist on the Roslyn 4.8 floor, where the syntax cannot occur at all).
/// </summary>
internal static class ExtensionBlockHelper
{
    /// <summary>Returns whether the node is a C# 14 extension block.</summary>
    /// <param name="node">The candidate node.</param>
    /// <returns><see langword="true"/> when the node is an extension block.</returns>
    internal static bool IsExtensionBlock(SyntaxNode node) =>
        node is TypeDeclarationSyntax type
            && type.Kind() is not (
                SyntaxKind.ClassDeclaration
                or SyntaxKind.StructDeclaration
                or SyntaxKind.RecordDeclaration
                or SyntaxKind.RecordStructDeclaration
                or SyntaxKind.InterfaceDeclaration);

    /// <summary>Runs an analysis over each extension block a class declares.</summary>
    /// <param name="context">The syntax node analysis context for a class declaration.</param>
    /// <param name="analyzeBlock">Analyzes one extension block.</param>
    internal static void AnalyzeExtensionBlocks(in SyntaxNodeAnalysisContext context, ActionIn<SyntaxNodeAnalysisContext, TypeDeclarationSyntax> analyzeBlock)
    {
        foreach (var member in ((ClassDeclarationSyntax)context.Node).Members)
        {
            if (IsExtensionBlock(member))
            {
                analyzeBlock(context, (TypeDeclarationSyntax)member);
            }
        }
    }

    /// <summary>Returns the receiver type syntax of an extension block, or <see langword="null"/> when absent.</summary>
    /// <param name="extensionBlock">The extension block.</param>
    /// <returns>The receiver parameter's type syntax, or <see langword="null"/>.</returns>
    internal static TypeSyntax? ReceiverType(TypeDeclarationSyntax extensionBlock) =>
        extensionBlock.ParameterList?.Parameters is { Count: > 0 } parameters ? parameters[0].Type : null;

    /// <summary>Gets an extension block's receiver parameter when the block declares one with a written type.</summary>
    /// <param name="extensionBlock">The extension block.</param>
    /// <param name="receiver">The receiver parameter when present.</param>
    /// <param name="receiverType">The receiver's written type when present.</param>
    /// <returns><see langword="true"/> when the block declares a typed receiver.</returns>
    internal static bool TryGetReceiver(TypeDeclarationSyntax extensionBlock, out ParameterSyntax receiver, out TypeSyntax receiverType)
    {
        if (extensionBlock.ParameterList?.Parameters is { Count: > 0 } parameters && parameters[0] is { Type: { } type } first)
        {
            receiver = first;
            receiverType = type;
            return true;
        }

        receiver = null!;
        receiverType = null!;
        return false;
    }

    /// <summary>Returns the textual receiver type of an extension block, or <see langword="null"/> when absent.</summary>
    /// <param name="extensionBlock">The extension block.</param>
    /// <returns>The receiver parameter's type text (for example <c>string</c>), or <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string? ReceiverTypeText(TypeDeclarationSyntax extensionBlock) =>
        ReceiverTypeText(ReceiverType(extensionBlock));

    /// <summary>Returns the textual receiver type for a receiver type syntax.</summary>
    /// <param name="receiverType">The receiver type syntax.</param>
    /// <returns>The receiver text, or <see langword="null"/> when absent.</returns>
    internal static string? ReceiverTypeText(TypeSyntax? receiverType) =>
        receiverType switch
        {
            null => null,
            PredefinedTypeSyntax predefined => predefined.Keyword.Text,
            IdentifierNameSyntax identifier => identifier.Identifier.Text,
            _ => receiverType.ToString()
        };

    /// <summary>Returns whether an identifier name is read anywhere beneath a node.</summary>
    /// <param name="body">The node to scan.</param>
    /// <param name="name">The identifier name to look for.</param>
    /// <returns><see langword="true"/> when a token of that name appears.</returns>
    /// <remarks>
    /// A token scan rather than a semantic one: the receiver is a parameter whose name cannot be reached by
    /// anything else in the block, so a matching identifier is a read of it. The walk stops at the first hit.
    /// </remarks>
    internal static bool ReadsIdentifier(SyntaxNode body, string name)
    {
        var scan = new IdentifierReadScan(name);
        _ = DescendantTraversalHelper.VisitDescendantTokens(body, ref scan, static (in SyntaxToken token, ref IdentifierReadScan state) => state.Observe(token));
        return scan.Found;
    }

    /// <summary>Classifies simple receiver shapes that can skip broader text materialization.</summary>
    /// <param name="receiverType">The receiver type syntax.</param>
    /// <param name="shape">The simple receiver text when classified.</param>
    /// <returns><see langword="true"/> when the receiver can be classified cheaply.</returns>
    internal static bool TryClassifyReceiverShape(TypeSyntax? receiverType, out string? shape)
    {
        switch (receiverType)
        {
            case PredefinedTypeSyntax predefined:
            {
                shape = predefined.Keyword.Text;
                return true;
            }

            case IdentifierNameSyntax identifier:
            {
                shape = identifier.Identifier.ValueText;
                return true;
            }

            default:
            {
                shape = null;
                return false;
            }
        }
    }

    /// <summary>Classifies simple receiver shapes and whether they are broad receivers.</summary>
    /// <param name="receiverType">The receiver type syntax.</param>
    /// <param name="shape">The simple receiver text when classified.</param>
    /// <param name="isBroadReceiver"><see langword="true"/> when the classified receiver is broad.</param>
    /// <returns><see langword="true"/> when the receiver can be classified cheaply.</returns>
    internal static bool TryClassifyReceiver(TypeSyntax? receiverType, out string? shape, out bool isBroadReceiver)
    {
        switch (receiverType)
        {
            case PredefinedTypeSyntax predefined:
            {
                shape = predefined.Keyword.Text;
                isBroadReceiver = predefined.Keyword.IsKind(SyntaxKind.ObjectKeyword);
                return true;
            }

            case IdentifierNameSyntax identifier:
            {
                shape = identifier.Identifier.ValueText;
                isBroadReceiver = identifier.Identifier.ValueText == "dynamic";
                return true;
            }

            default:
            {
                shape = null;
                isBroadReceiver = false;
                return false;
            }
        }
    }

    /// <summary>Returns whether a receiver type is one that attaches extension members to every type.</summary>
    /// <param name="receiverType">The receiver type syntax.</param>
    /// <param name="receiverText">The display text used in the diagnostic message.</param>
    /// <returns><see langword="true"/> for <c>object</c>, <c>System.Object</c>, or <c>dynamic</c>.</returns>
    internal static bool IsBroadReceiver(TypeSyntax? receiverType, out string receiverText)
    {
        receiverText = string.Empty;
        switch (receiverType)
        {
            case null:
                return false;

            case PredefinedTypeSyntax predefined when predefined.Keyword.IsKind(SyntaxKind.ObjectKeyword):
            {
                receiverText = "object";
                return true;
            }

            case IdentifierNameSyntax identifier when identifier.Identifier.ValueText == "dynamic":
            {
                receiverText = "dynamic";
                return true;
            }

            case QualifiedNameSyntax qualified
                when qualified.Left is IdentifierNameSyntax { Identifier.ValueText: "System" }
                && qualified.Right.Identifier.ValueText == "Object":
            {
                receiverText = "System.Object";
                return true;
            }

            default:
                return false;
        }
    }

    /// <summary>
    /// Returns whether a type symbol is the compiler-generated container of a C# 14 extension block —
    /// the type that surfaces as the <see cref="ISymbol.ContainingType"/> of an extension member.
    /// On Roslyn 5+ the container reports <c>IsExtension</c>; on earlier slots it is recognised by its
    /// empty name and synthesized metadata name, since the syntax cannot occur on the 4.8 floor.
    /// </summary>
    /// <param name="type">The candidate containing type.</param>
    /// <returns><see langword="true"/> when the type is an extension-block marker type.</returns>
    internal static bool IsExtensionContainer(INamedTypeSymbol? type)
    {
#if ROSLYN_5_OR_GREATER
        return type is { IsExtension: true };
#else
        return type is { Name.Length: 0 } && IsExtensionContainerMetadataName(type.MetadataName);
#endif
    }

    /// <summary>Returns whether a synthesized metadata name marks a C# 14 extension-block container type.</summary>
    /// <param name="metadataName">The candidate metadata name.</param>
    /// <returns><see langword="true"/> for the shipped <c>&lt;&gt;E__</c> or preview <c>&lt;M&gt;$</c> prefix.</returns>
    internal static bool IsExtensionContainerMetadataName(string metadataName) =>
        metadataName.StartsWith("<>E__", StringComparison.Ordinal)
            || metadataName.StartsWith("<M>$", StringComparison.Ordinal);

    /// <summary>Returns whether the member is a classic <c>this</c>-parameter extension method.</summary>
    /// <param name="member">The member declaration.</param>
    /// <returns><see langword="true"/> when the member is a static extension method declared the pre-C#14 way.</returns>
    internal static bool IsClassicExtensionMethod(MemberDeclarationSyntax member) =>
        member is MethodDeclarationSyntax method
            && method.ParameterList.Parameters.Count > 0
            && ModifierListHelper.Contains(method.ParameterList.Parameters[0].Modifiers, SyntaxKind.ThisKeyword);

    /// <summary>Tracks whether an identifier token of a given name has been seen.</summary>
    /// <remarks>
    /// Mutable state passed by <c>ref</c> through one walk: it is never compared, never a key, and declares no
    /// equality members, since a hash taken over state the walk still changes would not survive the walk.
    /// </remarks>
    private struct IdentifierReadScan
    {
        /// <summary>The identifier name to look for.</summary>
        private readonly string _name;

        /// <summary>Whether the name has been seen.</summary>
        private bool _found;

        /// <summary>Initializes a new instance of the <see cref="IdentifierReadScan"/> struct.</summary>
        /// <param name="name">The identifier name to look for.</param>
        public IdentifierReadScan(string name)
        {
            _name = name;
            _found = false;
        }

        /// <summary>Gets a value indicating whether the name was seen.</summary>
        public readonly bool Found => _found;

        /// <summary>Observes one token and returns whether scanning should continue.</summary>
        /// <param name="token">The token.</param>
        /// <returns><see langword="false"/> once the name has been seen.</returns>
        public bool Observe(in SyntaxToken token)
        {
            if (!token.IsKind(SyntaxKind.IdentifierToken) || !string.Equals(token.ValueText, _name, StringComparison.Ordinal))
            {
                return true;
            }

            _found = true;
            return false;
        }
    }
}
