
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The list has changed since `ip_ranges_version` was read, so nothing was saved. Read the list again.
    /// </summary>
    public sealed partial class BetaIpAllowlistVersionMismatchErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"ip_allowlist_version_mismatch"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "ip_allowlist_version_mismatch";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistVersionMismatchErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlistVersionMismatchErrorDetails(
            string errorCode = "ip_allowlist_version_mismatch")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistVersionMismatchErrorDetails" /> class.
        /// </summary>
        public BetaIpAllowlistVersionMismatchErrorDetails()
        {
        }

    }
}