
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A credential of the type `anthropic_oidc`, which is managed in claude.ai.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialAnthropicOidcAuth
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"anthropic_oidc"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "anthropic_oidc";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialAnthropicOidcAuth" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialAnthropicOidcAuth(
            string type = "anthropic_oidc")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialAnthropicOidcAuth" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialAnthropicOidcAuth()
        {
        }

    }
}