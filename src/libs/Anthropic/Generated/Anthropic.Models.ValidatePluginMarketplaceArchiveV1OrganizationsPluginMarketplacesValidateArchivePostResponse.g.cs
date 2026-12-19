
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ValidatePluginMarketplaceArchiveV1OrganizationsPluginMarketplacesValidateArchivePostResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.ValidatePluginMarketplaceArchiveV1OrganizationsPluginMarketplacesValidateArchivePostResponseError Error { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        /// Default Value: error
        /// </summary>
        /// <default>"error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "error";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidatePluginMarketplaceArchiveV1OrganizationsPluginMarketplacesValidateArchivePostResponse" /> class.
        /// </summary>
        /// <param name="error"></param>
        /// <param name="requestId"></param>
        /// <param name="type">
        /// Default Value: error
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ValidatePluginMarketplaceArchiveV1OrganizationsPluginMarketplacesValidateArchivePostResponse(
            global::Anthropic.ValidatePluginMarketplaceArchiveV1OrganizationsPluginMarketplacesValidateArchivePostResponseError error,
            string? requestId,
            string type = "error")
        {
            this.Error = error ?? throw new global::System.ArgumentNullException(nameof(error));
            this.RequestId = requestId;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidatePluginMarketplaceArchiveV1OrganizationsPluginMarketplacesValidateArchivePostResponse" /> class.
        /// </summary>
        public ValidatePluginMarketplaceArchiveV1OrganizationsPluginMarketplacesValidateArchivePostResponse()
        {
        }

        /// <summary>
        /// Creates a new <see cref="ValidatePluginMarketplaceArchiveV1OrganizationsPluginMarketplacesValidateArchivePostResponse"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static ValidatePluginMarketplaceArchiveV1OrganizationsPluginMarketplacesValidateArchivePostResponse FromError(global::Anthropic.ValidatePluginMarketplaceArchiveV1OrganizationsPluginMarketplacesValidateArchivePostResponseError error)
        {
            return new ValidatePluginMarketplaceArchiveV1OrganizationsPluginMarketplacesValidateArchivePostResponse
            {
                Error = error,
            };
        }

    }
}