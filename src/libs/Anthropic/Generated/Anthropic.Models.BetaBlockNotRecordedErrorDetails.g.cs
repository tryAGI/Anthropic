
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The members waiting on the connector were denied, but the Connector Request Block could not be recorded. Repeat the request to finish.
    /// </summary>
    public sealed partial class BetaBlockNotRecordedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"block_not_recorded"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "block_not_recorded";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaBlockNotRecordedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaBlockNotRecordedErrorDetails(
            string errorCode = "block_not_recorded")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaBlockNotRecordedErrorDetails" /> class.
        /// </summary>
        public BetaBlockNotRecordedErrorDetails()
        {
        }

    }
}