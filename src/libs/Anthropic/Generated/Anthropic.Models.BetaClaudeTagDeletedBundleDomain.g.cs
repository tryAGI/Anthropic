
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Confirms that a Bundle Domain was deleted.
    /// </summary>
    public sealed partial class BetaClaudeTagDeletedBundleDomain
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"bundle_domain_deleted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "bundle_domain_deleted";

        /// <summary>
        /// The identifier the Bundle Domain had.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bundle_domain_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BundleDomainId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagDeletedBundleDomain" /> class.
        /// </summary>
        /// <param name="bundleDomainId">
        /// The identifier the Bundle Domain had.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagDeletedBundleDomain(
            string bundleDomainId,
            string type = "bundle_domain_deleted")
        {
            this.Type = type;
            this.BundleDomainId = bundleDomainId ?? throw new global::System.ArgumentNullException(nameof(bundleDomainId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagDeletedBundleDomain" /> class.
        /// </summary>
        public BetaClaudeTagDeletedBundleDomain()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaClaudeTagDeletedBundleDomain"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaClaudeTagDeletedBundleDomain FromBundleDomainId(string bundleDomainId)
        {
            return new BetaClaudeTagDeletedBundleDomain
            {
                BundleDomainId = bundleDomainId,
            };
        }

    }
}