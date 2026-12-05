
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Reference to an `agent` plus optional configuration overrides. Each provided field replaces the agent's value for this session; the agent resource is unchanged.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockAgentWithOverridesParams
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"agent_with_overrides"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "agent_with_overrides";

        /// <summary>
        /// The `agent` ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The specific `agent` version to use. Omit, or send null, to use the latest version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public int? Version { get; set; }

        /// <summary>
        /// Replacement model. Amazon Bedrock takes an inference profile ID, such as `us.anthropic.claude-sonnet-5-5`. The prefix of the ID, such as `us.`, `eu.` or `global.`, decides where the model runs. Amazon Bedrock refuses these with a 400 error: a Claude model name (`claude-sonnet-5-5`), an ID with no geography prefix (`anthropic.claude-sonnet-5-5`) and an inference profile ARN. Send the inference profile ID as a string, or as `id` in an object. Omit to use the agent's model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsBedrockModelParamsJsonConverter))]
        public global::Anthropic.BetaManagedAgentsBedrockModelParams? Model { get; set; }

        /// <summary>
        /// Replacement system prompt. Up to 100,000 characters. Set to null to clear the agent's system prompt; omit to preserve it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system")]
        public string? System { get; set; }

        /// <summary>
        /// Replacement tool list. Full replacement: the provided array becomes the tool configuration. Send an empty array or null to clear; omit to preserve the agent's tools. Maximum 128. `web_fetch` and `web_search` are not supported on Amazon Bedrock: a `configs` entry that names either fails with a 400 error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockAgentToolParams>? Tools { get; set; }

        /// <summary>
        /// Replacement MCP server list. Full replacement: the provided array becomes the MCP servers. Send an empty array or null to clear; omit to preserve the agent's servers. Maximum 20.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_servers")]
        public global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsGatewayMCPServerParams>? McpServers { get; set; }

        /// <summary>
        /// Replacement list of skills folders. Full replacement: the provided array becomes the skills. Send an empty array or null to clear; omit to preserve the agent's skills. Maximum 20.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skills")]
        public global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsSandboxSkillParams>? Skills { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockAgentWithOverridesParams" /> class.
        /// </summary>
        /// <param name="id">
        /// The `agent` ID.
        /// </param>
        /// <param name="version">
        /// The specific `agent` version to use. Omit, or send null, to use the latest version.
        /// </param>
        /// <param name="model">
        /// Replacement model. Amazon Bedrock takes an inference profile ID, such as `us.anthropic.claude-sonnet-5-5`. The prefix of the ID, such as `us.`, `eu.` or `global.`, decides where the model runs. Amazon Bedrock refuses these with a 400 error: a Claude model name (`claude-sonnet-5-5`), an ID with no geography prefix (`anthropic.claude-sonnet-5-5`) and an inference profile ARN. Send the inference profile ID as a string, or as `id` in an object. Omit to use the agent's model.
        /// </param>
        /// <param name="system">
        /// Replacement system prompt. Up to 100,000 characters. Set to null to clear the agent's system prompt; omit to preserve it.
        /// </param>
        /// <param name="tools">
        /// Replacement tool list. Full replacement: the provided array becomes the tool configuration. Send an empty array or null to clear; omit to preserve the agent's tools. Maximum 128. `web_fetch` and `web_search` are not supported on Amazon Bedrock: a `configs` entry that names either fails with a 400 error.
        /// </param>
        /// <param name="mcpServers">
        /// Replacement MCP server list. Full replacement: the provided array becomes the MCP servers. Send an empty array or null to clear; omit to preserve the agent's servers. Maximum 20.
        /// </param>
        /// <param name="skills">
        /// Replacement list of skills folders. Full replacement: the provided array becomes the skills. Send an empty array or null to clear; omit to preserve the agent's skills. Maximum 20.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockAgentWithOverridesParams(
            string id,
            int? version,
            global::Anthropic.BetaManagedAgentsBedrockModelParams? model,
            string? system,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockAgentToolParams>? tools,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsGatewayMCPServerParams>? mcpServers,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsSandboxSkillParams>? skills,
            string type = "agent_with_overrides")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Version = version;
            this.Model = model;
            this.System = system;
            this.Tools = tools;
            this.McpServers = mcpServers;
            this.Skills = skills;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockAgentWithOverridesParams" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockAgentWithOverridesParams()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaManagedAgentsBedrockAgentWithOverridesParams"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaManagedAgentsBedrockAgentWithOverridesParams FromId(string id)
        {
            return new BetaManagedAgentsBedrockAgentWithOverridesParams
            {
                Id = id,
            };
        }

    }
}