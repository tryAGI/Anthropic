
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The whole new list. Ranges it leaves out are removed.
    /// </summary>
    public sealed partial class BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostRequest
    {
        /// <summary>
        /// Every range the list should hold, each an IPv4 or IPv6 range in CIDR notation or a single address. The response returns each range in a normalized form, so `10.0.0.5/24` becomes `10.0.0.0/24`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip_ranges")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> IpRanges { get; set; }

        /// <summary>
        /// The `ip_ranges_version` from the read or replace this change is based on.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip_ranges_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IpRangesVersion { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostRequest" /> class.
        /// </summary>
        /// <param name="ipRanges">
        /// Every range the list should hold, each an IPv4 or IPv6 range in CIDR notation or a single address. The response returns each range in a normalized form, so `10.0.0.5/24` becomes `10.0.0.0/24`.
        /// </param>
        /// <param name="ipRangesVersion">
        /// The `ip_ranges_version` from the read or replace this change is based on.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostRequest(
            global::System.Collections.Generic.IList<string> ipRanges,
            string ipRangesVersion)
        {
            this.IpRanges = ipRanges ?? throw new global::System.ArgumentNullException(nameof(ipRanges));
            this.IpRangesVersion = ipRangesVersion ?? throw new global::System.ArgumentNullException(nameof(ipRangesVersion));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostRequest" /> class.
        /// </summary>
        public BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostRequest()
        {
        }

    }
}