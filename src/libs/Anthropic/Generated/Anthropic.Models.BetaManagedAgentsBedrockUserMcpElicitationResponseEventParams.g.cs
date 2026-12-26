
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Parameters for answering an `agent.mcp_elicitation` event. Your application must send it while signed in as the person who created the session. Signing in at the link does not complete a consent: after it, the browser returns to your application, and your application reports that return on a route that AWS defines, with the credentials of whoever is signed in to your application in that browser.<br/>
    /// Send `accept` after that step, or in the other cases that `accept` lists. Amazon Bedrock can also send `accept` after that step, as the person. A second answer has no effect, so your application can always send its own. Send `decline` if the person says no, and `cancel` if the person leaves without choosing. An answer, an interrupt, an archive or a delete does not disable the link or take back a consent.<br/>
    /// The service applies only the first answer. A 200 response does not show that the service applied your answer. On a session that accepts events, a repeated answer gets a 200 response, and so does an answer after the call has ended. To find the applied answer, look in the session's event list, not a child thread's, for an event with this `mcp_elicitation_id`. If there is none, the elicitation still waits only if its id is in `stop_reason.event_ids` of the latest status event of a thread that is not `terminated`.<br/>
    /// A send-events request that holds this event can also hold other `user.mcp_elicitation_response` events and `user.interrupt` events, and fails with a 400 error if it holds any other type. Events apply in the order sent, so an `accept` followed by a `user.interrupt` that reaches the thread makes no tool call. If the service does not support MCP elicitation, a request that holds this event fails with a 400 error.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"user.mcp_elicitation_response"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user.mcp_elicitation_response";

        /// <summary>
        /// The id of the `agent.mcp_elicitation` event to answer. 1-128 characters, starting with `sevt_`. An id that matches no such event in the session fails with a 400 error. When the error has details, `error.details.error_code` is `mcp_elicitation_not_found`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_elicitation_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string McpElicitationId { get; set; }

        /// <summary>
        /// The answer, as an object with `type` set to `accept`, `decline` or `cancel`, for example `{"type": "accept"}`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsBedrockMcpElicitationResponseJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsBedrockMcpElicitationResponse Response { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams" /> class.
        /// </summary>
        /// <param name="mcpElicitationId">
        /// The id of the `agent.mcp_elicitation` event to answer. 1-128 characters, starting with `sevt_`. An id that matches no such event in the session fails with a 400 error. When the error has details, `error.details.error_code` is `mcp_elicitation_not_found`.
        /// </param>
        /// <param name="response">
        /// The answer, as an object with `type` set to `accept`, `decline` or `cancel`, for example `{"type": "accept"}`.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams(
            string mcpElicitationId,
            global::Anthropic.BetaManagedAgentsBedrockMcpElicitationResponse response,
            string type = "user.mcp_elicitation_response")
        {
            this.Type = type;
            this.McpElicitationId = mcpElicitationId ?? throw new global::System.ArgumentNullException(nameof(mcpElicitationId));
            this.Response = response;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams()
        {
        }

    }
}