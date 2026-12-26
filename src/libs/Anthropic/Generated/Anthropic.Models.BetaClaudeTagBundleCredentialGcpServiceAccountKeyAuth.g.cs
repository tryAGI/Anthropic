
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An access token that Claude Tag gets with a Google Cloud service-account key.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"gcp_service_account_key"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "gcp_service_account_key";

        /// <summary>
        /// The scope of its access tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Scope { get; set; }

        /// <summary>
        /// The email address of the Google Workspace user it acts as. Null when it acts as the service account.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        public string? Subject { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth" /> class.
        /// </summary>
        /// <param name="scope">
        /// The scope of its access tokens.
        /// </param>
        /// <param name="subject">
        /// The email address of the Google Workspace user it acts as. Null when it acts as the service account.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth(
            string scope,
            string? subject,
            string type = "gcp_service_account_key")
        {
            this.Type = type;
            this.Scope = scope ?? throw new global::System.ArgumentNullException(nameof(scope));
            this.Subject = subject;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth FromScope(string scope)
        {
            return new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth
            {
                Scope = scope,
            };
        }

    }
}