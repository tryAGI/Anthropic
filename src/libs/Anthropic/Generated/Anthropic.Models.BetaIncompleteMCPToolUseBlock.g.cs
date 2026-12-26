
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaIncompleteMCPToolUseBlock
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The input so far. It can be empty, and it can be invalid JSON.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("partial_json")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PartialJson { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("server_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ServerName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_use_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ToolUseId { get; set; }

        /// <summary>
        /// Default Value: incomplete_mcp_tool_use
        /// </summary>
        /// <default>"incomplete_mcp_tool_use"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "incomplete_mcp_tool_use";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIncompleteMCPToolUseBlock" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="partialJson">
        /// The input so far. It can be empty, and it can be invalid JSON.
        /// </param>
        /// <param name="serverName"></param>
        /// <param name="toolUseId"></param>
        /// <param name="type">
        /// Default Value: incomplete_mcp_tool_use
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIncompleteMCPToolUseBlock(
            string name,
            string partialJson,
            string serverName,
            string toolUseId,
            string type = "incomplete_mcp_tool_use")
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.PartialJson = partialJson ?? throw new global::System.ArgumentNullException(nameof(partialJson));
            this.ServerName = serverName ?? throw new global::System.ArgumentNullException(nameof(serverName));
            this.ToolUseId = toolUseId ?? throw new global::System.ArgumentNullException(nameof(toolUseId));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIncompleteMCPToolUseBlock" /> class.
        /// </summary>
        public BetaIncompleteMCPToolUseBlock()
        {
        }

    }
}