
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaIncompleteThinkingBlock
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thinking")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Thinking { get; set; }

        /// <summary>
        /// Default Value: incomplete_thinking
        /// </summary>
        /// <default>"incomplete_thinking"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "incomplete_thinking";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIncompleteThinkingBlock" /> class.
        /// </summary>
        /// <param name="thinking"></param>
        /// <param name="type">
        /// Default Value: incomplete_thinking
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIncompleteThinkingBlock(
            string thinking,
            string type = "incomplete_thinking")
        {
            this.Thinking = thinking ?? throw new global::System.ArgumentNullException(nameof(thinking));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIncompleteThinkingBlock" /> class.
        /// </summary>
        public BetaIncompleteThinkingBlock()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaIncompleteThinkingBlock"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaIncompleteThinkingBlock FromThinking(string thinking)
        {
            return new BetaIncompleteThinkingBlock
            {
                Thinking = thinking,
            };
        }

    }
}