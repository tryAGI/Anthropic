
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The request's PDFs hold too much text, or its cited documents and web search results could be split into too many sentences. Send less text.
    /// </summary>
    public sealed partial class BetaDocumentTextLimitExceededErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"document_text_limit_exceeded"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "document_text_limit_exceeded";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDocumentTextLimitExceededErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaDocumentTextLimitExceededErrorDetails(
            string errorCode = "document_text_limit_exceeded")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDocumentTextLimitExceededErrorDetails" /> class.
        /// </summary>
        public BetaDocumentTextLimitExceededErrorDetails()
        {
        }

    }
}