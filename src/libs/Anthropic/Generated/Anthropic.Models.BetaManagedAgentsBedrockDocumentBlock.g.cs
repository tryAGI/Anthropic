
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Document content, specified directly as base64 data or as text. Amazon Bedrock does not take a document by URL or by file ID. A base64 document must be a PDF, with `media_type` set to `application/pdf`.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockDocumentBlock
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"document"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "document";

        /// <summary>
        /// The source of the document data.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsBedrockDocumentSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsBedrockDocumentSource Source { get; set; }

        /// <summary>
        /// The title of the document.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// Additional context about the document for the model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context")]
        public string? Context { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockDocumentBlock" /> class.
        /// </summary>
        /// <param name="source">
        /// The source of the document data.
        /// </param>
        /// <param name="title">
        /// The title of the document.
        /// </param>
        /// <param name="context">
        /// Additional context about the document for the model.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockDocumentBlock(
            global::Anthropic.BetaManagedAgentsBedrockDocumentSource source,
            string? title,
            string? context,
            string type = "document")
        {
            this.Type = type;
            this.Source = source;
            this.Title = title;
            this.Context = context;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockDocumentBlock" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockDocumentBlock()
        {
        }

    }
}