
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The organization's allowlist is enforced.
    /// </summary>
    public sealed partial class BetaIpAllowlistEnforcementEnabled
    {
        /// <summary>
        /// Whether people who manage the list may open its settings page from an address outside it, where that page is available. This does not exempt API keys.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("admin_access")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaIpAllowlistAdminAccessJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaIpAllowlistAdminAccess AdminAccess { get; set; }

        /// <summary>
        /// Default Value: enabled
        /// </summary>
        /// <default>"enabled"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "enabled";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistEnforcementEnabled" /> class.
        /// </summary>
        /// <param name="adminAccess">
        /// Whether people who manage the list may open its settings page from an address outside it, where that page is available. This does not exempt API keys.
        /// </param>
        /// <param name="type">
        /// Default Value: enabled
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlistEnforcementEnabled(
            global::Anthropic.BetaIpAllowlistAdminAccess adminAccess,
            string type = "enabled")
        {
            this.AdminAccess = adminAccess;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistEnforcementEnabled" /> class.
        /// </summary>
        public BetaIpAllowlistEnforcementEnabled()
        {
        }

    }
}