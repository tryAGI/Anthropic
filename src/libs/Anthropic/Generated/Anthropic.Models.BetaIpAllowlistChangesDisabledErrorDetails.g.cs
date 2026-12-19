
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Anthropic sets this organization's IP allowlist, so only Anthropic support can change it.
    /// </summary>
    public sealed partial class BetaIpAllowlistChangesDisabledErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"ip_allowlist_changes_disabled"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "ip_allowlist_changes_disabled";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistChangesDisabledErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlistChangesDisabledErrorDetails(
            string errorCode = "ip_allowlist_changes_disabled")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistChangesDisabledErrorDetails" /> class.
        /// </summary>
        public BetaIpAllowlistChangesDisabledErrorDetails()
        {
        }

    }
}