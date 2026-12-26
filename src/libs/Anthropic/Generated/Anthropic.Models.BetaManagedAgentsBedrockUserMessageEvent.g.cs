
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A user message event in the session conversation.<br/>
    /// Example: {"type":"user.message","id":"sevt_011CZkZGPp1iBcp4kaQSihUm","content":[{"type":"text","text":"Summarize claim 2291."}],"processed_at":"2026-03-15T10:00:00Z","sent_by":{"type":"role_actor","role_id":"AROAEXAMPLEID","arn":"arn:aws:iam::111122223333:role/ExampleRole"}}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockUserMessageEvent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"user.message"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user.message";

        /// <summary>
        /// Unique identifier for this event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Array of content blocks comprising the user message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsUserContentBlock> Content { get; set; }

        /// <summary>
        /// Timestamp when the agent finished processing this message. Omitted while the event is queued.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("processed_at")]
        public global::System.DateTime? ProcessedAt { get; set; }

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
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserMessageEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for this event.
        /// </param>
        /// <param name="content">
        /// Array of content blocks comprising the user message.
        /// </param>
        /// <param name="processedAt">
        /// Timestamp when the agent finished processing this message. Omitted while the event is queued.
        /// </param>
        /// <param name="sentBy">
        /// The caller that sent this event. Null when no sender was recorded.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockUserMessageEvent(
            string id,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsUserContentBlock> content,
            global::System.DateTime? processedAt,
            global::Anthropic.BetaManagedAgentsCallerIdentity? sentBy,
            string type = "user.message")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
            this.ProcessedAt = processedAt;
            this.SentBy = sentBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserMessageEvent" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockUserMessageEvent()
        {
        }

    }
}