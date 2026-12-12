
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// People who manage the list may open its settings page from any address.
    /// </summary>
    public sealed partial class BetaIpAllowlistAdminAccessAnyAddress
    {
        /// <summary>
        /// Default Value: any_address
        /// </summary>
        /// <default>"any_address"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "any_address";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistAdminAccessAnyAddress" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: any_address
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlistAdminAccessAnyAddress(
            string type = "any_address")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistAdminAccessAnyAddress" /> class.
        /// </summary>
        public BetaIpAllowlistAdminAccessAnyAddress()
        {
        }

    }
}