
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Image content, specified directly as base64 data. Amazon Bedrock does not take an image by URL or by file ID.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockImageBlock
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"image"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "image";

        /// <summary>
        /// The source of the image data.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsBedrockImageSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsBedrockImageSource Source { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockImageBlock" /> class.
        /// </summary>
        /// <param name="source">
        /// The source of the image data.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockImageBlock(
            global::Anthropic.BetaManagedAgentsBedrockImageSource source,
            string type = "image")
        {
            this.Type = type;
            this.Source = source;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockImageBlock" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockImageBlock()
        {
        }

    }
}