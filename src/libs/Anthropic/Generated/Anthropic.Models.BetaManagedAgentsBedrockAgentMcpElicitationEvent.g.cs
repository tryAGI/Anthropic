
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An MCP server needs a person to act before it can finish a tool call, for example to sign in or give consent at a link. MCP calls this an elicitation. The person is the one who signed in through an identity provider and created the session: the `person_actor` in the session's `created_by`. The service sends this event only on a session that a person created and whose agent names a gateway that takes the person's token. On any other session, for example one whose `created_by` is a `role_actor`, a tool call whose MCP server asks ends with an error result.<br/>
    /// Show the request to the person, then send a `user.mcp_elicitation_response` event. Until then, or until a `user.interrupt` reaches the thread, the call waits. Such an interrupt ends the tool call with an error result, and the service applies no answer after it. The wait has no default answer and no time limit, but you can answer only while the session accepts events: a terminated or archived session accepts none. If the person needs a new link, send `accept`. A new link comes only if the MCP server asks again.<br/>
    /// Act on this event when it arrives. Do not wait for `session.status_idle`, which comes only when every thread is idle. The `session.thread_status_idle` event of the waiting thread has `stop_reason.type` `requires_action`, and its `stop_reason.event_ids` holds this event's id.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockAgentMcpElicitationEvent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"agent.mcp_elicitation"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "agent.mcp_elicitation";

        /// <summary>
        /// Identifier for this event. A child thread's event has two copies, one in each stream, with the same id. A `user.mcp_elicitation_response` names it in `mcp_elicitation_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Timestamp when this event was processed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("processed_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ProcessedAt { get; set; }

        /// <summary>
        /// The id of the `agent.mcp_tool_use` event of the waiting call. That event has the tool's name. If a child thread made the call, that event may be in the child thread's stream and not in the primary thread's stream. On the primary thread's copy of this event, `session_thread_id` names that thread.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_tool_use_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string McpToolUseId { get; set; }

        /// <summary>
        /// Name of the MCP server that asks. It is the same name as on the `agent.mcp_tool_use` event of the waiting call, and it names an entry of `mcp_servers` on the agent whose thread made the call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_server_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string McpServerName { get; set; }

        /// <summary>
        /// What the MCP server asks the person to do.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsBedrockMcpElicitationRequestJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsBedrockMcpElicitationRequest Request { get; set; }

        /// <summary>
        /// The id of the child thread that made the call. It has a value only on the copy of this event in the primary thread's stream. Null on the child thread's own stream, and when the primary thread made the call. Both copies have the same `id`, so answer once.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_thread_id")]
        public string? SessionThreadId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockAgentMcpElicitationEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// Identifier for this event. A child thread's event has two copies, one in each stream, with the same id. A `user.mcp_elicitation_response` names it in `mcp_elicitation_id`.
        /// </param>
        /// <param name="processedAt">
        /// Timestamp when this event was processed.
        /// </param>
        /// <param name="mcpToolUseId">
        /// The id of the `agent.mcp_tool_use` event of the waiting call. That event has the tool's name. If a child thread made the call, that event may be in the child thread's stream and not in the primary thread's stream. On the primary thread's copy of this event, `session_thread_id` names that thread.
        /// </param>
        /// <param name="mcpServerName">
        /// Name of the MCP server that asks. It is the same name as on the `agent.mcp_tool_use` event of the waiting call, and it names an entry of `mcp_servers` on the agent whose thread made the call.
        /// </param>
        /// <param name="request">
        /// What the MCP server asks the person to do.
        /// </param>
        /// <param name="sessionThreadId">
        /// The id of the child thread that made the call. It has a value only on the copy of this event in the primary thread's stream. Null on the child thread's own stream, and when the primary thread made the call. Both copies have the same `id`, so answer once.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockAgentMcpElicitationEvent(
            string id,
            global::System.DateTime processedAt,
            string mcpToolUseId,
            string mcpServerName,
            global::Anthropic.BetaManagedAgentsBedrockMcpElicitationRequest request,
            string? sessionThreadId,
            string type = "agent.mcp_elicitation")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ProcessedAt = processedAt;
            this.McpToolUseId = mcpToolUseId ?? throw new global::System.ArgumentNullException(nameof(mcpToolUseId));
            this.McpServerName = mcpServerName ?? throw new global::System.ArgumentNullException(nameof(mcpServerName));
            this.Request = request;
            this.SessionThreadId = sessionThreadId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockAgentMcpElicitationEvent" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockAgentMcpElicitationEvent()
        {
        }

    }
}