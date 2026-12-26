
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A credential of the type `mcp_oauth`, which is managed in claude.ai.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialMcpOauthAuth
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"mcp_oauth"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "mcp_oauth";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialMcpOauthAuth" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialMcpOauthAuth(
            string type = "mcp_oauth")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialMcpOauthAuth" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialMcpOauthAuth()
        {
        }

    }
}