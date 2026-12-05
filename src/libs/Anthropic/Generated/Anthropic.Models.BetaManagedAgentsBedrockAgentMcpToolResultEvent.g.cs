
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Event representing the result of an MCP tool execution.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockAgentMcpToolResultEvent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"agent.mcp_tool_result"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "agent.mcp_tool_result";

        /// <summary>
        /// Unique identifier for this event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The id of the `agent.mcp_tool_use` event this result corresponds to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_tool_use_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string McpToolUseId { get; set; }

        /// <summary>
        /// The result content returned by the tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsToolResultContentBlock> Content { get; set; }

        /// <summary>
        /// Whether the tool execution resulted in an error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsError { get; set; }

        /// <summary>
        /// Timestamp when this event was processed. Null while the result is queued.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("processed_at")]
        public global::System.DateTime? ProcessedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockAgentMcpToolResultEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for this event.
        /// </param>
        /// <param name="mcpToolUseId">
        /// The id of the `agent.mcp_tool_use` event this result corresponds to.
        /// </param>
        /// <param name="content">
        /// The result content returned by the tool.
        /// </param>
        /// <param name="isError">
        /// Whether the tool execution resulted in an error.
        /// </param>
        /// <param name="processedAt">
        /// Timestamp when this event was processed. Null while the result is queued.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockAgentMcpToolResultEvent(
            string id,
            string mcpToolUseId,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsToolResultContentBlock> content,
            bool isError,
            global::System.DateTime? processedAt,
            string type = "agent.mcp_tool_result")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.McpToolUseId = mcpToolUseId ?? throw new global::System.ArgumentNullException(nameof(mcpToolUseId));
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
            this.IsError = isError;
            this.ProcessedAt = processedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockAgentMcpToolResultEvent" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockAgentMcpToolResultEvent()
        {
        }

    }
}