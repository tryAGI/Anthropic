
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A page of a tag key's listed values.
    /// </summary>
    public sealed partial class BetaProjectTagValueListResponse
    {
        /// <summary>
        /// Listed values on this page, ordered by their lower-case form.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaProjectTagValueSchema> Data { get; set; }

        /// <summary>
        /// Opaque cursor for the next page, or `null` if there are no more results. Pass it as `page`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_page")]
        public string? NextPage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaProjectTagValueListResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// Listed values on this page, ordered by their lower-case form.
        /// </param>
        /// <param name="nextPage">
        /// Opaque cursor for the next page, or `null` if there are no more results. Pass it as `page`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaProjectTagValueListResponse(
            global::System.Collections.Generic.IList<global::Anthropic.BetaProjectTagValueSchema> data,
            string? nextPage)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.NextPage = nextPage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaProjectTagValueListResponse" /> class.
        /// </summary>
        public BetaProjectTagValueListResponse()
        {
        }

    }
}