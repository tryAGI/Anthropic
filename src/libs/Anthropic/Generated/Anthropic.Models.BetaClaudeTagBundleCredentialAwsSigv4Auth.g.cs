
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A credential of the type `aws_sigv4`, which is managed in claude.ai.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialAwsSigv4Auth
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"aws_sigv4"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "aws_sigv4";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialAwsSigv4Auth" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialAwsSigv4Auth(
            string type = "aws_sigv4")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialAwsSigv4Auth" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialAwsSigv4Auth()
        {
        }

    }
}