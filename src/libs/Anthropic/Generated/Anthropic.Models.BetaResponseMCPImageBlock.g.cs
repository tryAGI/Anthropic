
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An image that an MCP tool returned. A `text` block takes the place of an image that is left out.
    /// </summary>
    public sealed partial class BetaResponseMCPImageBlock
    {
        /// <summary>
        /// The image's media type and base64 data.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaBase64ImageSource Source { get; set; }

        /// <summary>
        /// Default Value: image
        /// </summary>
        /// <default>"image"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "image";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseMCPImageBlock" /> class.
        /// </summary>
        /// <param name="source">
        /// The image's media type and base64 data.
        /// </param>
        /// <param name="type">
        /// Default Value: image
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResponseMCPImageBlock(
            global::Anthropic.BetaBase64ImageSource source,
            string type = "image")
        {
            this.Source = source ?? throw new global::System.ArgumentNullException(nameof(source));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseMCPImageBlock" /> class.
        /// </summary>
        public BetaResponseMCPImageBlock()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaResponseMCPImageBlock"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaResponseMCPImageBlock FromSource(global::Anthropic.BetaBase64ImageSource source)
        {
            return new BetaResponseMCPImageBlock
            {
                Source = source,
            };
        }

    }
}