// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the configured logger field name list.</summary>
public class LoggerMemberNamingOptionsCoverageTests
{
    /// <summary>The key that overrides the accepted logger field names.</summary>
    private const string FieldNameKey = "stylesharp.SST2601.fieldname";

    /// <summary>Verifies the preferred name is the first token whatever separator or padding surrounds it.</summary>
    /// <param name="configured">The configured list, or <see langword="null"/> when unset.</param>
    /// <param name="expected">The expected preferred name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, "_logger")]
    [Arguments("", "_logger")]
    [Arguments("_log", "_log")]
    [Arguments(",_log", "_log")]
    [Arguments(";_log", "_log")]
    [Arguments(" _log", "_log")]
    [Arguments("\t_log", "_log")]
    [Arguments("_log,_other", "_log")]
    [Arguments("_log;_other", "_log")]
    [Arguments("_log _other", "_log")]
    [Arguments("_log\t_other", "_log")]
    [Arguments("_log\n_other", "_log\n_other")]
    [Arguments(", ;\t", "_logger")]
    public async Task PreferredNameIsTheFirstTokenAsync(string? configured, string expected)
    {
        var options = Create(configured);

        await Assert.That(LoggerMemberNamingOptions.PreferredInstanceName(options)).IsEqualTo(expected);
    }

    /// <summary>Verifies a name is accepted only when it is in the configured list, or the default list when unset.</summary>
    /// <param name="configured">The configured list, or <see langword="null"/> when unset.</param>
    /// <param name="name">The member name.</param>
    /// <param name="expected">Whether the name is accepted.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, "_logger", true)]
    [Arguments(null, "_log", true)]
    [Arguments(null, "_other", false)]
    [Arguments("", "_logger", true)]
    [Arguments("_other;_third", "_third", true)]
    [Arguments("_other;_third", "_logger", false)]
    public async Task AcceptedNamesFollowTheConfiguredListAsync(string? configured, string name, bool expected)
    {
        var options = Create(configured);

        await Assert.That(LoggerMemberNamingOptions.IsAcceptedInstanceName(options, name)).IsEqualTo(expected);
    }

    /// <summary>Builds options holding the configured field name list.</summary>
    /// <param name="configured">The configured list, or <see langword="null"/> when unset.</param>
    /// <returns>The analyzer config options.</returns>
    private static Microsoft.CodeAnalysis.Diagnostics.AnalyzerConfigOptions Create(string? configured)
    {
        var values = new Dictionary<string, string>();
        if (configured is not null)
        {
            values[FieldNameKey] = configured;
        }

        return new Batch08DictionaryOptionsProvider(values).Options;
    }
}
