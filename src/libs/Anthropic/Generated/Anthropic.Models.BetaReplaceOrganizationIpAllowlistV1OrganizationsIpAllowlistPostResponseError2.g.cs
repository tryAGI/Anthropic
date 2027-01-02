
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostResponseError2
    {
        /// <summary>
        /// Machine-readable detail about the cause of the error. `error_code` names the cause; branch on it rather than on `message`. Absent when the error has no code. Treat an unrecognized `error_code` as the bare `type`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("details")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaIpAllowlistChangesDisabledErrorDetails, global::Anthropic.BetaIpNotInAllowedRangeErrorDetails, global::Anthropic.BetaSandboxEgressRestrictedErrorDetails>))]
        public global::Anthropic.AnyOf<global::Anthropic.BetaIpAllowlistChangesDisabledErrorDetails, global::Anthropic.BetaIpNotInAllowedRangeErrorDetails, global::Anthropic.BetaSandboxEgressRestrictedErrorDetails>? Details { get; set; }

        /// <summary>
        /// A human-readable explanation of the error. Its wording can change, so don't match on it.<br/>
        /// Default Value: Permission denied
        /// </summary>
        /// <default>"Permission denied"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; } = "Permission denied";

        /// <summary>
        /// The broad category of the error.<br/>
        /// Default Value: permission_error
        /// </summary>
        /// <default>"permission_error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "permission_error";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostResponseError2" /> class.
        /// </summary>
        /// <param name="message">
        /// A human-readable explanation of the error. Its wording can change, so don't match on it.<br/>
        /// Default Value: Permission denied
        /// </param>
        /// <param name="details">
        /// Machine-readable detail about the cause of the error. `error_code` names the cause; branch on it rather than on `message`. Absent when the error has no code. Treat an unrecognized `error_code` as the bare `type`.
        /// </param>
        /// <param name="type">
        /// The broad category of the error.<br/>
        /// Default Value: permission_error
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostResponseError2(
            string message,
            global::Anthropic.AnyOf<global::Anthropic.BetaIpAllowlistChangesDisabledErrorDetails, global::Anthropic.BetaIpNotInAllowedRangeErrorDetails, global::Anthropic.BetaSandboxEgressRestrictedErrorDetails>? details,
            string type = "permission_error")
        {
            this.Details = details;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostResponseError2" /> class.
        /// </summary>
        public BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostResponseError2()
        {
        }

    }
}