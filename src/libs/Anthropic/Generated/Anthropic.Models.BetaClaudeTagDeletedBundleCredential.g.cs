
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Confirms that a credential was deleted.
    /// </summary>
    public sealed partial class BetaClaudeTagDeletedBundleCredential
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"bundle_credential_deleted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "bundle_credential_deleted";

        /// <summary>
        /// The identifier the credential had.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bundle_credential_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BundleCredentialId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagDeletedBundleCredential" /> class.
        /// </summary>
        /// <param name="bundleCredentialId">
        /// The identifier the credential had.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagDeletedBundleCredential(
            string bundleCredentialId,
            string type = "bundle_credential_deleted")
        {
            this.Type = type;
            this.BundleCredentialId = bundleCredentialId ?? throw new global::System.ArgumentNullException(nameof(bundleCredentialId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagDeletedBundleCredential" /> class.
        /// </summary>
        public BetaClaudeTagDeletedBundleCredential()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaClaudeTagDeletedBundleCredential"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaClaudeTagDeletedBundleCredential FromBundleCredentialId(string bundleCredentialId)
        {
            return new BetaClaudeTagDeletedBundleCredential
            {
                BundleCredentialId = bundleCredentialId,
            };
        }

    }
}