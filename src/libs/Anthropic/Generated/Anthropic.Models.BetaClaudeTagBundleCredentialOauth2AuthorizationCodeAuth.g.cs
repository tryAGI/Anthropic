
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A credential of the type `oauth2_authorization_code`, which is managed in claude.ai.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"oauth2_authorization_code"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "oauth2_authorization_code";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth(
            string type = "oauth2_authorization_code")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth()
        {
        }

    }
}