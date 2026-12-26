
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Resolved `agent` definition for a `session` on Amazon Bedrock. Snapshot of the `agent` at `session` creation time.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockSessionAgent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"agent"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "agent";

        /// <summary>
        /// Unique identifier of the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Version of the agent the session was created from.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Version { get; set; }

        /// <summary>
        /// Human-readable name of the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Description of what the agent does. Null if unset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Model the agent uses.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsModelConfig Model { get; set; }

        /// <summary>
        /// System prompt. Null if unset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system")]
        public string? System { get; set; }

        /// <summary>
        /// Tool configurations available to the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockAgentTool> Tools { get; set; }

        /// <summary>
        /// MCP servers the agent connects to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_servers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsGatewayMCPServer> McpServers { get; set; }

        /// <summary>
        /// Folders of skills available to the agent, with `{session_id}` filled in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skills")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsSandboxSkill> Skills { get; set; }

        /// <summary>
        /// Resolved multiagent orchestration configuration. Null when the agent is single-threaded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("multiagent")]
        public global::Anthropic.BetaManagedAgentsBedrockSessionMultiagent? Multiagent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionAgent" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the agent.
        /// </param>
        /// <param name="version">
        /// Version of the agent the session was created from.
        /// </param>
        /// <param name="name">
        /// Human-readable name of the agent.
        /// </param>
        /// <param name="model">
        /// Model the agent uses.
        /// </param>
        /// <param name="tools">
        /// Tool configurations available to the agent.
        /// </param>
        /// <param name="mcpServers">
        /// MCP servers the agent connects to.
        /// </param>
        /// <param name="skills">
        /// Folders of skills available to the agent, with `{session_id}` filled in.
        /// </param>
        /// <param name="description">
        /// Description of what the agent does. Null if unset.
        /// </param>
        /// <param name="system">
        /// System prompt. Null if unset.
        /// </param>
        /// <param name="multiagent">
        /// Resolved multiagent orchestration configuration. Null when the agent is single-threaded.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockSessionAgent(
            string id,
            int version,
            string name,
            global::Anthropic.BetaManagedAgentsModelConfig model,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockAgentTool> tools,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsGatewayMCPServer> mcpServers,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsSandboxSkill> skills,
            string? description,
            string? system,
            global::Anthropic.BetaManagedAgentsBedrockSessionMultiagent? multiagent,
            string type = "agent")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Version = version;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.System = system;
            this.Tools = tools ?? throw new global::System.ArgumentNullException(nameof(tools));
            this.McpServers = mcpServers ?? throw new global::System.ArgumentNullException(nameof(mcpServers));
            this.Skills = skills ?? throw new global::System.ArgumentNullException(nameof(skills));
            this.Multiagent = multiagent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionAgent" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockSessionAgent()
        {
        }

    }
}