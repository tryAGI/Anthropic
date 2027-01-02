
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The tag key is archived. Values cannot be added to it, and a project's value for it can only be removed or sent back unchanged.
    /// </summary>
    public sealed partial class BetaTagKeyArchivedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"tag_key_archived"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "tag_key_archived";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTagKeyArchivedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaTagKeyArchivedErrorDetails(
            string errorCode = "tag_key_archived")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTagKeyArchivedErrorDetails" /> class.
        /// </summary>
        public BetaTagKeyArchivedErrorDetails()
        {
        }

    }
}