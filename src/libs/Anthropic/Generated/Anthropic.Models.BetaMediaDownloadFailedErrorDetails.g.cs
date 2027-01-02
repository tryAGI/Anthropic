
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// One or more images or documents in the request could not be downloaded from their URLs, and trying again is not expected to help. Fix the URL of each block in `paths`, send its content another way, or remove it, then retry.
    /// </summary>
    public sealed partial class BetaMediaDownloadFailedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"media_download_failed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "media_download_failed";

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
        /// Initializes a new instance of the <see cref="BetaMediaDownloadFailedErrorDetails" /> class.
        /// </summary>
        /// <param name="paths">
        /// The position of every image or document block you sent that failed with this code, in the order you sent them, nested blocks included, such as `messages.0.content.1`, or `messages.0.content.1.content.0` for a block in a `tool_result` block.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaMediaDownloadFailedErrorDetails(
            global::System.Collections.Generic.IList<string> paths,
            string errorCode = "media_download_failed")
        {
            this.ErrorCode = errorCode;
            this.Paths = paths ?? throw new global::System.ArgumentNullException(nameof(paths));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaMediaDownloadFailedErrorDetails" /> class.
        /// </summary>
        public BetaMediaDownloadFailedErrorDetails()
        {
        }

    }
}