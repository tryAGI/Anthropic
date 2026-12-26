
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaClaudeTagUpdateBundleCredentialRequestBody
    {
        /// <summary>
        /// A single-line name, up to 255 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// The hosts to send the credential to, as the whole list. 1 to 100 entries. An entry is a hostname, or `*.` followed by a domain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_hosts")]
        public global::System.Collections.Generic.IList<string>? AllowedHosts { get; set; }

        /// <summary>
        /// The starts of the paths to send the credential to, as the whole list. Up to 8 entries of up to 128 bytes, each starting with `/`. Null or an empty list allows every path.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path_prefixes")]
        public global::System.Collections.Generic.IList<string>? PathPrefixes { get; set; }

        /// <summary>
        /// How the credential authenticates. Its `type` must match the credential's. For `bearer` and `basic`, it replaces the whole object. For `gcp_service_account_key` and `oauth2_jwt_bearer`, a field left out is unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaClaudeTagBundleCredentialAuthUpdateJsonConverter))]
        public global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdate? Auth { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagUpdateBundleCredentialRequestBody" /> class.
        /// </summary>
        /// <param name="displayName">
        /// A single-line name, up to 255 characters.
        /// </param>
        /// <param name="allowedHosts">
        /// The hosts to send the credential to, as the whole list. 1 to 100 entries. An entry is a hostname, or `*.` followed by a domain.
        /// </param>
        /// <param name="pathPrefixes">
        /// The starts of the paths to send the credential to, as the whole list. Up to 8 entries of up to 128 bytes, each starting with `/`. Null or an empty list allows every path.
        /// </param>
        /// <param name="auth">
        /// How the credential authenticates. Its `type` must match the credential's. For `bearer` and `basic`, it replaces the whole object. For `gcp_service_account_key` and `oauth2_jwt_bearer`, a field left out is unchanged.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagUpdateBundleCredentialRequestBody(
            string? displayName,
            global::System.Collections.Generic.IList<string>? allowedHosts,
            global::System.Collections.Generic.IList<string>? pathPrefixes,
            global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdate? auth)
        {
            this.DisplayName = displayName;
            this.AllowedHosts = allowedHosts;
            this.PathPrefixes = pathPrefixes;
            this.Auth = auth;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagUpdateBundleCredentialRequestBody" /> class.
        /// </summary>
        public BetaClaudeTagUpdateBundleCredentialRequestBody()
        {
        }

    }
}