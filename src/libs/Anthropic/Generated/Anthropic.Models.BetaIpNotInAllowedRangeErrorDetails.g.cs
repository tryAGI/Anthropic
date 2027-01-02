
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The organization's IP allowlist is enforced, and the request came from an address outside it or from an unknown address.
    /// </summary>
    public sealed partial class BetaIpNotInAllowedRangeErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"ip_not_in_allowed_range"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "ip_not_in_allowed_range";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpNotInAllowedRangeErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpNotInAllowedRangeErrorDetails(
            string errorCode = "ip_not_in_allowed_range")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpNotInAllowedRangeErrorDetails" /> class.
        /// </summary>
        public BetaIpNotInAllowedRangeErrorDetails()
        {
        }

    }
}