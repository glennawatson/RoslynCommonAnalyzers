// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the structured-logging message template parser.</summary>
public class LogMessageTemplateCoverageTests
{
    /// <summary>Verifies templates parse to the expected placeholder count, first name and first kind.</summary>
    /// <param name="template">The template text.</param>
    /// <param name="count">The expected placeholder count.</param>
    /// <param name="firstName">The expected first placeholder name, or an empty string when none.</param>
    /// <param name="firstKind">The expected first placeholder kind name, or an empty string when none.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", 0, "", "")]
    [Arguments("plain text", 0, "", "")]
    [Arguments("{{escaped}}", 0, "", "")]
    [Arguments("a }} b", 0, "", "")]
    [Arguments("a } b", 0, "", "")]
    [Arguments("trailing }", 0, "", "")]
    [Arguments("trailing {", 0, "", "")]
    [Arguments("{unclosed", 0, "", "")]
    [Arguments("{a{b}", 1, "b", "Named")]
    [Arguments("{name_1}", 1, "name_1", "Named")]
    [Arguments("{Name}", 1, "Name", "Named")]
    [Arguments("{@name}", 1, "name", "Named")]
    [Arguments("{$name}", 1, "name", "Named")]
    [Arguments("{name,5}", 1, "name", "Named")]
    [Arguments("{name:N2}", 1, "name", "Named")]
    [Arguments("{0}", 1, "0", "Numeric")]
    [Arguments("{}", 1, "", "Malformed")]
    [Arguments("{a-b}", 1, "a-b", "Malformed")]
    [Arguments("{a~b}", 1, "a~b", "Malformed")]
    [Arguments("{@}", 1, "", "Malformed")]
    public async Task TemplatesParseToPlaceholdersAsync(string template, int count, string firstName, string firstKind)
    {
        var placeholders = LogMessageTemplate.Parse(template);

        await Assert.That(placeholders.Length).IsEqualTo(count);
        if (count == 0)
        {
            return;
        }

        await Assert.That(LogMessageTemplate.GetName(template, placeholders[0])).IsEqualTo(firstName);
        await Assert.That(placeholders[0].Kind.ToString()).IsEqualTo(firstKind);
    }

    /// <summary>Verifies names compare without regard to case and by length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NamesCompareIgnoringCaseAsync()
    {
        const string Template = "{Name} {name} {other}";
        var placeholders = LogMessageTemplate.Parse(Template);

        await Assert.That(LogMessageTemplate.NamesEqual(Template, placeholders[0], placeholders[1])).IsTrue();
        await Assert.That(LogMessageTemplate.NamesEqual(Template, placeholders[0], placeholders[2])).IsFalse();
        await Assert.That(LogMessageTemplate.NameEquals(Template, placeholders[0], "NAME")).IsTrue();
        await Assert.That(LogMessageTemplate.NameEquals(Template, placeholders[0], "names")).IsFalse();
        await Assert.That(LogMessageTemplate.NameEquals(Template, placeholders[0], "nome")).IsFalse();
        await Assert.That(LogMessageTemplate.GetText(Template, placeholders[2])).IsEqualTo("{other}");
    }
}
