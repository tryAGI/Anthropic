
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An image from an MCP tool's result, sent back from an earlier response.
    /// </summary>
    public sealed partial class BetaRequestMCPImageBlock
    {
        /// <summary>
        /// The image's media type and base64 data.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaBase64ImageSource Source { get; set; }

        /// <summary>
        /// Configures the transformations the server applies to this image before the model observes it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transformations")]
        public global::Anthropic.BetaRequestImageTransformations? Transformations { get; set; }

        /// <summary>
        ///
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
        /// Initializes a new instance of the <see cref="BetaRequestMCPImageBlock" /> class.
        /// </summary>
        /// <param name="source">
        /// The image's media type and base64 data.
        /// </param>
        /// <param name="transformations">
        /// Configures the transformations the server applies to this image before the model observes it.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaRequestMCPImageBlock(
            global::Anthropic.BetaBase64ImageSource source,
            global::Anthropic.BetaRequestImageTransformations? transformations,
            string type = "image")
        {
            this.Source = source ?? throw new global::System.ArgumentNullException(nameof(source));
            this.Transformations = transformations;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaRequestMCPImageBlock" /> class.
        /// </summary>
        public BetaRequestMCPImageBlock()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaRequestMCPImageBlock"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaRequestMCPImageBlock FromSource(global::Anthropic.BetaBase64ImageSource source)
        {
            return new BetaRequestMCPImageBlock
            {
                Source = source,
            };
        }

    }
}