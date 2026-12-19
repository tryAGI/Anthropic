
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The requested page of the report has more usage than one page can hold. Send a lower `limit` and page through the rest.
    /// </summary>
    public sealed partial class BetaReportPageTooLargeErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"report_page_too_large"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "report_page_too_large";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReportPageTooLargeErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaReportPageTooLargeErrorDetails(
            string errorCode = "report_page_too_large")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReportPageTooLargeErrorDetails" /> class.
        /// </summary>
        public BetaReportPageTooLargeErrorDetails()
        {
        }

    }
}