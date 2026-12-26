
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A write that an agent made through a memory tool.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockSessionActor
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"session_actor"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "session_actor";

        /// <summary>
        /// ID of the session (`sesn_...`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SessionId { get; set; }

        /// <summary>
        /// ID of the thread whose agent made the call (`sthr_...`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_thread_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SessionThreadId { get; set; }

        /// <summary>
        /// The `id` of the call's `agent.tool_use` event (`sevt_...`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_use_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ToolUseId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionActor" /> class.
        /// </summary>
        /// <param name="sessionId">
        /// ID of the session (`sesn_...`).
        /// </param>
        /// <param name="sessionThreadId">
        /// ID of the thread whose agent made the call (`sthr_...`).
        /// </param>
        /// <param name="toolUseId">
        /// The `id` of the call's `agent.tool_use` event (`sevt_...`).
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockSessionActor(
            string sessionId,
            string sessionThreadId,
            string toolUseId,
            string type = "session_actor")
        {
            this.Type = type;
            this.SessionId = sessionId ?? throw new global::System.ArgumentNullException(nameof(sessionId));
            this.SessionThreadId = sessionThreadId ?? throw new global::System.ArgumentNullException(nameof(sessionThreadId));
            this.ToolUseId = toolUseId ?? throw new global::System.ArgumentNullException(nameof(toolUseId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionActor" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockSessionActor()
        {
        }

    }
}