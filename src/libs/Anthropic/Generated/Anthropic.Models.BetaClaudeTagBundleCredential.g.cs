
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A secret a Bundle holds for an outside service. Claude Tag adds it to the requests that a session sends to that service, and does not give it to the session.<br/>
    /// Example: {"type":"bundle_credential","id":"apc_01SvpyRQK3nN6eH9uhRA7n1q","bundle_id":"capp_011CZkZjLP1cWxj5EtMmdgbq","display_name":"Internal billing API","allowed_hosts":["api.example.com"],"path_prefixes":["/api/v1/"],"auth":{"type":"bearer","headers":[{"name":"Authorization"}]},"read_only":false,"last_used_at":null,"created_at":"2026-12-09T18:00:00Z","updated_at":"2026-12-09T18:00:00Z"}
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredential
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"bundle_credential"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "bundle_credential";

        /// <summary>
        /// The credential's identifier. Starts with `apc_`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The Bundle's identifier. Starts with `capp_`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bundle_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BundleId { get; set; }

        /// <summary>
        /// The credential's name. Always set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// The hosts the credential is sent to. An entry is a hostname, or `*.` followed by a domain, which covers the hosts under that domain and not the domain itself. Never empty.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_hosts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> AllowedHosts { get; set; }

        /// <summary>
        /// The starts of the paths the credential is sent to. Empty when every path is allowed. Null when `read_only` is true.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path_prefixes")]
        public global::System.Collections.Generic.IList<string>? PathPrefixes { get; set; }

        /// <summary>
        /// How the credential authenticates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaClaudeTagBundleCredentialAuthJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaClaudeTagBundleCredentialAuth Auth { get; set; }

        /// <summary>
        /// True when this API cannot update or delete the credential. A person changes it in claude.ai.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("read_only")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ReadOnly { get; set; }

        /// <summary>
        /// Time the credential was last sent. Null when it never was. It can trail the last use.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_used_at")]
        public global::System.DateTime? LastUsedAt { get; set; }

        /// <summary>
        /// Time the credential was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Time of the last change to the credential.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredential" /> class.
        /// </summary>
        /// <param name="id">
        /// The credential's identifier. Starts with `apc_`.
        /// </param>
        /// <param name="bundleId">
        /// The Bundle's identifier. Starts with `capp_`.
        /// </param>
        /// <param name="displayName">
        /// The credential's name. Always set.
        /// </param>
        /// <param name="allowedHosts">
        /// The hosts the credential is sent to. An entry is a hostname, or `*.` followed by a domain, which covers the hosts under that domain and not the domain itself. Never empty.
        /// </param>
        /// <param name="auth">
        /// How the credential authenticates.
        /// </param>
        /// <param name="readOnly">
        /// True when this API cannot update or delete the credential. A person changes it in claude.ai.
        /// </param>
        /// <param name="createdAt">
        /// Time the credential was created.
        /// </param>
        /// <param name="updatedAt">
        /// Time of the last change to the credential.
        /// </param>
        /// <param name="pathPrefixes">
        /// The starts of the paths the credential is sent to. Empty when every path is allowed. Null when `read_only` is true.
        /// </param>
        /// <param name="lastUsedAt">
        /// Time the credential was last sent. Null when it never was. It can trail the last use.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredential(
            string id,
            string bundleId,
            string displayName,
            global::System.Collections.Generic.IList<string> allowedHosts,
            global::Anthropic.BetaClaudeTagBundleCredentialAuth auth,
            bool readOnly,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            global::System.Collections.Generic.IList<string>? pathPrefixes,
            global::System.DateTime? lastUsedAt,
            string type = "bundle_credential")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.BundleId = bundleId ?? throw new global::System.ArgumentNullException(nameof(bundleId));
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.AllowedHosts = allowedHosts ?? throw new global::System.ArgumentNullException(nameof(allowedHosts));
            this.PathPrefixes = pathPrefixes;
            this.Auth = auth;
            this.ReadOnly = readOnly;
            this.LastUsedAt = lastUsedAt;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredential" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredential()
        {
        }

    }
}