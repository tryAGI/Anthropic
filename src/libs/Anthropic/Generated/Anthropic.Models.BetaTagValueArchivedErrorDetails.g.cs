
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The tag key accepts any value except the archived values on its list, and this is one of them, so only a project that already has it can keep it. Use another value.
    /// </summary>
    public sealed partial class BetaTagValueArchivedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"tag_value_archived"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "tag_value_archived";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTagValueArchivedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaTagValueArchivedErrorDetails(
            string errorCode = "tag_value_archived")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTagValueArchivedErrorDetails" /> class.
        /// </summary>
        public BetaTagValueArchivedErrorDetails()
        {
        }

    }
}