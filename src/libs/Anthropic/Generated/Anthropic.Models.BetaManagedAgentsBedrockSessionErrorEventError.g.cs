#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockSessionErrorEventError : global::System.IEquatable<BetaManagedAgentsBedrockSessionErrorEventError>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType? Type { get; }

        /// <summary>
        /// An unknown or unexpected error occurred during session execution. A fallback variant; clients that don't recognize a new error code can match on `retry_status` and `message` alone.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsUnknownError? UnknownError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsUnknownError? UnknownError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UnknownError))]
#endif
        public bool IsUnknownError => UnknownError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUnknownError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsUnknownError? value)
        {
            value = UnknownError;
            return IsUnknownError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsUnknownError PickUnknownError() => UnknownError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UnknownError' but the value was {ToString()}.");

        /// <summary>
        /// The model is currently overloaded. Emitted after automatic retries are exhausted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsModelOverloadedError? ModelOverloadedError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsModelOverloadedError? ModelOverloadedError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelOverloadedError))]
#endif
        public bool IsModelOverloadedError => ModelOverloadedError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelOverloadedError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsModelOverloadedError? value)
        {
            value = ModelOverloadedError;
            return IsModelOverloadedError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsModelOverloadedError PickModelOverloadedError() => ModelOverloadedError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelOverloadedError' but the value was {ToString()}.");

        /// <summary>
        /// The model request was rate-limited.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsModelRateLimitedError? ModelRateLimitedError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsModelRateLimitedError? ModelRateLimitedError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelRateLimitedError))]
#endif
        public bool IsModelRateLimitedError => ModelRateLimitedError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelRateLimitedError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsModelRateLimitedError? value)
        {
            value = ModelRateLimitedError;
            return IsModelRateLimitedError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsModelRateLimitedError PickModelRateLimitedError() => ModelRateLimitedError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelRateLimitedError' but the value was {ToString()}.");

        /// <summary>
        /// A model request failed for a reason other than overload or rate-limiting.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsModelRequestFailedError? ModelRequestFailedError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsModelRequestFailedError? ModelRequestFailedError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelRequestFailedError))]
#endif
        public bool IsModelRequestFailedError => ModelRequestFailedError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelRequestFailedError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsModelRequestFailedError? value)
        {
            value = ModelRequestFailedError;
            return IsModelRequestFailedError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsModelRequestFailedError PickModelRequestFailedError() => ModelRequestFailedError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelRequestFailedError' but the value was {ToString()}.");

        /// <summary>
        /// Failed to connect to an MCP server.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsMcpConnectionFailedError? McpConnectionFailedError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsMcpConnectionFailedError? McpConnectionFailedError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpConnectionFailedError))]
#endif
        public bool IsMcpConnectionFailedError => McpConnectionFailedError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpConnectionFailedError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsMcpConnectionFailedError? value)
        {
            value = McpConnectionFailedError;
            return IsMcpConnectionFailedError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMcpConnectionFailedError PickMcpConnectionFailedError() => McpConnectionFailedError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpConnectionFailedError' but the value was {ToString()}.");

        /// <summary>
        /// Authentication to an MCP server failed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError? McpAuthenticationFailedError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError? McpAuthenticationFailedError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpAuthenticationFailedError))]
#endif
        public bool IsMcpAuthenticationFailedError => McpAuthenticationFailedError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpAuthenticationFailedError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError? value)
        {
            value = McpAuthenticationFailedError;
            return IsMcpAuthenticationFailedError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError PickMcpAuthenticationFailedError() => McpAuthenticationFailedError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpAuthenticationFailedError' but the value was {ToString()}.");

        /// <summary>
        /// The turn stopped at one of two limits on tool use, not because a request failed. One limit is on tool-use rounds (one model response that calls tools, plus running those tools, is one round). The other is on model responses in a row that each request a single tool call and are cut off by the model's output or context limit before the call is complete. None of those calls runs. `message` states the limit that applied. The thread goes idle with `stop_reason: retries_exhausted` (a child thread then terminates); the next `user.message` starts a new turn. If the session has `async_tools` enabled, the thread can stay `running` first. It can also go idle with `requires_action`, without terminating, if a tool call still waits on the client.<br/>
        /// Example: {"type":"tool_use_limit_reached_error","message":"This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.","retry_status":{"type":"exhausted"}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsToolUseLimitReachedError? ToolUseLimitReachedError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsToolUseLimitReachedError? ToolUseLimitReachedError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolUseLimitReachedError))]
#endif
        public bool IsToolUseLimitReachedError => ToolUseLimitReachedError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolUseLimitReachedError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsToolUseLimitReachedError? value)
        {
            value = ToolUseLimitReachedError;
            return IsToolUseLimitReachedError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsToolUseLimitReachedError PickToolUseLimitReachedError() => ToolUseLimitReachedError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolUseLimitReachedError' but the value was {ToString()}.");

        /// <summary>
        /// The turn stopped because the context was compacted the maximum number of times in a row without the model producing a message or a tool call, not because a request failed. The thread goes idle with `stop_reason: retries_exhausted` (a child thread then terminates); the next `user.message` starts a new turn. If the session has `async_tools` enabled, the thread can stay `running` first. It can also go idle with `requires_action`, without terminating, if a tool call still waits on the client.<br/>
        /// Example: {"type":"compaction_limit_reached_error","message":"This turn stopped because the context was compacted the maximum number of times in a row without the model producing a message or a tool call. Nothing failed. This can happen when content sent with every request, such as a large system prompt, leaves too little room for the conversation. Send the session a new message to continue; nothing from the stopped turn is discarded.","retry_status":{"type":"exhausted"}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsCompactionLimitReachedError? CompactionLimitReachedError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsCompactionLimitReachedError? CompactionLimitReachedError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CompactionLimitReachedError))]
#endif
        public bool IsCompactionLimitReachedError => CompactionLimitReachedError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCompactionLimitReachedError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsCompactionLimitReachedError? value)
        {
            value = CompactionLimitReachedError;
            return IsCompactionLimitReachedError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsCompactionLimitReachedError PickCompactionLimitReachedError() => CompactionLimitReachedError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CompactionLimitReachedError' but the value was {ToString()}.");

        /// <summary>
        /// S3 refused the sandbox's execution role, or the bucket does not belong to the account that created the session. No tool runs in the sandbox until it starts successfully.<br/>
        /// Example: {"type":"s3_access_denied_error","message":"S3 refused the execution role of the sandbox.","retry_status":{"type":"exhausted"},"path":"/mnt/claim"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsS3AccessDeniedError? S3AccessDeniedError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsS3AccessDeniedError? S3AccessDeniedError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(S3AccessDeniedError))]
#endif
        public bool IsS3AccessDeniedError => S3AccessDeniedError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickS3AccessDeniedError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsS3AccessDeniedError? value)
        {
            value = S3AccessDeniedError;
            return IsS3AccessDeniedError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsS3AccessDeniedError PickS3AccessDeniedError() => S3AccessDeniedError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'S3AccessDeniedError' but the value was {ToString()}.");

        /// <summary>
        /// The bucket of a mount, or the object of a copy, does not exist. No tool runs in the sandbox until it starts successfully.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsS3NotFoundError? S3NotFoundError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsS3NotFoundError? S3NotFoundError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(S3NotFoundError))]
#endif
        public bool IsS3NotFoundError => S3NotFoundError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickS3NotFoundError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsS3NotFoundError? value)
        {
            value = S3NotFoundError;
            return IsS3NotFoundError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsS3NotFoundError PickS3NotFoundError() => S3NotFoundError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'S3NotFoundError' but the value was {ToString()}.");

        /// <summary>
        /// A mount failed, and no more specific error type describes the cause. It can also be sent, with a null `path`, when the sandbox is not ready in time. No tool runs in the sandbox until it starts successfully.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsS3MountError? S3MountError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsS3MountError? S3MountError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(S3MountError))]
#endif
        public bool IsS3MountError => S3MountError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickS3MountError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsS3MountError? value)
        {
            value = S3MountError;
            return IsS3MountError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsS3MountError PickS3MountError() => S3MountError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'S3MountError' but the value was {ToString()}.");

        /// <summary>
        /// A copy failed, and no more specific error type describes the cause. An object over the `s3_object` size limits is one such cause. No tool runs in the sandbox until it starts successfully.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsS3CopyError? S3CopyError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsS3CopyError? S3CopyError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(S3CopyError))]
#endif
        public bool IsS3CopyError => S3CopyError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickS3CopyError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsS3CopyError? value)
        {
            value = S3CopyError;
            return IsS3CopyError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsS3CopyError PickS3CopyError() => S3CopyError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'S3CopyError' but the value was {ToString()}.");

        /// <summary>
        /// The `mount_path` of an `s3_mount` or `s3_object` is at, above, or under a mount the sandbox already holds. An `s3_object` under storage kept for this session alone, such as AgentCore session storage, is not a conflict. A retry cannot clear the conflict: create a new session with another path, or change the sandbox.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsMountPathConflictError? MountPathConflictError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsMountPathConflictError? MountPathConflictError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MountPathConflictError))]
#endif
        public bool IsMountPathConflictError => MountPathConflictError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMountPathConflictError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsMountPathConflictError? value)
        {
            value = MountPathConflictError;
            return IsMountPathConflictError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMountPathConflictError PickMountPathConflictError() => MountPathConflictError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MountPathConflictError' but the value was {ToString()}.");

        /// <summary>
        /// `working_directory` does not exist, and the user the session's tools run as may not create it. A retry cannot clear it: create a new session with another path, or change the sandbox.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsWorkingDirectoryError? WorkingDirectoryError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsWorkingDirectoryError? WorkingDirectoryError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WorkingDirectoryError))]
#endif
        public bool IsWorkingDirectoryError => WorkingDirectoryError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWorkingDirectoryError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsWorkingDirectoryError? value)
        {
            value = WorkingDirectoryError;
            return IsWorkingDirectoryError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsWorkingDirectoryError PickWorkingDirectoryError() => WorkingDirectoryError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WorkingDirectoryError' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsUnknownError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsUnknownError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsUnknownError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.UnknownError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsUnknownError? value)
        {
            UnknownError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromUnknownError(global::Anthropic.BetaManagedAgentsUnknownError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsModelOverloadedError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsModelOverloadedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsModelOverloadedError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.ModelOverloadedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsModelOverloadedError? value)
        {
            ModelOverloadedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromModelOverloadedError(global::Anthropic.BetaManagedAgentsModelOverloadedError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsModelRateLimitedError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsModelRateLimitedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsModelRateLimitedError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.ModelRateLimitedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsModelRateLimitedError? value)
        {
            ModelRateLimitedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromModelRateLimitedError(global::Anthropic.BetaManagedAgentsModelRateLimitedError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsModelRequestFailedError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsModelRequestFailedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsModelRequestFailedError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.ModelRequestFailedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsModelRequestFailedError? value)
        {
            ModelRequestFailedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromModelRequestFailedError(global::Anthropic.BetaManagedAgentsModelRequestFailedError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsMcpConnectionFailedError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsMcpConnectionFailedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMcpConnectionFailedError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.McpConnectionFailedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsMcpConnectionFailedError? value)
        {
            McpConnectionFailedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromMcpConnectionFailedError(global::Anthropic.BetaManagedAgentsMcpConnectionFailedError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.McpAuthenticationFailedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError? value)
        {
            McpAuthenticationFailedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromMcpAuthenticationFailedError(global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsToolUseLimitReachedError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsToolUseLimitReachedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsToolUseLimitReachedError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.ToolUseLimitReachedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsToolUseLimitReachedError? value)
        {
            ToolUseLimitReachedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromToolUseLimitReachedError(global::Anthropic.BetaManagedAgentsToolUseLimitReachedError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsCompactionLimitReachedError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsCompactionLimitReachedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsCompactionLimitReachedError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.CompactionLimitReachedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsCompactionLimitReachedError? value)
        {
            CompactionLimitReachedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromCompactionLimitReachedError(global::Anthropic.BetaManagedAgentsCompactionLimitReachedError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsS3AccessDeniedError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsS3AccessDeniedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsS3AccessDeniedError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.S3AccessDeniedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsS3AccessDeniedError? value)
        {
            S3AccessDeniedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromS3AccessDeniedError(global::Anthropic.BetaManagedAgentsS3AccessDeniedError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsS3NotFoundError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsS3NotFoundError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsS3NotFoundError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.S3NotFoundError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsS3NotFoundError? value)
        {
            S3NotFoundError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromS3NotFoundError(global::Anthropic.BetaManagedAgentsS3NotFoundError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsS3MountError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsS3MountError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsS3MountError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.S3MountError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsS3MountError? value)
        {
            S3MountError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromS3MountError(global::Anthropic.BetaManagedAgentsS3MountError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsS3CopyError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsS3CopyError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsS3CopyError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.S3CopyError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsS3CopyError? value)
        {
            S3CopyError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromS3CopyError(global::Anthropic.BetaManagedAgentsS3CopyError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsMountPathConflictError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsMountPathConflictError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMountPathConflictError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.MountPathConflictError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsMountPathConflictError? value)
        {
            MountPathConflictError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromMountPathConflictError(global::Anthropic.BetaManagedAgentsMountPathConflictError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsWorkingDirectoryError value) => new BetaManagedAgentsBedrockSessionErrorEventError((global::Anthropic.BetaManagedAgentsWorkingDirectoryError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsWorkingDirectoryError?(BetaManagedAgentsBedrockSessionErrorEventError @this) => @this.WorkingDirectoryError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(global::Anthropic.BetaManagedAgentsWorkingDirectoryError? value)
        {
            WorkingDirectoryError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventError FromWorkingDirectoryError(global::Anthropic.BetaManagedAgentsWorkingDirectoryError? value) => new BetaManagedAgentsBedrockSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionErrorEventError(
            global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsUnknownError? unknownError,
            global::Anthropic.BetaManagedAgentsModelOverloadedError? modelOverloadedError,
            global::Anthropic.BetaManagedAgentsModelRateLimitedError? modelRateLimitedError,
            global::Anthropic.BetaManagedAgentsModelRequestFailedError? modelRequestFailedError,
            global::Anthropic.BetaManagedAgentsMcpConnectionFailedError? mcpConnectionFailedError,
            global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError? mcpAuthenticationFailedError,
            global::Anthropic.BetaManagedAgentsToolUseLimitReachedError? toolUseLimitReachedError,
            global::Anthropic.BetaManagedAgentsCompactionLimitReachedError? compactionLimitReachedError,
            global::Anthropic.BetaManagedAgentsS3AccessDeniedError? s3AccessDeniedError,
            global::Anthropic.BetaManagedAgentsS3NotFoundError? s3NotFoundError,
            global::Anthropic.BetaManagedAgentsS3MountError? s3MountError,
            global::Anthropic.BetaManagedAgentsS3CopyError? s3CopyError,
            global::Anthropic.BetaManagedAgentsMountPathConflictError? mountPathConflictError,
            global::Anthropic.BetaManagedAgentsWorkingDirectoryError? workingDirectoryError
            )
        {
            Type = type;

            UnknownError = unknownError;
            ModelOverloadedError = modelOverloadedError;
            ModelRateLimitedError = modelRateLimitedError;
            ModelRequestFailedError = modelRequestFailedError;
            McpConnectionFailedError = mcpConnectionFailedError;
            McpAuthenticationFailedError = mcpAuthenticationFailedError;
            ToolUseLimitReachedError = toolUseLimitReachedError;
            CompactionLimitReachedError = compactionLimitReachedError;
            S3AccessDeniedError = s3AccessDeniedError;
            S3NotFoundError = s3NotFoundError;
            S3MountError = s3MountError;
            S3CopyError = s3CopyError;
            MountPathConflictError = mountPathConflictError;
            WorkingDirectoryError = workingDirectoryError;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            WorkingDirectoryError as object ??
            MountPathConflictError as object ??
            S3CopyError as object ??
            S3MountError as object ??
            S3NotFoundError as object ??
            S3AccessDeniedError as object ??
            CompactionLimitReachedError as object ??
            ToolUseLimitReachedError as object ??
            McpAuthenticationFailedError as object ??
            McpConnectionFailedError as object ??
            ModelRequestFailedError as object ??
            ModelRateLimitedError as object ??
            ModelOverloadedError as object ??
            UnknownError as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            UnknownError?.ToString() ??
            ModelOverloadedError?.ToString() ??
            ModelRateLimitedError?.ToString() ??
            ModelRequestFailedError?.ToString() ??
            McpConnectionFailedError?.ToString() ??
            McpAuthenticationFailedError?.ToString() ??
            ToolUseLimitReachedError?.ToString() ??
            CompactionLimitReachedError?.ToString() ??
            S3AccessDeniedError?.ToString() ??
            S3NotFoundError?.ToString() ??
            S3MountError?.ToString() ??
            S3CopyError?.ToString() ??
            MountPathConflictError?.ToString() ??
            WorkingDirectoryError?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsS3AccessDeniedError && !IsS3NotFoundError && !IsS3MountError && !IsS3CopyError && !IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsS3AccessDeniedError && !IsS3NotFoundError && !IsS3MountError && !IsS3CopyError && !IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && !IsModelOverloadedError && IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsS3AccessDeniedError && !IsS3NotFoundError && !IsS3MountError && !IsS3CopyError && !IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsS3AccessDeniedError && !IsS3NotFoundError && !IsS3MountError && !IsS3CopyError && !IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsS3AccessDeniedError && !IsS3NotFoundError && !IsS3MountError && !IsS3CopyError && !IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsS3AccessDeniedError && !IsS3NotFoundError && !IsS3MountError && !IsS3CopyError && !IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsS3AccessDeniedError && !IsS3NotFoundError && !IsS3MountError && !IsS3CopyError && !IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && IsCompactionLimitReachedError && !IsS3AccessDeniedError && !IsS3NotFoundError && !IsS3MountError && !IsS3CopyError && !IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && IsS3AccessDeniedError && !IsS3NotFoundError && !IsS3MountError && !IsS3CopyError && !IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsS3AccessDeniedError && IsS3NotFoundError && !IsS3MountError && !IsS3CopyError && !IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsS3AccessDeniedError && !IsS3NotFoundError && IsS3MountError && !IsS3CopyError && !IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsS3AccessDeniedError && !IsS3NotFoundError && !IsS3MountError && IsS3CopyError && !IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsS3AccessDeniedError && !IsS3NotFoundError && !IsS3MountError && !IsS3CopyError && IsMountPathConflictError && !IsWorkingDirectoryError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsS3AccessDeniedError && !IsS3NotFoundError && !IsS3MountError && !IsS3CopyError && !IsMountPathConflictError && IsWorkingDirectoryError;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsUnknownError, TResult>? unknownError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsModelOverloadedError, TResult>? modelOverloadedError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsModelRateLimitedError, TResult>? modelRateLimitedError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsModelRequestFailedError, TResult>? modelRequestFailedError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsMcpConnectionFailedError, TResult>? mcpConnectionFailedError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError, TResult>? mcpAuthenticationFailedError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsToolUseLimitReachedError, TResult>? toolUseLimitReachedError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsCompactionLimitReachedError, TResult>? compactionLimitReachedError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsS3AccessDeniedError, TResult>? s3AccessDeniedError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsS3NotFoundError, TResult>? s3NotFoundError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsS3MountError, TResult>? s3MountError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsS3CopyError, TResult>? s3CopyError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsMountPathConflictError, TResult>? mountPathConflictError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsWorkingDirectoryError, TResult>? workingDirectoryError = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UnknownError is { } __value0 && unknownError != null)
            {
                return unknownError(__value0);
            }
            else if (ModelOverloadedError is { } __value1 && modelOverloadedError != null)
            {
                return modelOverloadedError(__value1);
            }
            else if (ModelRateLimitedError is { } __value2 && modelRateLimitedError != null)
            {
                return modelRateLimitedError(__value2);
            }
            else if (ModelRequestFailedError is { } __value3 && modelRequestFailedError != null)
            {
                return modelRequestFailedError(__value3);
            }
            else if (McpConnectionFailedError is { } __value4 && mcpConnectionFailedError != null)
            {
                return mcpConnectionFailedError(__value4);
            }
            else if (McpAuthenticationFailedError is { } __value5 && mcpAuthenticationFailedError != null)
            {
                return mcpAuthenticationFailedError(__value5);
            }
            else if (ToolUseLimitReachedError is { } __value6 && toolUseLimitReachedError != null)
            {
                return toolUseLimitReachedError(__value6);
            }
            else if (CompactionLimitReachedError is { } __value7 && compactionLimitReachedError != null)
            {
                return compactionLimitReachedError(__value7);
            }
            else if (S3AccessDeniedError is { } __value8 && s3AccessDeniedError != null)
            {
                return s3AccessDeniedError(__value8);
            }
            else if (S3NotFoundError is { } __value9 && s3NotFoundError != null)
            {
                return s3NotFoundError(__value9);
            }
            else if (S3MountError is { } __value10 && s3MountError != null)
            {
                return s3MountError(__value10);
            }
            else if (S3CopyError is { } __value11 && s3CopyError != null)
            {
                return s3CopyError(__value11);
            }
            else if (MountPathConflictError is { } __value12 && mountPathConflictError != null)
            {
                return mountPathConflictError(__value12);
            }
            else if (WorkingDirectoryError is { } __value13 && workingDirectoryError != null)
            {
                return workingDirectoryError(__value13);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsUnknownError>? unknownError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsModelOverloadedError>? modelOverloadedError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsModelRateLimitedError>? modelRateLimitedError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsModelRequestFailedError>? modelRequestFailedError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsMcpConnectionFailedError>? mcpConnectionFailedError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError>? mcpAuthenticationFailedError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsToolUseLimitReachedError>? toolUseLimitReachedError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsCompactionLimitReachedError>? compactionLimitReachedError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsS3AccessDeniedError>? s3AccessDeniedError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsS3NotFoundError>? s3NotFoundError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsS3MountError>? s3MountError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsS3CopyError>? s3CopyError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsMountPathConflictError>? mountPathConflictError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsWorkingDirectoryError>? workingDirectoryError = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UnknownError is { } __value0)
            {
                unknownError?.Invoke(__value0);
            }
            else if (ModelOverloadedError is { } __value1)
            {
                modelOverloadedError?.Invoke(__value1);
            }
            else if (ModelRateLimitedError is { } __value2)
            {
                modelRateLimitedError?.Invoke(__value2);
            }
            else if (ModelRequestFailedError is { } __value3)
            {
                modelRequestFailedError?.Invoke(__value3);
            }
            else if (McpConnectionFailedError is { } __value4)
            {
                mcpConnectionFailedError?.Invoke(__value4);
            }
            else if (McpAuthenticationFailedError is { } __value5)
            {
                mcpAuthenticationFailedError?.Invoke(__value5);
            }
            else if (ToolUseLimitReachedError is { } __value6)
            {
                toolUseLimitReachedError?.Invoke(__value6);
            }
            else if (CompactionLimitReachedError is { } __value7)
            {
                compactionLimitReachedError?.Invoke(__value7);
            }
            else if (S3AccessDeniedError is { } __value8)
            {
                s3AccessDeniedError?.Invoke(__value8);
            }
            else if (S3NotFoundError is { } __value9)
            {
                s3NotFoundError?.Invoke(__value9);
            }
            else if (S3MountError is { } __value10)
            {
                s3MountError?.Invoke(__value10);
            }
            else if (S3CopyError is { } __value11)
            {
                s3CopyError?.Invoke(__value11);
            }
            else if (MountPathConflictError is { } __value12)
            {
                mountPathConflictError?.Invoke(__value12);
            }
            else if (WorkingDirectoryError is { } __value13)
            {
                workingDirectoryError?.Invoke(__value13);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsUnknownError>? unknownError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsModelOverloadedError>? modelOverloadedError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsModelRateLimitedError>? modelRateLimitedError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsModelRequestFailedError>? modelRequestFailedError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsMcpConnectionFailedError>? mcpConnectionFailedError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError>? mcpAuthenticationFailedError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsToolUseLimitReachedError>? toolUseLimitReachedError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsCompactionLimitReachedError>? compactionLimitReachedError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsS3AccessDeniedError>? s3AccessDeniedError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsS3NotFoundError>? s3NotFoundError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsS3MountError>? s3MountError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsS3CopyError>? s3CopyError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsMountPathConflictError>? mountPathConflictError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsWorkingDirectoryError>? workingDirectoryError = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UnknownError is { } __value0)
            {
                unknownError?.Invoke(__value0);
            }
            else if (ModelOverloadedError is { } __value1)
            {
                modelOverloadedError?.Invoke(__value1);
            }
            else if (ModelRateLimitedError is { } __value2)
            {
                modelRateLimitedError?.Invoke(__value2);
            }
            else if (ModelRequestFailedError is { } __value3)
            {
                modelRequestFailedError?.Invoke(__value3);
            }
            else if (McpConnectionFailedError is { } __value4)
            {
                mcpConnectionFailedError?.Invoke(__value4);
            }
            else if (McpAuthenticationFailedError is { } __value5)
            {
                mcpAuthenticationFailedError?.Invoke(__value5);
            }
            else if (ToolUseLimitReachedError is { } __value6)
            {
                toolUseLimitReachedError?.Invoke(__value6);
            }
            else if (CompactionLimitReachedError is { } __value7)
            {
                compactionLimitReachedError?.Invoke(__value7);
            }
            else if (S3AccessDeniedError is { } __value8)
            {
                s3AccessDeniedError?.Invoke(__value8);
            }
            else if (S3NotFoundError is { } __value9)
            {
                s3NotFoundError?.Invoke(__value9);
            }
            else if (S3MountError is { } __value10)
            {
                s3MountError?.Invoke(__value10);
            }
            else if (S3CopyError is { } __value11)
            {
                s3CopyError?.Invoke(__value11);
            }
            else if (MountPathConflictError is { } __value12)
            {
                mountPathConflictError?.Invoke(__value12);
            }
            else if (WorkingDirectoryError is { } __value13)
            {
                workingDirectoryError?.Invoke(__value13);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                UnknownError,
                typeof(global::Anthropic.BetaManagedAgentsUnknownError),
                ModelOverloadedError,
                typeof(global::Anthropic.BetaManagedAgentsModelOverloadedError),
                ModelRateLimitedError,
                typeof(global::Anthropic.BetaManagedAgentsModelRateLimitedError),
                ModelRequestFailedError,
                typeof(global::Anthropic.BetaManagedAgentsModelRequestFailedError),
                McpConnectionFailedError,
                typeof(global::Anthropic.BetaManagedAgentsMcpConnectionFailedError),
                McpAuthenticationFailedError,
                typeof(global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError),
                ToolUseLimitReachedError,
                typeof(global::Anthropic.BetaManagedAgentsToolUseLimitReachedError),
                CompactionLimitReachedError,
                typeof(global::Anthropic.BetaManagedAgentsCompactionLimitReachedError),
                S3AccessDeniedError,
                typeof(global::Anthropic.BetaManagedAgentsS3AccessDeniedError),
                S3NotFoundError,
                typeof(global::Anthropic.BetaManagedAgentsS3NotFoundError),
                S3MountError,
                typeof(global::Anthropic.BetaManagedAgentsS3MountError),
                S3CopyError,
                typeof(global::Anthropic.BetaManagedAgentsS3CopyError),
                MountPathConflictError,
                typeof(global::Anthropic.BetaManagedAgentsMountPathConflictError),
                WorkingDirectoryError,
                typeof(global::Anthropic.BetaManagedAgentsWorkingDirectoryError),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(BetaManagedAgentsBedrockSessionErrorEventError other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsUnknownError?>.Default.Equals(UnknownError, other.UnknownError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsModelOverloadedError?>.Default.Equals(ModelOverloadedError, other.ModelOverloadedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsModelRateLimitedError?>.Default.Equals(ModelRateLimitedError, other.ModelRateLimitedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsModelRequestFailedError?>.Default.Equals(ModelRequestFailedError, other.ModelRequestFailedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMcpConnectionFailedError?>.Default.Equals(McpConnectionFailedError, other.McpConnectionFailedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError?>.Default.Equals(McpAuthenticationFailedError, other.McpAuthenticationFailedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsToolUseLimitReachedError?>.Default.Equals(ToolUseLimitReachedError, other.ToolUseLimitReachedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsCompactionLimitReachedError?>.Default.Equals(CompactionLimitReachedError, other.CompactionLimitReachedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsS3AccessDeniedError?>.Default.Equals(S3AccessDeniedError, other.S3AccessDeniedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsS3NotFoundError?>.Default.Equals(S3NotFoundError, other.S3NotFoundError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsS3MountError?>.Default.Equals(S3MountError, other.S3MountError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsS3CopyError?>.Default.Equals(S3CopyError, other.S3CopyError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMountPathConflictError?>.Default.Equals(MountPathConflictError, other.MountPathConflictError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsWorkingDirectoryError?>.Default.Equals(WorkingDirectoryError, other.WorkingDirectoryError)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockSessionErrorEventError obj1, BetaManagedAgentsBedrockSessionErrorEventError obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockSessionErrorEventError>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockSessionErrorEventError obj1, BetaManagedAgentsBedrockSessionErrorEventError obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockSessionErrorEventError o && Equals(o);
        }
    }
}
