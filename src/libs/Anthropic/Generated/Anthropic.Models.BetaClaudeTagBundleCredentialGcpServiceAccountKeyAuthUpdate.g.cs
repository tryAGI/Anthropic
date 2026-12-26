
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Send an access token that Claude Tag gets with a Google Cloud service-account key. A field left out is unchanged.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"gcp_service_account_key"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "gcp_service_account_key";

        /// <summary>
        /// The JSON key file of a Google Cloud service account. Required when the update changes another field of `auth` or lets the credential match requests that it did not match before. Never returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// One or more OAuth scopes, separated by spaces.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        public string? Scope { get; set; }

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
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate" /> class.
        /// </summary>
        /// <param name="key">
        /// The JSON key file of a Google Cloud service account. Required when the update changes another field of `auth` or lets the credential match requests that it did not match before. Never returned.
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
        public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate(
            string? key,
            string? scope,
            string? subject,
            string type = "gcp_service_account_key")
        {
            this.Type = type;
            this.Key = key;
            this.Scope = scope;
            this.Subject = subject;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate()
        {
        }

    }
}