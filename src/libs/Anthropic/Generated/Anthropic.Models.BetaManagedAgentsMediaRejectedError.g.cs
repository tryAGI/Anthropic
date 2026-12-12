
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The agent went on without an image or document, because a model request was rejected for a cause that has no type of its own. The image or document may be fine.<br/>
    /// Example: {"type":"media_rejected_error","message":"The agent went on without an image or document after a model request was rejected. The image or document may be fine.","retry_status":{"type":"retrying"},"event_id":"sevt_011CZkZXy8kGbPEW7fRoP1vU","content_index":1}
    /// </summary>
    public sealed partial class BetaManagedAgentsMediaRejectedError
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"media_rejected_error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "media_rejected_error";

        /// <summary>
        /// Human-readable error description.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// What the client should do next. Always `retrying`: the session keeps running without the content block.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retry_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsRetryStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsRetryStatus RetryStatus { get; set; }

        /// <summary>
        /// The `id` of the event whose `content` holds the block. Null when the event is not known.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_id")]
        public string? EventId { get; set; }

        /// <summary>
        /// The block's zero-based position in that event's `content`. Null when the position is not known.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content_index")]
        public int? ContentIndex { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsMediaRejectedError" /> class.
        /// </summary>
        /// <param name="message">
        /// Human-readable error description.
        /// </param>
        /// <param name="retryStatus">
        /// What the client should do next. Always `retrying`: the session keeps running without the content block.
        /// </param>
        /// <param name="eventId">
        /// The `id` of the event whose `content` holds the block. Null when the event is not known.
        /// </param>
        /// <param name="contentIndex">
        /// The block's zero-based position in that event's `content`. Null when the position is not known.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsMediaRejectedError(
            string message,
            global::Anthropic.BetaManagedAgentsRetryStatus retryStatus,
            string? eventId,
            int? contentIndex,
            string type = "media_rejected_error")
        {
            this.Type = type;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.RetryStatus = retryStatus;
            this.EventId = eventId;
            this.ContentIndex = contentIndex;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsMediaRejectedError" /> class.
        /// </summary>
        public BetaManagedAgentsMediaRejectedError()
        {
        }

    }
}