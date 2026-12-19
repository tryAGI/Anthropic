
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The content of one or more images or documents in the request is corrupt, is not the kind of file that the block takes, or cannot be rendered. Replace or remove each block in `paths`, then retry. Token counting stops at the first PDF that fails, and then lists only that block.
    /// </summary>
    public sealed partial class BetaMediaProcessingFailedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"media_processing_failed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "media_processing_failed";

        /// <summary>
        /// The position of every image or document block you sent that failed with this code, in the order you sent them, nested blocks included, such as `messages.0.content.1`, or `messages.0.content.1.content.0` for a block in a `tool_result` block.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("paths")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Paths { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaMediaProcessingFailedErrorDetails" /> class.
        /// </summary>
        /// <param name="paths">
        /// The position of every image or document block you sent that failed with this code, in the order you sent them, nested blocks included, such as `messages.0.content.1`, or `messages.0.content.1.content.0` for a block in a `tool_result` block.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaMediaProcessingFailedErrorDetails(
            global::System.Collections.Generic.IList<string> paths,
            string errorCode = "media_processing_failed")
        {
            this.ErrorCode = errorCode;
            this.Paths = paths ?? throw new global::System.ArgumentNullException(nameof(paths));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaMediaProcessingFailedErrorDetails" /> class.
        /// </summary>
        public BetaMediaProcessingFailedErrorDetails()
        {
        }

    }
}