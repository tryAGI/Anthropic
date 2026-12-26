
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A range the request adds is broader than the API accepts.
    /// </summary>
    public sealed partial class BetaIpAllowlistRangeTooBroadErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"ip_allowlist_range_too_broad"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "ip_allowlist_range_too_broad";

        /// <summary>
        /// The range, normalized.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip_range")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IpRange { get; set; }

        /// <summary>
        /// The shortest prefix accepted for the range's IP version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min_prefix_length")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MinPrefixLength { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistRangeTooBroadErrorDetails" /> class.
        /// </summary>
        /// <param name="ipRange">
        /// The range, normalized.
        /// </param>
        /// <param name="minPrefixLength">
        /// The shortest prefix accepted for the range's IP version.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlistRangeTooBroadErrorDetails(
            string ipRange,
            int minPrefixLength,
            string errorCode = "ip_allowlist_range_too_broad")
        {
            this.ErrorCode = errorCode;
            this.IpRange = ipRange ?? throw new global::System.ArgumentNullException(nameof(ipRange));
            this.MinPrefixLength = minPrefixLength;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistRangeTooBroadErrorDetails" /> class.
        /// </summary>
        public BetaIpAllowlistRangeTooBroadErrorDetails()
        {
        }

    }
}