
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaContentBlockStopEvent
    {
        /// <summary>
        /// `true` when the block is left out of `content`, because the response stopped or a fallback model took over before the block was complete. A `fallback` block that follows has the same `index`. Do not run an incomplete `tool_use` block, or parse the input of an incomplete `tool_use`, `server_tool_use` or `mcp_tool_use` block. `false` when the block is in `content`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("incomplete")]
        public bool? Incomplete { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Index { get; set; }

        /// <summary>
        /// Default Value: content_block_stop
        /// </summary>
        /// <default>"content_block_stop"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "content_block_stop";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaContentBlockStopEvent" /> class.
        /// </summary>
        /// <param name="index"></param>
        /// <param name="incomplete">
        /// `true` when the block is left out of `content`, because the response stopped or a fallback model took over before the block was complete. A `fallback` block that follows has the same `index`. Do not run an incomplete `tool_use` block, or parse the input of an incomplete `tool_use`, `server_tool_use` or `mcp_tool_use` block. `false` when the block is in `content`.
        /// </param>
        /// <param name="type">
        /// Default Value: content_block_stop
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaContentBlockStopEvent(
            int index,
            bool? incomplete,
            string type = "content_block_stop")
        {
            this.Incomplete = incomplete;
            this.Index = index;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaContentBlockStopEvent" /> class.
        /// </summary>
        public BetaContentBlockStopEvent()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaContentBlockStopEvent"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaContentBlockStopEvent FromIndex(int index)
        {
            return new BetaContentBlockStopEvent
            {
                Index = index,
            };
        }

    }
}