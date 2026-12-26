
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The list cannot be empty while it is enforced. Add a range, or turn enforcement off first.
    /// </summary>
    public sealed partial class BetaIpAllowlistCannotRemoveLastRangeErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"ip_allowlist_cannot_remove_last_range"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "ip_allowlist_cannot_remove_last_range";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistCannotRemoveLastRangeErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlistCannotRemoveLastRangeErrorDetails(
            string errorCode = "ip_allowlist_cannot_remove_last_range")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistCannotRemoveLastRangeErrorDetails" /> class.
        /// </summary>
        public BetaIpAllowlistCannotRemoveLastRangeErrorDetails()
        {
        }

    }
}