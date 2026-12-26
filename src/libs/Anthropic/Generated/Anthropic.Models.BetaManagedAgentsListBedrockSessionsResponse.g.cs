
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Paginated list of sessions.
    /// </summary>
    public sealed partial class BetaManagedAgentsListBedrockSessionsResponse
    {
        /// <summary>
        /// List of sessions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionListItem> Data { get; set; }

        /// <summary>
        /// Opaque cursor for the next page. Null or omitted when there are no more results.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_page")]
        public string? NextPage { get; set; }

        /// <summary>
        /// Opaque cursor for the previous page. Null or omitted on the first page. Pass as the `page` parameter to navigate backward.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prev_page")]
        public string? PrevPage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsListBedrockSessionsResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// List of sessions.
        /// </param>
        /// <param name="nextPage">
        /// Opaque cursor for the next page. Null or omitted when there are no more results.
        /// </param>
        /// <param name="prevPage">
        /// Opaque cursor for the previous page. Null or omitted on the first page. Pass as the `page` parameter to navigate backward.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsListBedrockSessionsResponse(
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionListItem> data,
            string? nextPage,
            string? prevPage)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.NextPage = nextPage;
            this.PrevPage = prevPage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsListBedrockSessionsResponse" /> class.
        /// </summary>
        public BetaManagedAgentsListBedrockSessionsResponse()
        {
        }

    }
}