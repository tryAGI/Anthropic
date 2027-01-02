
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Paginated list of events for a `session`.
    /// </summary>
    public sealed partial class BetaManagedAgentsListBedrockSessionEventsResponse
    {
        /// <summary>
        /// Events for the session, ordered by `processed_at`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionEvent> Data { get; set; }

        /// <summary>
        /// Opaque cursor for the next page. Omitted when there are no more results.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_page")]
        public string? NextPage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsListBedrockSessionEventsResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// Events for the session, ordered by `processed_at`.
        /// </param>
        /// <param name="nextPage">
        /// Opaque cursor for the next page. Omitted when there are no more results.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsListBedrockSessionEventsResponse(
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionEvent> data,
            string? nextPage)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.NextPage = nextPage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsListBedrockSessionEventsResponse" /> class.
        /// </summary>
        public BetaManagedAgentsListBedrockSessionEventsResponse()
        {
        }

    }
}