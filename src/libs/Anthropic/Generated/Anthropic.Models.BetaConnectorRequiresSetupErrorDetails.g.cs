
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Enabling the connector needs input that only claude.ai's settings can take, so it cannot be enabled through this API. An owner who enables it in claude.ai approves the Connector Request.
    /// </summary>
    public sealed partial class BetaConnectorRequiresSetupErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"connector_requires_setup"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "connector_requires_setup";

        /// <summary>
        /// The input the connector needs: `url_choice`, a choice of URL; `organization_url`, an organization-specific URL; `oauth_client`, the organization's own OAuth client; `install_settings`, a choice of sign-in method or other install settings; `publisher_confirmation`, an owner's confirmation of its unverified publisher; `owner_account`, a signed-in owner's account. Values may be added, and any value means that an owner must enable the connector in claude.ai.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("setup")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaConnectorRequiresSetupErrorDetailsSetupJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaConnectorRequiresSetupErrorDetailsSetup Setup { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequiresSetupErrorDetails" /> class.
        /// </summary>
        /// <param name="setup">
        /// The input the connector needs: `url_choice`, a choice of URL; `organization_url`, an organization-specific URL; `oauth_client`, the organization's own OAuth client; `install_settings`, a choice of sign-in method or other install settings; `publisher_confirmation`, an owner's confirmation of its unverified publisher; `owner_account`, a signed-in owner's account. Values may be added, and any value means that an owner must enable the connector in claude.ai.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaConnectorRequiresSetupErrorDetails(
            global::Anthropic.BetaConnectorRequiresSetupErrorDetailsSetup setup,
            string errorCode = "connector_requires_setup")
        {
            this.ErrorCode = errorCode;
            this.Setup = setup;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequiresSetupErrorDetails" /> class.
        /// </summary>
        public BetaConnectorRequiresSetupErrorDetails()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaConnectorRequiresSetupErrorDetails"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaConnectorRequiresSetupErrorDetails FromSetup(global::Anthropic.BetaConnectorRequiresSetupErrorDetailsSetup setup)
        {
            return new BetaConnectorRequiresSetupErrorDetails
            {
                Setup = setup,
            };
        }

    }
}