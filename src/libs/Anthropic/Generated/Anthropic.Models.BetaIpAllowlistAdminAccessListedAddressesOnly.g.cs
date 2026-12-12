
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// People who manage the list must open its settings page from a listed address.
    /// </summary>
    public sealed partial class BetaIpAllowlistAdminAccessListedAddressesOnly
    {
        /// <summary>
        /// Default Value: listed_addresses_only
        /// </summary>
        /// <default>"listed_addresses_only"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "listed_addresses_only";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistAdminAccessListedAddressesOnly" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: listed_addresses_only
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlistAdminAccessListedAddressesOnly(
            string type = "listed_addresses_only")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistAdminAccessListedAddressesOnly" /> class.
        /// </summary>
        public BetaIpAllowlistAdminAccessListedAddressesOnly()
        {
        }

    }
}