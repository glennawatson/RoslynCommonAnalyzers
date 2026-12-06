// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for recognizing test attribute names, with and without the suffix.</summary>
public class TestAttributeNamesCoverageTests
{
    /// <summary>Verifies each known marker name is recognized bare and with the suffix, and unknown names are not.</summary>
    /// <param name="bareName">The attribute name without the suffix.</param>
    /// <param name="expected">Whether the name marks a test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Fact", true)]
    [Arguments("Theory", true)]
    [Arguments("Test", true)]
    [Arguments("TestCase", true)]
    [Arguments("TestCaseSource", true)]
    [Arguments("TestMethod", true)]
    [Arguments("DataTestMethod", true)]
    [Arguments("STATestMethod", true)]
    [Arguments("CulturedFact", true)]
    [Arguments("CulturedTheory", true)]
    [Arguments("SkippableFact", true)]
    [Arguments("SkippableTheory", true)]
    [Arguments("StaFact", true)]
    [Arguments("StaTheory", true)]
    [Arguments("UIFact", true)]
    [Arguments("UITheory", true)]
    [Arguments("Scenario", true)]
    [Arguments("Obsolete", false)]
    [Arguments("Serializable", false)]
    [Arguments("", false)]
    public async Task MarkerNamesAreRecognizedWithAndWithoutSuffixAsync(string bareName, bool expected)
    {
        await Assert.That(TestAttributeNames.IsTestAttributeName(bareName)).IsEqualTo(expected);
        await Assert.That(TestAttributeNames.IsTestAttributeName($"{bareName}Attribute")).IsEqualTo(expected);
        if (bareName.Length == 0)
        {
            return;
        }

        await Assert.That(TestAttributeNames.IsTestAttributeName($"#{bareName[1..]}")).IsFalse();
        await Assert.That(TestAttributeNames.IsTestAttributeName($"{bareName[..^1]}#")).IsFalse();
    }

    /// <summary>Verifies the marker table starts with the leading names and ends with the TUnit marker.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MarkerTableFollowsLeadingNamesAsync()
    {
        var names = TestAttributeNames.CreateMarkerMetadataNames("First", "Second");

        await Assert.That(names[0]).IsEqualTo("First");
        await Assert.That(names[1]).IsEqualTo("Second");
        await Assert.That(names[^1]).IsEqualTo("TUnit.Core.TestAttribute");
    }
}
