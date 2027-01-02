
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A tool confirmation event that approves or denies a pending tool execution.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockUserToolConfirmationEvent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"user.tool_confirmation"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user.tool_confirmation";

        /// <summary>
        /// Unique identifier for this event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The id of the `agent.tool_use`, `agent.mcp_tool_use` or `agent.custom_tool_use` event this confirmation answers. That event has `evaluated_permission` `ask`. A `session.status_idle` event's `stop_reason.event_ids` field can also list the id, but that event can come much later, or never.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_use_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ToolUseId { get; set; }

        /// <summary>
        /// The confirmation result: 'allow' or 'deny'.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("result")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsUserToolConfirmationResultJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsUserToolConfirmationResult Result { get; set; }

        /// <summary>
        /// Message providing context for a 'deny' decision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deny_message")]
        public string? DenyMessage { get; set; }

        /// <summary>
        /// Timestamp when the confirmation was processed. Omitted while the event is queued.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("processed_at")]
        public global::System.DateTime? ProcessedAt { get; set; }

        /// <summary>
        /// Set by the server to the subagent thread this confirmation was routed to. Omitted when it was routed to the primary thread.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_thread_id")]
        public string? SessionThreadId { get; set; }

        /// <summary>
        /// The caller that sent this event. Null when no sender was recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sent_by")]
        public global::Anthropic.BetaManagedAgentsCallerIdentity? SentBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserToolConfirmationEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for this event.
        /// </param>
        /// <param name="toolUseId">
        /// The id of the `agent.tool_use`, `agent.mcp_tool_use` or `agent.custom_tool_use` event this confirmation answers. That event has `evaluated_permission` `ask`. A `session.status_idle` event's `stop_reason.event_ids` field can also list the id, but that event can come much later, or never.
        /// </param>
        /// <param name="result">
        /// The confirmation result: 'allow' or 'deny'.
        /// </param>
        /// <param name="denyMessage">
        /// Message providing context for a 'deny' decision.
        /// </param>
        /// <param name="processedAt">
        /// Timestamp when the confirmation was processed. Omitted while the event is queued.
        /// </param>
        /// <param name="sessionThreadId">
        /// Set by the server to the subagent thread this confirmation was routed to. Omitted when it was routed to the primary thread.
        /// </param>
        /// <param name="sentBy">
        /// The caller that sent this event. Null when no sender was recorded.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockUserToolConfirmationEvent(
            string id,
            string toolUseId,
            global::Anthropic.BetaManagedAgentsUserToolConfirmationResult result,
            string? denyMessage,
            global::System.DateTime? processedAt,
            string? sessionThreadId,
            global::Anthropic.BetaManagedAgentsCallerIdentity? sentBy,
            string type = "user.tool_confirmation")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ToolUseId = toolUseId ?? throw new global::System.ArgumentNullException(nameof(toolUseId));
            this.Result = result;
            this.DenyMessage = denyMessage;
            this.ProcessedAt = processedAt;
            this.SessionThreadId = sessionThreadId;
            this.SentBy = sentBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserToolConfirmationEvent" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockUserToolConfirmationEvent()
        {
        }

    }
}