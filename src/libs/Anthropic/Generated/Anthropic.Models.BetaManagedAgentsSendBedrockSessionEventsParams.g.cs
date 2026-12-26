
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Request parameters for sending events to a `session` on Amazon Bedrock.<br/>
    /// Example: {"events":[{"type":"user.message","content":[{"type":"text","text":"Summarize claim 2291."}]}]}
    /// </summary>
    public sealed partial class BetaManagedAgentsSendBedrockSessionEventsParams
    {
        /// <summary>
        /// Events to send to the `session`, applied in order. Maximum 1000 events.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("events")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockEventParams> Events { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSendBedrockSessionEventsParams" /> class.
        /// </summary>
        /// <param name="events">
        /// Events to send to the `session`, applied in order. Maximum 1000 events.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsSendBedrockSessionEventsParams(
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockEventParams> events)
        {
            this.Events = events ?? throw new global::System.ArgumentNullException(nameof(events));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSendBedrockSessionEventsParams" /> class.
        /// </summary>
        public BetaManagedAgentsSendBedrockSessionEventsParams()
        {
        }

    }
}