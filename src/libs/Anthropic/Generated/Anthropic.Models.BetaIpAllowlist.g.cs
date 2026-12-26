
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The organization's IP allowlist.
    /// </summary>
    public sealed partial class BetaIpAllowlist
    {
        /// <summary>
        /// Whether the list is enforced. Read-only: turn enforcement on or off in the organization's settings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforcement")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaIpAllowlistEnforcementJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaIpAllowlistEnforcement Enforcement { get; set; }

        /// <summary>
        /// The allowed ranges in CIDR notation, sorted by their text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip_ranges")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> IpRanges { get; set; }

        /// <summary>
        /// An opaque version of `ip_ranges`. Send it with a replace, so that the replace cannot overwrite a change made since this read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip_ranges_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IpRangesVersion { get; set; }

        /// <summary>
        /// Default Value: ip_allowlist
        /// </summary>
        /// <default>"ip_allowlist"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "ip_allowlist";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlist" /> class.
        /// </summary>
        /// <param name="enforcement">
        /// Whether the list is enforced. Read-only: turn enforcement on or off in the organization's settings.
        /// </param>
        /// <param name="ipRanges">
        /// The allowed ranges in CIDR notation, sorted by their text.
        /// </param>
        /// <param name="ipRangesVersion">
        /// An opaque version of `ip_ranges`. Send it with a replace, so that the replace cannot overwrite a change made since this read.
        /// </param>
        /// <param name="type">
        /// Default Value: ip_allowlist
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlist(
            global::Anthropic.BetaIpAllowlistEnforcement enforcement,
            global::System.Collections.Generic.IList<string> ipRanges,
            string ipRangesVersion,
            string type = "ip_allowlist")
        {
            this.Enforcement = enforcement;
            this.IpRanges = ipRanges ?? throw new global::System.ArgumentNullException(nameof(ipRanges));
            this.IpRangesVersion = ipRangesVersion ?? throw new global::System.ArgumentNullException(nameof(ipRangesVersion));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlist" /> class.
        /// </summary>
        public BetaIpAllowlist()
        {
        }

    }
}