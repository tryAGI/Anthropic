
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Parameters for confirming or denying a tool execution request.
    /// </summary>
    public sealed partial class BetaManagedAgentsUserToolConfirmationEventParams
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"user.tool_confirmation"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user.tool_confirmation";

        /// <summary>
        /// The id of the `agent.tool_use`, `agent.mcp_tool_use` or `agent.custom_tool_use` event this confirmation answers. That event has `evaluated_permission` `ask`. Answer as soon as it arrives. A `session.status_idle` [event's](https://platform.claude.com/docs/en/api/beta/sessions/events/list#beta_managed_agents_session_requires_action.event_ids) `stop_reason.event_ids` field can also list the id, but that event can come much later, or never.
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
        /// Optional message providing context for a 'deny' decision. Only allowed when result is 'deny'.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deny_message")]
        public string? DenyMessage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsUserToolConfirmationEventParams" /> class.
        /// </summary>
        /// <param name="toolUseId">
        /// The id of the `agent.tool_use`, `agent.mcp_tool_use` or `agent.custom_tool_use` event this confirmation answers. That event has `evaluated_permission` `ask`. Answer as soon as it arrives. A `session.status_idle` [event's](https://platform.claude.com/docs/en/api/beta/sessions/events/list#beta_managed_agents_session_requires_action.event_ids) `stop_reason.event_ids` field can also list the id, but that event can come much later, or never.
        /// </param>
        /// <param name="result">
        /// The confirmation result: 'allow' or 'deny'.
        /// </param>
        /// <param name="denyMessage">
        /// Optional message providing context for a 'deny' decision. Only allowed when result is 'deny'.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsUserToolConfirmationEventParams(
            string toolUseId,
            global::Anthropic.BetaManagedAgentsUserToolConfirmationResult result,
            string? denyMessage,
            string type = "user.tool_confirmation")
        {
            this.Type = type;
            this.ToolUseId = toolUseId ?? throw new global::System.ArgumentNullException(nameof(toolUseId));
            this.Result = result;
            this.DenyMessage = denyMessage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsUserToolConfirmationEventParams" /> class.
        /// </summary>
        public BetaManagedAgentsUserToolConfirmationEventParams()
        {
        }

    }
}