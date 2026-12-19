
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A summary that stands in for the messages it summarizes.<br/>
    /// A block that carries a `signature` (the compact-2026-09-04 beta) never has<br/>
    /// null content. A block without a `signature` has null content when no<br/>
    /// summary was produced. A block with null content can be sent back as<br/>
    /// returned, and the server ignores it.
    /// </summary>
    public sealed partial class BetaResponseCompactionBlock
    {
        /// <summary>
        /// The summary text, or null when no summary was produced. Never null on a block that carries a `signature`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public string? Content { get; set; }

        /// <summary>
        /// Opaque metadata from prior compaction, to be round-tripped verbatim<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encrypted_content")]
        public string? EncryptedContent { get; set; }

        /// <summary>
        /// Signature over the summary, to be sent back with the block verbatim
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("signature")]
        public string? Signature { get; set; }

        /// <summary>
        /// Under compact-2026-09-04, the `tool_addition` and `tool_removal` blocks that take the request's `tools` to the tool set in effect when the summarized messages end. Absent, never `[]`, when those messages held no tool block or the server did not record the changes. The request's `tools` then apply after the summary, and a caller that still needs the changes sends them itself in a `role: "system"` message after the block. Send the block back unchanged. `null` and `[]` sent back mean absent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_changes")]
        public global::System.Collections.Generic.IList<global::Anthropic.ToolChangesVariant1Item2>? ToolChanges { get; set; }

        /// <summary>
        /// Default Value: compaction
        /// </summary>
        /// <default>"compaction"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "compaction";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseCompactionBlock" /> class.
        /// </summary>
        /// <param name="content">
        /// The summary text, or null when no summary was produced. Never null on a block that carries a `signature`.
        /// </param>
        /// <param name="encryptedContent">
        /// Opaque metadata from prior compaction, to be round-tripped verbatim<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="signature">
        /// Signature over the summary, to be sent back with the block verbatim
        /// </param>
        /// <param name="toolChanges">
        /// Under compact-2026-09-04, the `tool_addition` and `tool_removal` blocks that take the request's `tools` to the tool set in effect when the summarized messages end. Absent, never `[]`, when those messages held no tool block or the server did not record the changes. The request's `tools` then apply after the summary, and a caller that still needs the changes sends them itself in a `role: "system"` message after the block. Send the block back unchanged. `null` and `[]` sent back mean absent.
        /// </param>
        /// <param name="type">
        /// Default Value: compaction
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResponseCompactionBlock(
            string? content,
            string? encryptedContent,
            string? signature,
            global::System.Collections.Generic.IList<global::Anthropic.ToolChangesVariant1Item2>? toolChanges,
            string type = "compaction")
        {
            this.Content = content;
            this.EncryptedContent = encryptedContent;
            this.Signature = signature;
            this.ToolChanges = toolChanges;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseCompactionBlock" /> class.
        /// </summary>
        public BetaResponseCompactionBlock()
        {
        }

    }
}