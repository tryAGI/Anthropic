
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The credential sends fixed headers.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialBearerAuth
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"bearer"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "bearer";

        /// <summary>
        /// The headers it sends. Their values are never returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaClaudeTagBundleCredentialHeader> Headers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialBearerAuth" /> class.
        /// </summary>
        /// <param name="headers">
        /// The headers it sends. Their values are never returned.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialBearerAuth(
            global::System.Collections.Generic.IList<global::Anthropic.BetaClaudeTagBundleCredentialHeader> headers,
            string type = "bearer")
        {
            this.Type = type;
            this.Headers = headers ?? throw new global::System.ArgumentNullException(nameof(headers));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialBearerAuth" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialBearerAuth()
        {
        }

    }
}