
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Send fixed headers. Each replaces a header of the same name that the session sent.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialBearerAuthParam
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"bearer"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "bearer";

        /// <summary>
        /// The headers to send, 1 to 16.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaClaudeTagBundleCredentialHeaderParam> Headers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialBearerAuthParam" /> class.
        /// </summary>
        /// <param name="headers">
        /// The headers to send, 1 to 16.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialBearerAuthParam(
            global::System.Collections.Generic.IList<global::Anthropic.BetaClaudeTagBundleCredentialHeaderParam> headers,
            string type = "bearer")
        {
            this.Type = type;
            this.Headers = headers ?? throw new global::System.ArgumentNullException(nameof(headers));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialBearerAuthParam" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialBearerAuthParam()
        {
        }

    }
}