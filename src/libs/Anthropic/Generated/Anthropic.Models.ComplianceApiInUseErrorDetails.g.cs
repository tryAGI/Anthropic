
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The Compliance API can't be disabled because the organization has a feature that requires it. The error message says which feature. For help, contact Anthropic support.
    /// </summary>
    public sealed partial class ComplianceApiInUseErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"compliance_api_in_use"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "compliance_api_in_use";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ComplianceApiInUseErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ComplianceApiInUseErrorDetails(
            string errorCode = "compliance_api_in_use")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ComplianceApiInUseErrorDetails" /> class.
        /// </summary>
        public ComplianceApiInUseErrorDetails()
        {
        }

    }
}