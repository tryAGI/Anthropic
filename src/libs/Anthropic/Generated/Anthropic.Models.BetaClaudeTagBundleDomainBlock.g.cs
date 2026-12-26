
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Refuse the requests.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleDomainBlock
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"block"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "block";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleDomainBlock" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleDomainBlock(
            string type = "block")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleDomainBlock" /> class.
        /// </summary>
        public BetaClaudeTagBundleDomainBlock()
        {
        }

    }
}