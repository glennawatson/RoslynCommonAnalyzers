// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Fuzzes the SES1601 to SES1605 AI trust boundary analyzers with generated programs.</summary>
/// <remarks>
/// The fuzz compilation references only the .NET platform, so the Microsoft.Extensions.AI, Semantic Kernel and
/// Model Context Protocol types these rules look for are absent. The snippets use look-alike types with the same
/// member names, which exercises the early exits and the shapes the rules must ignore.
/// </remarks>
public class AiRulesSes1601ToSes1605FuzzTests
{
    /// <summary>The analyzers under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Ses1601NonConstantSystemPromptAnalyzer),
            typeof(Ses1602ModelOutputToDangerousSinkAnalyzer),
            typeof(Ses1603NonDestructiveToolMutationAnalyzer),
            typeof(Ses1604PromptTemplateContentEncodingDisabledAnalyzer),
            typeof(Ses1605SensitiveAiTelemetryAnalyzer),
        ],
        []);

    /// <summary>Class members aimed at SES1601 to SES1605.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public sealed class ChatMessage#
        {
            public ChatMessage#(string role, string text)
            {
                Role = role;
                Text = text;
            }

            public string Role { get; }

            public string Text { get; }
        }

        public ChatMessage# SystemFromInput#(string input) => new ChatMessage#("system", input);

        public ChatMessage# SystemFromInterpolation#(string input) => new ChatMessage#("system", $"Answer about {input}");

        public ChatMessage# SystemConstant#() => new ChatMessage#("system", "Summarize the supplied text.");

        public ChatMessage# UserFromInput#(string input) => new ChatMessage#("user", input);
        """,
        """
        private const string Instructions# = "Be brief.";

        public sealed class ChatHistory#
        {
            public void AddSystemMessage(string content)
            {
            }

            public void AddMessage(string role, string content)
            {
            }
        }

        public void ConstantInstructions#(ChatHistory# history) => history.AddSystemMessage(Instructions#);

        public void DynamicInstructions#(ChatHistory# history, string input) => history.AddSystemMessage(input);

        public void LocalInstructions#(ChatHistory# history)
        {
            var template = "Looks constant but is a variable";
            history.AddSystemMessage(template);
        }

        public void RoleInstructions#(ChatHistory# history, string role, string input) => history.AddMessage(role, input);
        """,
        """
        public sealed class ChatResponse#
        {
            public string Text { get; set; } = string.Empty;
        }

        public void WriteToResponsePath#(ChatResponse# response) => File.WriteAllText(response.Text, "Result");

        public void WriteResponseAsContent#(ChatResponse# response) => File.WriteAllText("result.txt", response.Text);

        public void StartResponseCommand#(ChatResponse# response) => System.Diagnostics.Process.Start(response.Text);

        public void StartResponseArguments#(ChatResponse# response) => System.Diagnostics.Process.Start("tool", response.Text);

        public void AssignResponseFileName#(ChatResponse# response)
        {
            var info = new System.Diagnostics.ProcessStartInfo { FileName = response.Text, Arguments = response.Text };
            info.FileName = response.Text;
        }

        public string ReadResponseLocal#(ChatResponse# response)
        {
            var path = response.Text;
            return File.ReadAllText(path);
        }

        public string ReadResponseSeparated#(ChatResponse# response)
        {
            var path = response.Text;
            Console.WriteLine(path);
            return File.ReadAllText(path);
        }

        public void LogResponse#(ChatResponse# response) => Console.WriteLine(response.Text);
        """,
        """
        public sealed class McpServerTool#Attribute : Attribute
        {
            public bool ReadOnly { get; set; }

            public bool Destructive { get; set; }
        }

        [McpServerTool#(ReadOnly = true)]
        public void ReadOnlyDelete#(string path) => File.Delete(path);

        [McpServerTool#(Destructive = false)]
        public void NonDestructiveWrite#(string path) => File.WriteAllText(path, "changed");

        [McpServerTool#(ReadOnly = false, Destructive = true)]
        public void DeclaredDestructive#(string path) => Directory.Delete(path);

        [McpServerTool#]
        public void NoClaim#(string path) => File.Delete(path);

        [McpServerTool#(ReadOnly = true)]
        public int ReadOnlyRead#(string path) => File.ReadAllText(path).Length;

        [McpServerTool#(ReadOnly = true)]
        public void ReadOnlyProcess#(string name) => System.Diagnostics.Process.Start(name);

        public void NotATool#(string path) => File.Delete(path);
        """,
        """
        public sealed class DerivedTool#Attribute : Attribute
        {
            public bool ReadOnly { get; set; }
        }

        [DerivedTool#(ReadOnly = true)]
        public async Task ReadOnlyAsync#(string path) => await File.WriteAllTextAsync(path, "changed", CancellationToken.None);
        """,
        """
        public sealed class PromptTemplateConfig#
        {
            public bool AllowDangerouslySetContent { get; set; }
        }

        public void DisableEncoding#(PromptTemplateConfig# config) => config.AllowDangerouslySetContent = true;

        public PromptTemplateConfig# DisableInInitializer#() => new PromptTemplateConfig# { AllowDangerouslySetContent = true };

        public void KeepEncoding#(PromptTemplateConfig# config) => config.AllowDangerouslySetContent = false;

        public void DynamicEncoding#(PromptTemplateConfig# config, bool allow) => config.AllowDangerouslySetContent = allow;
        """,
        """
        private const bool Sensitive# = true;

        public sealed class OpenTelemetryChatClient#
        {
            public bool EnableSensitiveData { get; set; }
        }

        public void EnableTelemetry#(OpenTelemetryChatClient# client) => client.EnableSensitiveData = true;

        public void EnableConstantTelemetry#(OpenTelemetryChatClient# client) => client.EnableSensitiveData = Sensitive#;

        public OpenTelemetryChatClient# EnableInInitializer#() => new OpenTelemetryChatClient# { EnableSensitiveData = true };

        public void DisableTelemetry#(OpenTelemetryChatClient# client) => client.EnableSensitiveData = false;

        public void Configure#(Action<OpenTelemetryChatClient#> configure) => configure(new OpenTelemetryChatClient#());

        public void ConfigureLambda#() => Configure#(client => client.EnableSensitiveData = true);
        """,
    ];

    /// <summary>Statements aimed at SES1601 to SES1605.</summary>
    private static readonly string[] Statements =
    [
        "var message# = new KeyValuePair<string, string>(\"system\", s);",
        "var info# = new System.Diagnostics.ProcessStartInfo { FileName = s, Arguments = $\"--input {s}\" };",
        "File.WriteAllText(s, \"Result\");",
        "var path# = s;\nvar text# = File.Exists(path#) ? File.ReadAllText(path#) : string.Empty;",
        "var prompt# = $\"You are an assistant. Question: {s}\";",
        "var flags# = new Dictionary<string, bool> { [\"AllowDangerouslySetContent\"] = true, [\"EnableSensitiveData\"] = a > 0 };",
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
