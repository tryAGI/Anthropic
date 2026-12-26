
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A credential of the type `oauth2_client_credentials`, which is managed in claude.ai.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"oauth2_client_credentials"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "oauth2_client_credentials";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth(
            string type = "oauth2_client_credentials")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth()
        {
        }

    }
}