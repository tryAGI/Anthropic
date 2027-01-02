
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Let the requests through.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleDomainAllow
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"allow"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "allow";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleDomainAllow" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleDomainAllow(
            string type = "allow")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleDomainAllow" /> class.
        /// </summary>
        public BetaClaudeTagBundleDomainAllow()
        {
        }

    }
}