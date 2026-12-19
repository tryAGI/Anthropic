
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Other changes to the organization were in progress, so nothing was saved. Repeat the request.
    /// </summary>
    public sealed partial class BetaIpAllowlistBusyErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"ip_allowlist_busy"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "ip_allowlist_busy";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistBusyErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlistBusyErrorDetails(
            string errorCode = "ip_allowlist_busy")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistBusyErrorDetails" /> class.
        /// </summary>
        public BetaIpAllowlistBusyErrorDetails()
        {
        }

    }
}