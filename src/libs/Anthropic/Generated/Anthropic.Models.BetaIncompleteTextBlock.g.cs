
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaIncompleteTextBlock
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("citations")]
        public global::System.Collections.Generic.IList<global::Anthropic.CitationsVariant1Item5>? Citations { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Default Value: incomplete_text
        /// </summary>
        /// <default>"incomplete_text"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "incomplete_text";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIncompleteTextBlock" /> class.
        /// </summary>
        /// <param name="text"></param>
        /// <param name="citations"></param>
        /// <param name="type">
        /// Default Value: incomplete_text
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIncompleteTextBlock(
            string text,
            global::System.Collections.Generic.IList<global::Anthropic.CitationsVariant1Item5>? citations,
            string type = "incomplete_text")
        {
            this.Citations = citations;
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIncompleteTextBlock" /> class.
        /// </summary>
        public BetaIncompleteTextBlock()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaIncompleteTextBlock"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaIncompleteTextBlock FromText(string text)
        {
            return new BetaIncompleteTextBlock
            {
                Text = text,
            };
        }

    }
}