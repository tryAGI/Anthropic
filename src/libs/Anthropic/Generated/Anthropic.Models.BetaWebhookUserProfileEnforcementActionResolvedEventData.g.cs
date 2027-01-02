
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaWebhookUserProfileEnforcementActionResolvedEventData
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"user_profile.enforcement_action_resolved"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user_profile.enforcement_action_resolved";

        /// <summary>
        /// ID of the resource named by the prefix of `type`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// ID of the user profile the enforcement action is on.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_profile_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserProfileId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OrganizationId { get; set; }

        /// <summary>
        /// ID (`enac_...`) of the enforcement action that was opened or resolved.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforcement_action_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EnforcementActionId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWebhookUserProfileEnforcementActionResolvedEventData" /> class.
        /// </summary>
        /// <param name="id">
        /// ID of the resource named by the prefix of `type`.
        /// </param>
        /// <param name="userProfileId">
        /// ID of the user profile the enforcement action is on.
        /// </param>
        /// <param name="organizationId"></param>
        /// <param name="enforcementActionId">
        /// ID (`enac_...`) of the enforcement action that was opened or resolved.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaWebhookUserProfileEnforcementActionResolvedEventData(
            string id,
            string userProfileId,
            string organizationId,
            string enforcementActionId,
            string type = "user_profile.enforcement_action_resolved")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.UserProfileId = userProfileId ?? throw new global::System.ArgumentNullException(nameof(userProfileId));
            this.OrganizationId = organizationId ?? throw new global::System.ArgumentNullException(nameof(organizationId));
            this.EnforcementActionId = enforcementActionId ?? throw new global::System.ArgumentNullException(nameof(enforcementActionId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWebhookUserProfileEnforcementActionResolvedEventData" /> class.
        /// </summary>
        public BetaWebhookUserProfileEnforcementActionResolvedEventData()
        {
        }

    }
}