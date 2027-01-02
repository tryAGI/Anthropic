
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A credential of the type `body_param`, which is managed in claude.ai.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialBodyParamAuth
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"body_param"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "body_param";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialBodyParamAuth" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialBodyParamAuth(
            string type = "body_param")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialBodyParamAuth" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialBodyParamAuth()
        {
        }

    }
}