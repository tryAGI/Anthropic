
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An interrupt event that pauses agent execution and returns control to the user.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockUserInterruptEvent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"user.interrupt"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user.interrupt";

        /// <summary>
        /// Unique identifier for this event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Timestamp when the interrupt was processed. Omitted while the event is queued.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("processed_at")]
        public global::System.DateTime? ProcessedAt { get; set; }

        /// <summary>
        /// If absent, interrupts every non-archived thread in a multiagent session (or the primary alone in a single-agent session). If present, interrupts only the named thread.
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
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserInterruptEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for this event.
        /// </param>
        /// <param name="processedAt">
        /// Timestamp when the interrupt was processed. Omitted while the event is queued.
        /// </param>
        /// <param name="sessionThreadId">
        /// If absent, interrupts every non-archived thread in a multiagent session (or the primary alone in a single-agent session). If present, interrupts only the named thread.
        /// </param>
        /// <param name="sentBy">
        /// The caller that sent this event. Null when no sender was recorded.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockUserInterruptEvent(
            string id,
            global::System.DateTime? processedAt,
            string? sessionThreadId,
            global::Anthropic.BetaManagedAgentsCallerIdentity? sentBy,
            string type = "user.interrupt")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ProcessedAt = processedAt;
            this.SessionThreadId = sessionThreadId;
            this.SentBy = sentBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserInterruptEvent" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockUserInterruptEvent()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaManagedAgentsBedrockUserInterruptEvent"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaManagedAgentsBedrockUserInterruptEvent FromId(string id)
        {
            return new BetaManagedAgentsBedrockUserInterruptEvent
            {
                Id = id,
            };
        }

    }
}