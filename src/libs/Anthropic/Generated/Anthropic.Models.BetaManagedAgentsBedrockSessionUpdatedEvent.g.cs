
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Emitted when a session update changed at least one field. The new configuration applies from the next turn.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockSessionUpdatedEvent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"session.updated"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "session.updated";

        /// <summary>
        /// Unique identifier for this event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Timestamp when the update was applied.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("processed_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ProcessedAt { get; set; }

        /// <summary>
        /// The session's new title. Present only when the update changed it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// The session's full metadata after the update, when this field has entries. If the field is absent or `{}`, the metadata did not change or was cleared. To get the metadata, read the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::System.Collections.Generic.Dictionary<string, string>? Metadata { get; set; }

        /// <summary>
        /// The session's effective agent configuration after the update. Present only when the update changed `agent` (tools or mcp_servers); when present it is the full materialised snapshot, not a diff.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::Anthropic.BetaManagedAgentsBedrockSessionAgent? Agent { get; set; }

        /// <summary>
        /// The caller that made the update. Null when none was recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sent_by")]
        public global::Anthropic.BetaManagedAgentsCallerIdentity? SentBy { get; set; }

        /// <summary>
        /// The session's budget after the update: the new budget when set or replaced, or null when the update removed it. Present only when the update changed the budget.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("budget")]
        public global::Anthropic.BetaManagedAgentsBudget? Budget { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionUpdatedEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for this event.
        /// </param>
        /// <param name="processedAt">
        /// Timestamp when the update was applied.
        /// </param>
        /// <param name="title">
        /// The session's new title. Present only when the update changed it.
        /// </param>
        /// <param name="metadata">
        /// The session's full metadata after the update, when this field has entries. If the field is absent or `{}`, the metadata did not change or was cleared. To get the metadata, read the session.
        /// </param>
        /// <param name="agent">
        /// The session's effective agent configuration after the update. Present only when the update changed `agent` (tools or mcp_servers); when present it is the full materialised snapshot, not a diff.
        /// </param>
        /// <param name="sentBy">
        /// The caller that made the update. Null when none was recorded.
        /// </param>
        /// <param name="budget">
        /// The session's budget after the update: the new budget when set or replaced, or null when the update removed it. Present only when the update changed the budget.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockSessionUpdatedEvent(
            string id,
            global::System.DateTime processedAt,
            string? title,
            global::System.Collections.Generic.Dictionary<string, string>? metadata,
            global::Anthropic.BetaManagedAgentsBedrockSessionAgent? agent,
            global::Anthropic.BetaManagedAgentsCallerIdentity? sentBy,
            global::Anthropic.BetaManagedAgentsBudget? budget,
            string type = "session.updated")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ProcessedAt = processedAt;
            this.Title = title;
            this.Metadata = metadata;
            this.Agent = agent;
            this.SentBy = sentBy;
            this.Budget = budget;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionUpdatedEvent" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockSessionUpdatedEvent()
        {
        }

    }
}