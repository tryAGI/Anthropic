
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A copy failed, and no more specific error type describes the cause. An object over the `s3_object` size limits is one such cause. No tool runs in the sandbox until it starts successfully.
    /// </summary>
    public sealed partial class BetaManagedAgentsS3CopyError
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"s3_copy_error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "s3_copy_error";

        /// <summary>
        /// Human-readable error description.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// What the client should do next. Always `exhausted`. Fix the cause before trying again. This error can end a running turn with the stop reason `retries_exhausted`. To retry, send a new message, which tries the mounts and copies again. Messages the session already accepted are kept, so do not send them again. If the session is already idle, it keeps its stop reason, and no `session.status_idle` event follows.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retry_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsRetryStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsRetryStatus RetryStatus { get; set; }

        /// <summary>
        /// The `mount_path` of the entry that failed. Null when it could not be identified.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public string? Path { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3CopyError" /> class.
        /// </summary>
        /// <param name="message">
        /// Human-readable error description.
        /// </param>
        /// <param name="retryStatus">
        /// What the client should do next. Always `exhausted`. Fix the cause before trying again. This error can end a running turn with the stop reason `retries_exhausted`. To retry, send a new message, which tries the mounts and copies again. Messages the session already accepted are kept, so do not send them again. If the session is already idle, it keeps its stop reason, and no `session.status_idle` event follows.
        /// </param>
        /// <param name="path">
        /// The `mount_path` of the entry that failed. Null when it could not be identified.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsS3CopyError(
            string message,
            global::Anthropic.BetaManagedAgentsRetryStatus retryStatus,
            string? path,
            string type = "s3_copy_error")
        {
            this.Type = type;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.RetryStatus = retryStatus;
            this.Path = path;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3CopyError" /> class.
        /// </summary>
        public BetaManagedAgentsS3CopyError()
        {
        }

    }
}