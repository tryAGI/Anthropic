
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An answer to an `agent.mcp_elicitation`, as the service returns it. The event list holds only the answer that the service applied. The response to your send-events request holds this event for every answer, even for an answer that the service did not apply.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockUserMcpElicitationResponseEvent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"user.mcp_elicitation_response"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user.mcp_elicitation_response";

        /// <summary>
        /// Unique identifier for this event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Timestamp when the service applied the answer. Null until then, so it is always null in the response to your send-events request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("processed_at")]
        public global::System.DateTime? ProcessedAt { get; set; }

        /// <summary>
        /// The id of the `agent.mcp_elicitation` event that this answers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_elicitation_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string McpElicitationId { get; set; }

        /// <summary>
        /// The answer. More types can be added: if you read a type that you do not recognize, treat the elicitation as answered.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsBedrockMcpElicitationResponseJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsBedrockMcpElicitationResponse Response { get; set; }

        /// <summary>
        /// The id of the child thread that waited. Null if the primary thread made the call. It can also be null in the response to your send-events request, for an answer that the service did not apply. This event is in the primary thread's stream.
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
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserMcpElicitationResponseEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for this event.
        /// </param>
        /// <param name="mcpElicitationId">
        /// The id of the `agent.mcp_elicitation` event that this answers.
        /// </param>
        /// <param name="response">
        /// The answer. More types can be added: if you read a type that you do not recognize, treat the elicitation as answered.
        /// </param>
        /// <param name="processedAt">
        /// Timestamp when the service applied the answer. Null until then, so it is always null in the response to your send-events request.
        /// </param>
        /// <param name="sessionThreadId">
        /// The id of the child thread that waited. Null if the primary thread made the call. It can also be null in the response to your send-events request, for an answer that the service did not apply. This event is in the primary thread's stream.
        /// </param>
        /// <param name="sentBy">
        /// The caller that sent this event. Null when no sender was recorded.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockUserMcpElicitationResponseEvent(
            string id,
            string mcpElicitationId,
            global::Anthropic.BetaManagedAgentsBedrockMcpElicitationResponse response,
            global::System.DateTime? processedAt,
            string? sessionThreadId,
            global::Anthropic.BetaManagedAgentsCallerIdentity? sentBy,
            string type = "user.mcp_elicitation_response")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ProcessedAt = processedAt;
            this.McpElicitationId = mcpElicitationId ?? throw new global::System.ArgumentNullException(nameof(mcpElicitationId));
            this.Response = response;
            this.SessionThreadId = sessionThreadId;
            this.SentBy = sentBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserMcpElicitationResponseEvent" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockUserMcpElicitationResponseEvent()
        {
        }

    }
}