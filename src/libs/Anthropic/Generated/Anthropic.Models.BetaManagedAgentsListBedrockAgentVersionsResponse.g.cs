
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Paginated list of agent versions.
    /// </summary>
    public sealed partial class BetaManagedAgentsListBedrockAgentVersionsResponse
    {
        /// <summary>
        /// Agent versions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockAgentListItem> Data { get; set; }

        /// <summary>
        /// Opaque cursor for the next page. Null or omitted when there are no more results.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_page")]
        public string? NextPage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsListBedrockAgentVersionsResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// Agent versions.
        /// </param>
        /// <param name="nextPage">
        /// Opaque cursor for the next page. Null or omitted when there are no more results.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsListBedrockAgentVersionsResponse(
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockAgentListItem> data,
            string? nextPage)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.NextPage = nextPage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsListBedrockAgentVersionsResponse" /> class.
        /// </summary>
        public BetaManagedAgentsListBedrockAgentVersionsResponse()
        {
        }

    }
}