
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Events that were successfully sent to the session.
    /// </summary>
    public sealed partial class BetaManagedAgentsSendBedrockSessionEventsResponse
    {
        /// <summary>
        /// Sent events
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockInputEvent> Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSendBedrockSessionEventsResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// Sent events
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsSendBedrockSessionEventsResponse(
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockInputEvent> data)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSendBedrockSessionEventsResponse" /> class.
        /// </summary>
        public BetaManagedAgentsSendBedrockSessionEventsResponse()
        {
        }

    }
}