
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A key in `tags` does not exactly match the name of one of the organization's tag keys (case-sensitive).
    /// </summary>
    public sealed partial class BetaUnknownTagKeyErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"unknown_tag_key"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "unknown_tag_key";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUnknownTagKeyErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaUnknownTagKeyErrorDetails(
            string errorCode = "unknown_tag_key")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUnknownTagKeyErrorDetails" /> class.
        /// </summary>
        public BetaUnknownTagKeyErrorDetails()
        {
        }

    }
}