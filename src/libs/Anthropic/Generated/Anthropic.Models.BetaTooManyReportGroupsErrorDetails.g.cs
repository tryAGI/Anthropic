
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A day in the report has usage in more groups than the report can return. The error message names the endpoint to use instead.
    /// </summary>
    public sealed partial class BetaTooManyReportGroupsErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"too_many_report_groups"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "too_many_report_groups";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTooManyReportGroupsErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaTooManyReportGroupsErrorDetails(
            string errorCode = "too_many_report_groups")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTooManyReportGroupsErrorDetails" /> class.
        /// </summary>
        public BetaTooManyReportGroupsErrorDetails()
        {
        }

    }
}