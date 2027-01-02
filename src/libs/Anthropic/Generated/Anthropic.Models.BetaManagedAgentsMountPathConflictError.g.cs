
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The `mount_path` of an `s3_mount` or `s3_object` is at, above, or under a mount the sandbox already holds. An `s3_object` under storage kept for this session alone, such as AgentCore session storage, is not a conflict. A retry cannot clear the conflict: create a new session with another path, or change the sandbox.
    /// </summary>
    public sealed partial class BetaManagedAgentsMountPathConflictError
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"mount_path_conflict_error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "mount_path_conflict_error";

        /// <summary>
        /// Human-readable error description.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// What the client should do next. Always `exhausted`. Create a new session with another path, or change the sandbox. This error can end a running turn with the stop reason `retries_exhausted`. If the session is already idle, it keeps its stop reason, and no `session.status_idle` event follows.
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
        /// Initializes a new instance of the <see cref="BetaManagedAgentsMountPathConflictError" /> class.
        /// </summary>
        /// <param name="message">
        /// Human-readable error description.
        /// </param>
        /// <param name="retryStatus">
        /// What the client should do next. Always `exhausted`. Create a new session with another path, or change the sandbox. This error can end a running turn with the stop reason `retries_exhausted`. If the session is already idle, it keeps its stop reason, and no `session.status_idle` event follows.
        /// </param>
        /// <param name="path">
        /// The `mount_path` of the entry that failed. Null when it could not be identified.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsMountPathConflictError(
            string message,
            global::Anthropic.BetaManagedAgentsRetryStatus retryStatus,
            string? path,
            string type = "mount_path_conflict_error")
        {
            this.Type = type;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.RetryStatus = retryStatus;
            this.Path = path;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsMountPathConflictError" /> class.
        /// </summary>
        public BetaManagedAgentsMountPathConflictError()
        {
        }

    }
}