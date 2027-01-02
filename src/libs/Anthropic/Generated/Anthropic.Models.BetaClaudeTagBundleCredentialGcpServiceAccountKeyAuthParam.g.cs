
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Send an access token that Claude Tag gets with a Google Cloud service-account key.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"gcp_service_account_key"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "gcp_service_account_key";

        /// <summary>
        /// The JSON key file of a Google Cloud service account. Never returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// One or more OAuth scopes, separated by spaces.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Scope { get; set; }

        /// <summary>
        /// The email address of the Google Workspace user to act as. Null acts as the service account.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        public string? Subject { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam" /> class.
        /// </summary>
        /// <param name="key">
        /// The JSON key file of a Google Cloud service account. Never returned.
        /// </param>
        /// <param name="scope">
        /// One or more OAuth scopes, separated by spaces.
        /// </param>
        /// <param name="subject">
        /// The email address of the Google Workspace user to act as. Null acts as the service account.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam(
            string key,
            string scope,
            string? subject,
            string type = "gcp_service_account_key")
        {
            this.Type = type;
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Scope = scope ?? throw new global::System.ArgumentNullException(nameof(scope));
            this.Subject = subject;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam()
        {
        }

    }
}