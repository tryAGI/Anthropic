
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A header for a credential to send.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialHeaderParam
    {
        /// <summary>
        /// An HTTP header name, up to 128 bytes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The header's whole value, with any scheme, as in `Bearer sk_...`. Up to 8,192 bytes. Never returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialHeaderParam" /> class.
        /// </summary>
        /// <param name="name">
        /// An HTTP header name, up to 128 bytes.
        /// </param>
        /// <param name="value">
        /// The header's whole value, with any scheme, as in `Bearer sk_...`. Up to 8,192 bytes. Never returned.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialHeaderParam(
            string name,
            string value)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialHeaderParam" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialHeaderParam()
        {
        }

    }
}