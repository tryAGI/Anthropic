
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Event emitted when the agent calls a custom tool. When `evaluated_permission` is present, act on it as soon as this event arrives, without waiting for `session.status_idle`: on `allow`, run the tool and send `user.custom_tool_result`; on `ask`, send `user.tool_confirmation`; on `deny`, do not run the tool. The session stays `running` while it has other work to do, so an idle event for this call can come much later, or never. When `evaluated_permission` is absent, no decision is shown and the server may have refused the call: run it only once a `session.status_idle` lists its id in `stop_reason.event_ids`, even if that takes a long time or never happens. In either case, the server can close a call before the client answers it, for example at an interrupt: a result for this event's id that the client did not send then appears on the thread that made the call. The call is then over: do not start the tool, stop it if it is running, and send nothing more for this id.
    /// </summary>
    public sealed partial class BetaManagedAgentsAgentCustomToolUseEvent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"agent.custom_tool_use"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "agent.custom_tool_use";

        /// <summary>
        /// Unique identifier for this event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Name of the custom tool being called.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Input parameters for the tool call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsStruct Input { get; set; }

        /// <summary>
        /// Timestamp when this tool use was processed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("processed_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ProcessedAt { get; set; }

        /// <summary>
        /// When set, this event was cross-posted from a subagent's thread to surface its custom tool use on the primary thread's stream. Empty on the thread's own events. Informational only: the server routes the matching `user.custom_tool_result` by `custom_tool_use_id`, so clients do not send it back.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_thread_id")]
        public string? SessionThreadId { get; set; }

        /// <summary>
        /// The server's permission decision for this call. allow: the call waits for the client to run the tool and send `user.custom_tool_result`. ask: the call waits for a `user.tool_confirmation` naming this event's id; if the client allows the call, it then runs the tool and sends `user.custom_tool_result` for the same id, and no new `agent.custom_tool_use` event comes for it. deny: the call is not for the client to run; the server closes it with an error result itself, and any result the client sends for this id has no effect. Can be absent, for example on events recorded before custom tools carried a permission policy. An absent value is not a decision, and the server may have refused the call: run such a call only once a `session.status_idle` lists its id in `stop_reason.event_ids`. If `evaluated_permission` is present, do not wait for an idle event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluated_permission")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsAgentEvaluatedPermissionJsonConverter))]
        public global::Anthropic.BetaManagedAgentsAgentEvaluatedPermission? EvaluatedPermission { get; set; }

        /// <summary>
        /// Which resolved permission_policy produced evaluated_permission: always_allow, always_ask, or auto (with the server's per-invocation judgement). Absent when evaluated_permission is absent, and when the server refused the call before any policy applied (for example, the tool was removed from the session); such a refusal has evaluated_permission deny.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsAgentToolEvaluationJsonConverter))]
        public global::Anthropic.BetaManagedAgentsAgentToolEvaluation? Evaluation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsAgentCustomToolUseEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for this event.
        /// </param>
        /// <param name="name">
        /// Name of the custom tool being called.
        /// </param>
        /// <param name="input">
        /// Input parameters for the tool call.
        /// </param>
        /// <param name="processedAt">
        /// Timestamp when this tool use was processed.
        /// </param>
        /// <param name="sessionThreadId">
        /// When set, this event was cross-posted from a subagent's thread to surface its custom tool use on the primary thread's stream. Empty on the thread's own events. Informational only: the server routes the matching `user.custom_tool_result` by `custom_tool_use_id`, so clients do not send it back.
        /// </param>
        /// <param name="evaluatedPermission">
        /// The server's permission decision for this call. allow: the call waits for the client to run the tool and send `user.custom_tool_result`. ask: the call waits for a `user.tool_confirmation` naming this event's id; if the client allows the call, it then runs the tool and sends `user.custom_tool_result` for the same id, and no new `agent.custom_tool_use` event comes for it. deny: the call is not for the client to run; the server closes it with an error result itself, and any result the client sends for this id has no effect. Can be absent, for example on events recorded before custom tools carried a permission policy. An absent value is not a decision, and the server may have refused the call: run such a call only once a `session.status_idle` lists its id in `stop_reason.event_ids`. If `evaluated_permission` is present, do not wait for an idle event.
        /// </param>
        /// <param name="evaluation">
        /// Which resolved permission_policy produced evaluated_permission: always_allow, always_ask, or auto (with the server's per-invocation judgement). Absent when evaluated_permission is absent, and when the server refused the call before any policy applied (for example, the tool was removed from the session); such a refusal has evaluated_permission deny.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsAgentCustomToolUseEvent(
            string id,
            string name,
            global::Anthropic.BetaManagedAgentsStruct input,
            global::System.DateTime processedAt,
            string? sessionThreadId,
            global::Anthropic.BetaManagedAgentsAgentEvaluatedPermission? evaluatedPermission,
            global::Anthropic.BetaManagedAgentsAgentToolEvaluation? evaluation,
            string type = "agent.custom_tool_use")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Input = input ?? throw new global::System.ArgumentNullException(nameof(input));
            this.ProcessedAt = processedAt;
            this.SessionThreadId = sessionThreadId;
            this.EvaluatedPermission = evaluatedPermission;
            this.Evaluation = evaluation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsAgentCustomToolUseEvent" /> class.
        /// </summary>
        public BetaManagedAgentsAgentCustomToolUseEvent()
        {
        }

    }
}