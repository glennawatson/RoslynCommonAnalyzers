// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic arms of the language-style code fix.</summary>
public class LanguageStyleCodeFixProviderCoverageTests
{
    /// <summary>Verifies diagnostics whose shape has changed register no fix for any language-style id.</summary>
    /// <param name="id">The diagnostic id.</param>
    /// <param name="body">The method body.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("SST1193", "var x = new C(); return null;", "new C()")]
    [Arguments("SST1194", "var x = new C(); return null;", "new C()")]
    [Arguments("SST1193", "return null;", "return")]
    [Arguments("SST1195", "return null;", "null")]
    [Arguments("SST1196", "return null;", "null")]
    [Arguments("SST1195", "object a = null; object b = null; return a == null ? null : b;", "a == null ? null : b")]
    [Arguments("SST1195", "object a = null; object bb = null; return a == null ? null : bb;", "a == null ? null : bb")]
    [Arguments("SST1196", "object a = null; object b = null; return a == null ? null : b;", "a == null ? null : b")]
    [Arguments("SST1196", "C a = null; C b = null; return a == null ? null : b.P;", "a == null ? null : b.P")]
    [Arguments("SST1196", "C a = null; C b = null; return a == null ? a : a.P;", "a == null ? a : a.P")]
    [Arguments("SST1197", "return null;", "return")]
    [Arguments("SST1197", "bool a = true; if (a) { return null; } var q = 1; return null;", "if (a)")]
    [Arguments("SST1198", "bool a = true; object q; if (a) { q = null; }", "if (a)")]
    [Arguments("SST1198", "bool a = true; object q; if (a) { M(); } else { M(); }", "if (a)")]
    [Arguments("SST1199", "object x = null; return x.Name;", "x.Name")]
    [Arguments("SST1199", "return typeof(C).FullName;", "typeof(C).FullName")]
    [Arguments("SST9999", "return null;", "return")]
    public async Task StaleShapeRegistersNoFixAsync(string id, string body, string target)
    {
        var source = $"class C {{ object M() {{ {body} }} }}";
        await StaleDiagnosticCodeFixHarness.AssertNoActionAsync<LanguageStyleCodeFixProvider>(source, id, target);
    }
}
