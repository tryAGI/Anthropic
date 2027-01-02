
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaClaudeTagCreateBundleCredentialRequestBody
    {
        /// <summary>
        /// A single-line name, up to 255 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// The hosts to send the credential to. 1 to 100 entries. An entry is a hostname, or `*.` followed by a domain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_hosts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> AllowedHosts { get; set; }

        /// <summary>
        /// The starts of the paths to send the credential to. Up to 8 entries of up to 128 bytes, each starting with `/`. Null or an empty list allows every path.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path_prefixes")]
        public global::System.Collections.Generic.IList<string>? PathPrefixes { get; set; }

        /// <summary>
        /// How the credential authenticates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaClaudeTagBundleCredentialAuthParamJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaClaudeTagBundleCredentialAuthParam Auth { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagCreateBundleCredentialRequestBody" /> class.
        /// </summary>
        /// <param name="displayName">
        /// A single-line name, up to 255 characters.
        /// </param>
        /// <param name="allowedHosts">
        /// The hosts to send the credential to. 1 to 100 entries. An entry is a hostname, or `*.` followed by a domain.
        /// </param>
        /// <param name="auth">
        /// How the credential authenticates.
        /// </param>
        /// <param name="pathPrefixes">
        /// The starts of the paths to send the credential to. Up to 8 entries of up to 128 bytes, each starting with `/`. Null or an empty list allows every path.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagCreateBundleCredentialRequestBody(
            string displayName,
            global::System.Collections.Generic.IList<string> allowedHosts,
            global::Anthropic.BetaClaudeTagBundleCredentialAuthParam auth,
            global::System.Collections.Generic.IList<string>? pathPrefixes)
        {
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.AllowedHosts = allowedHosts ?? throw new global::System.ArgumentNullException(nameof(allowedHosts));
            this.PathPrefixes = pathPrefixes;
            this.Auth = auth;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagCreateBundleCredentialRequestBody" /> class.
        /// </summary>
        public BetaClaudeTagCreateBundleCredentialRequestBody()
        {
        }

    }
}