
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Two elements of `ip_ranges` are the same network.
    /// </summary>
    public sealed partial class BetaIpAllowlistDuplicateRangeErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"ip_allowlist_duplicate_range"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "ip_allowlist_duplicate_range";

        /// <summary>
        /// The network, normalized.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip_range")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IpRange { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistDuplicateRangeErrorDetails" /> class.
        /// </summary>
        /// <param name="ipRange">
        /// The network, normalized.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlistDuplicateRangeErrorDetails(
            string ipRange,
            string errorCode = "ip_allowlist_duplicate_range")
        {
            this.ErrorCode = errorCode;
            this.IpRange = ipRange ?? throw new global::System.ArgumentNullException(nameof(ipRange));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistDuplicateRangeErrorDetails" /> class.
        /// </summary>
        public BetaIpAllowlistDuplicateRangeErrorDetails()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaIpAllowlistDuplicateRangeErrorDetails"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaIpAllowlistDuplicateRangeErrorDetails FromIpRange(string ipRange)
        {
            return new BetaIpAllowlistDuplicateRangeErrorDetails
            {
                IpRange = ipRange,
            };
        }

    }
}