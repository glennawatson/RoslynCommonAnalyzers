// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1523MethodTooLongAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the member too long rule (SST1523) across operators, accessors and local functions.</summary>
public class Sst1523MethodTooLongAnalyzerCoverageTests
{
    /// <summary>The path the analyzer config file is added at in the test workspace.</summary>
    private const string EditorConfigPath = "/.editorconfig";

    /// <summary>A configuration that lowers the member limit so short bodies exceed it.</summary>
    private const string LowLimitConfig = "root = true\n[*.cs]\nstylesharp.SST1523.max_member_lines = 2\n";

    /// <summary>A class with every member shape that can carry a body, each longer than the lowered limit.</summary>
    private const string Source = """
            public class C
            {
                public C() => _ = 0;

                public {|SST1523:C|}(int value)
                {
                    _ = value;
                    _ = value;
                }

                public static C {|SST1523:operator|} +(C left, C right)
                {
                    _ = right;
                    return left;
                }

                public static implicit {|SST1523:operator|} int(C value)
                {
                    _ = value;
                    return 0;
                }

                public int P
                {
                    {|SST1523:get|}
                    {
                        _ = 1;
                        return 1;
                    }
                }

                public int Q
                {
                    get => 1;
                    {|SST1523:init|}
                    {
                        _ = value;
                        _ = value;
                    }
                }

                public int this[int index]
                {
                    {|SST1523:get|}
                    {
                        _ = index;
                        return 1;
                    }
                }

                public event System.EventHandler E
                {
                    {|SST1523:add|}
                    {
                        _ = value;
                        _ = value;
                    }
                    {|SST1523:remove|}
                    {
                        _ = value;
                        _ = value;
                    }
                }

                public void {|SST1523:M|}()
                {
                    void {|SST1523:Local|}()
                    {
                        _ = 1;
                        _ = 2;
                    }

                    Local();
                }
            }
            """;

    /// <summary>Verifies each member shape that can carry a body is measured and named.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task EveryBodyCarryingMemberShapeIsMeasuredAsync()
    {
        var test = new Verify.Test { TestCode = Source };
        test.TestState.AnalyzerConfigFiles.Add((EditorConfigPath, LowLimitConfig));
        await test.RunAsync(CancellationToken.None);
    }
}
