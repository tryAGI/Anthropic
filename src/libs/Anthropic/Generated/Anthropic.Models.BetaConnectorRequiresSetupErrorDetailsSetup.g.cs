
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The input the connector needs: `url_choice`, a choice of URL; `organization_url`, an organization-specific URL; `oauth_client`, the organization's own OAuth client; `install_settings`, a choice of sign-in method or other install settings; `publisher_confirmation`, an owner's confirmation of its unverified publisher; `owner_account`, a signed-in owner's account. Values may be added, and any value means that an owner must enable the connector in claude.ai.
    /// </summary>
    public enum BetaConnectorRequiresSetupErrorDetailsSetup
    {
        /// <summary>
        /// `url_choice`, a choice of URL; `organization_url`, an organization-specific URL; `oauth_client`, the organization's own OAuth client; `install_settings`, a choice of sign-in method or other install settings; `publisher_confirmation`, an owner's confirmation of its unverified publisher; `owner_account`, a signed-in owner's account. Values may be added, and any value means that an owner must enable the connector in claude.ai.
        /// </summary>
        InstallSettings,
        /// <summary>
        /// `url_choice`, a choice of URL; `organization_url`, an organization-specific URL; `oauth_client`, the organization's own OAuth client; `install_settings`, a choice of sign-in method or other install settings; `publisher_confirmation`, an owner's confirmation of its unverified publisher; `owner_account`, a signed-in owner's account. Values may be added, and any value means that an owner must enable the connector in claude.ai.
        /// </summary>
        OauthClient,
        /// <summary>
        /// `url_choice`, a choice of URL; `organization_url`, an organization-specific URL; `oauth_client`, the organization's own OAuth client; `install_settings`, a choice of sign-in method or other install settings; `publisher_confirmation`, an owner's confirmation of its unverified publisher; `owner_account`, a signed-in owner's account. Values may be added, and any value means that an owner must enable the connector in claude.ai.
        /// </summary>
        OrganizationUrl,
        /// <summary>
        /// `url_choice`, a choice of URL; `organization_url`, an organization-specific URL; `oauth_client`, the organization's own OAuth client; `install_settings`, a choice of sign-in method or other install settings; `publisher_confirmation`, an owner's confirmation of its unverified publisher; `owner_account`, a signed-in owner's account. Values may be added, and any value means that an owner must enable the connector in claude.ai.
        /// </summary>
        OwnerAccount,
        /// <summary>
        /// `url_choice`, a choice of URL; `organization_url`, an organization-specific URL; `oauth_client`, the organization's own OAuth client; `install_settings`, a choice of sign-in method or other install settings; `publisher_confirmation`, an owner's confirmation of its unverified publisher; `owner_account`, a signed-in owner's account. Values may be added, and any value means that an owner must enable the connector in claude.ai.
        /// </summary>
        PublisherConfirmation,
        /// <summary>
        /// `url_choice`, a choice of URL; `organization_url`, an organization-specific URL; `oauth_client`, the organization's own OAuth client; `install_settings`, a choice of sign-in method or other install settings; `publisher_confirmation`, an owner's confirmation of its unverified publisher; `owner_account`, a signed-in owner's account. Values may be added, and any value means that an owner must enable the connector in claude.ai.
        /// </summary>
        UrlChoice,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaConnectorRequiresSetupErrorDetailsSetupExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaConnectorRequiresSetupErrorDetailsSetup value)
        {
            return value switch
            {
                BetaConnectorRequiresSetupErrorDetailsSetup.InstallSettings => "install_settings",
                BetaConnectorRequiresSetupErrorDetailsSetup.OauthClient => "oauth_client",
                BetaConnectorRequiresSetupErrorDetailsSetup.OrganizationUrl => "organization_url",
                BetaConnectorRequiresSetupErrorDetailsSetup.OwnerAccount => "owner_account",
                BetaConnectorRequiresSetupErrorDetailsSetup.PublisherConfirmation => "publisher_confirmation",
                BetaConnectorRequiresSetupErrorDetailsSetup.UrlChoice => "url_choice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaConnectorRequiresSetupErrorDetailsSetup? ToEnum(string value)
        {
            return value switch
            {
                "install_settings" => BetaConnectorRequiresSetupErrorDetailsSetup.InstallSettings,
                "oauth_client" => BetaConnectorRequiresSetupErrorDetailsSetup.OauthClient,
                "organization_url" => BetaConnectorRequiresSetupErrorDetailsSetup.OrganizationUrl,
                "owner_account" => BetaConnectorRequiresSetupErrorDetailsSetup.OwnerAccount,
                "publisher_confirmation" => BetaConnectorRequiresSetupErrorDetailsSetup.PublisherConfirmation,
                "url_choice" => BetaConnectorRequiresSetupErrorDetailsSetup.UrlChoice,
                _ => null,
            };
        }
    }
}