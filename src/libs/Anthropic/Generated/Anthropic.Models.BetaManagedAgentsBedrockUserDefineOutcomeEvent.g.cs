
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A stored `user.define_outcome` event. It holds the server-generated `outcome_id` that the `span.outcome_evaluation_*` events reference. Amazon Bedrock does not support outcomes: a request that sends this event fails with a 400 error. When the error has details, `error.details.error_code` is `feature_unsupported_on_platform`.<br/>
    /// Example: {"type":"user.define_outcome","id":"sevt_011CZkZSTx3mFgt7odUWmkyq","processed_at":"2026-03-15T10:02:14Z","outcome_id":"outc_011CZkZRSw2kEfs6ncTVmjxP","description":"Produce a 2-page summary as summary.md","max_iterations":3,"rubric":{"type":"text","content":"Must cover all five sections; cite sources inline."},"sent_by":null}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockUserDefineOutcomeEvent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"user.define_outcome"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user.define_outcome";

        /// <summary>
        /// Unique identifier for this event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The arrival time while the outcome waits, then the time the server processed the event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("processed_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ProcessedAt { get; set; }

        /// <summary>
        /// Server-generated `outc_` ID for this outcome. Referenced by `span.outcome_evaluation_*` events and the session's `outcome_evaluations` list.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OutcomeId { get; set; }

        /// <summary>
        /// What the agent should produce. Copied from the input event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        /// Evaluate-then-revise cycles before giving up. Null when the input event set none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_iterations")]
        public int? MaxIterations { get; set; }

        /// <summary>
        /// How to grade the outcome.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rubric")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsRubricJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsRubric Rubric { get; set; }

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
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserDefineOutcomeEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for this event.
        /// </param>
        /// <param name="processedAt">
        /// The arrival time while the outcome waits, then the time the server processed the event.
        /// </param>
        /// <param name="outcomeId">
        /// Server-generated `outc_` ID for this outcome. Referenced by `span.outcome_evaluation_*` events and the session's `outcome_evaluations` list.
        /// </param>
        /// <param name="description">
        /// What the agent should produce. Copied from the input event.
        /// </param>
        /// <param name="rubric">
        /// How to grade the outcome.
        /// </param>
        /// <param name="maxIterations">
        /// Evaluate-then-revise cycles before giving up. Null when the input event set none.
        /// </param>
        /// <param name="sentBy">
        /// The caller that sent this event. Null when no sender was recorded.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockUserDefineOutcomeEvent(
            string id,
            global::System.DateTime processedAt,
            string outcomeId,
            string description,
            global::Anthropic.BetaManagedAgentsRubric rubric,
            int? maxIterations,
            global::Anthropic.BetaManagedAgentsCallerIdentity? sentBy,
            string type = "user.define_outcome")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ProcessedAt = processedAt;
            this.OutcomeId = outcomeId ?? throw new global::System.ArgumentNullException(nameof(outcomeId));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.MaxIterations = maxIterations;
            this.Rubric = rubric;
            this.SentBy = sentBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserDefineOutcomeEvent" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockUserDefineOutcomeEvent()
        {
        }

    }
}