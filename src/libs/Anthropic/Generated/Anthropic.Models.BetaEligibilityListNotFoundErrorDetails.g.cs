
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// No version of an eligibility list that the organization can read has this ID.
    /// </summary>
    public sealed partial class BetaEligibilityListNotFoundErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"eligibility_list_not_found"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "eligibility_list_not_found";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaEligibilityListNotFoundErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaEligibilityListNotFoundErrorDetails(
            string errorCode = "eligibility_list_not_found")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaEligibilityListNotFoundErrorDetails" /> class.
        /// </summary>
        public BetaEligibilityListNotFoundErrorDetails()
        {
        }

    }
}