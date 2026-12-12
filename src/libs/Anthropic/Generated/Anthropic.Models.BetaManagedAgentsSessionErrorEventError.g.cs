#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaManagedAgentsSessionErrorEventError : global::System.IEquatable<BetaManagedAgentsSessionErrorEventError>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionErrorEventErrorDiscriminatorType? Type { get; }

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
        /// The caller's organization or workspace cannot make model requests — out of credits or spend limit reached. Retrying with the same credentials will not succeed; the caller must resolve the billing state.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBillingError? BillingError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBillingError? BillingError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BillingError))]
#endif
        public bool IsBillingError => BillingError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBillingError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBillingError? value)
        {
            value = BillingError;
            return IsBillingError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBillingError PickBillingError() => BillingError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BillingError' but the value was {ToString()}.");

        /// <summary>
        /// An `environment_variable` credential's `auth.networking.allowed_hosts` includes a host the environment's network policy does not permit.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError? CredentialHostUnreachableError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError? CredentialHostUnreachableError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CredentialHostUnreachableError))]
#endif
        public bool IsCredentialHostUnreachableError => CredentialHostUnreachableError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCredentialHostUnreachableError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError? value)
        {
            value = CredentialHostUnreachableError;
            return IsCredentialHostUnreachableError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError PickCredentialHostUnreachableError() => CredentialHostUnreachableError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CredentialHostUnreachableError' but the value was {ToString()}.");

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
        /// The repository host rejected the credentials, or required credentials and received none.<br/>
        /// Example: {"type":"repository_authentication_error","message":"The repository host rejected the credentials for the repository, or required credentials and received none.","retry_status":{"type":"retrying"},"repository_url":"https://github.com/example-org/example-repo"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError? RepositoryAuthenticationError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError? RepositoryAuthenticationError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RepositoryAuthenticationError))]
#endif
        public bool IsRepositoryAuthenticationError => RepositoryAuthenticationError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRepositoryAuthenticationError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError? value)
        {
            value = RepositoryAuthenticationError;
            return IsRepositoryAuthenticationError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError PickRepositoryAuthenticationError() => RepositoryAuthenticationError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RepositoryAuthenticationError' but the value was {ToString()}.");

        /// <summary>
        /// The repository host refused access to the repository.<br/>
        /// Example: {"type":"repository_forbidden_error","message":"The repository host refused access to the repository.","retry_status":{"type":"retrying"},"repository_url":"https://github.com/example-org/example-repo"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsRepositoryForbiddenError? RepositoryForbiddenError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsRepositoryForbiddenError? RepositoryForbiddenError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RepositoryForbiddenError))]
#endif
        public bool IsRepositoryForbiddenError => RepositoryForbiddenError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRepositoryForbiddenError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsRepositoryForbiddenError? value)
        {
            value = RepositoryForbiddenError;
            return IsRepositoryForbiddenError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsRepositoryForbiddenError PickRepositoryForbiddenError() => RepositoryForbiddenError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RepositoryForbiddenError' but the value was {ToString()}.");

        /// <summary>
        /// The repository host reported the repository as not found.<br/>
        /// Example: {"type":"repository_not_found_error","message":"The repository host reported the repository as not found.","retry_status":{"type":"retrying"},"repository_url":"https://github.com/example-org/example-repo"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsRepositoryNotFoundError? RepositoryNotFoundError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsRepositoryNotFoundError? RepositoryNotFoundError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RepositoryNotFoundError))]
#endif
        public bool IsRepositoryNotFoundError => RepositoryNotFoundError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRepositoryNotFoundError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsRepositoryNotFoundError? value)
        {
            value = RepositoryNotFoundError;
            return IsRepositoryNotFoundError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsRepositoryNotFoundError PickRepositoryNotFoundError() => RepositoryNotFoundError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RepositoryNotFoundError' but the value was {ToString()}.");

        /// <summary>
        /// The requested branch or commit does not exist in the repository.<br/>
        /// Example: {"type":"repository_checkout_error","message":"The requested branch or commit does not exist in the repository.","retry_status":{"type":"retrying"},"repository_url":"https://github.com/example-org/example-repo"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsRepositoryCheckoutError? RepositoryCheckoutError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsRepositoryCheckoutError? RepositoryCheckoutError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RepositoryCheckoutError))]
#endif
        public bool IsRepositoryCheckoutError => RepositoryCheckoutError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRepositoryCheckoutError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsRepositoryCheckoutError? value)
        {
            value = RepositoryCheckoutError;
            return IsRepositoryCheckoutError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsRepositoryCheckoutError PickRepositoryCheckoutError() => RepositoryCheckoutError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RepositoryCheckoutError' but the value was {ToString()}.");

        /// <summary>
        /// The repository could not be cloned.<br/>
        /// Example: {"type":"repository_clone_error","message":"The repository could not be cloned.","retry_status":{"type":"retrying"},"repository_url":"https://github.com/example-org/example-repo"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsRepositoryCloneError? RepositoryCloneError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsRepositoryCloneError? RepositoryCloneError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RepositoryCloneError))]
#endif
        public bool IsRepositoryCloneError => RepositoryCloneError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRepositoryCloneError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsRepositoryCloneError? value)
        {
            value = RepositoryCloneError;
            return IsRepositoryCloneError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsRepositoryCloneError PickRepositoryCloneError() => RepositoryCloneError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RepositoryCloneError' but the value was {ToString()}.");

        /// <summary>
        /// The agent went on without an image or document, because its URL could not be downloaded.<br/>
        /// Example: {"type":"media_download_failed_error","message":"The agent went on without an image or document that could not be downloaded.","retry_status":{"type":"retrying"},"event_id":"sevt_011CZkZXy8kGbPEW7fRoP1vU","content_index":1}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsMediaDownloadFailedError? MediaDownloadFailedError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsMediaDownloadFailedError? MediaDownloadFailedError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MediaDownloadFailedError))]
#endif
        public bool IsMediaDownloadFailedError => MediaDownloadFailedError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMediaDownloadFailedError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsMediaDownloadFailedError? value)
        {
            value = MediaDownloadFailedError;
            return IsMediaDownloadFailedError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMediaDownloadFailedError PickMediaDownloadFailedError() => MediaDownloadFailedError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MediaDownloadFailedError' but the value was {ToString()}.");

        /// <summary>
        /// The agent went on without an image or document, because its content could not be read.<br/>
        /// Example: {"type":"media_processing_failed_error","message":"The agent went on without an image or document that could not be read.","retry_status":{"type":"retrying"},"event_id":"sevt_011CZkZXy8kGbPEW7fRoP1vU","content_index":1}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsMediaProcessingFailedError? MediaProcessingFailedError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsMediaProcessingFailedError? MediaProcessingFailedError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MediaProcessingFailedError))]
#endif
        public bool IsMediaProcessingFailedError => MediaProcessingFailedError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMediaProcessingFailedError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsMediaProcessingFailedError? value)
        {
            value = MediaProcessingFailedError;
            return IsMediaProcessingFailedError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMediaProcessingFailedError PickMediaProcessingFailedError() => MediaProcessingFailedError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MediaProcessingFailedError' but the value was {ToString()}.");

        /// <summary>
        /// The agent went on without an image, because its width or height is over the limit. The limit is lower on a model request with many images.<br/>
        /// Example: {"type":"image_dimensions_too_large_error","message":"The agent went on without an image that is over the limit on its width or height.","retry_status":{"type":"retrying"},"event_id":"sevt_011CZkZXy8kGbPEW7fRoP1vU","content_index":1}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError? ImageDimensionsTooLargeError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError? ImageDimensionsTooLargeError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ImageDimensionsTooLargeError))]
#endif
        public bool IsImageDimensionsTooLargeError => ImageDimensionsTooLargeError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImageDimensionsTooLargeError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError? value)
        {
            value = ImageDimensionsTooLargeError;
            return IsImageDimensionsTooLargeError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError PickImageDimensionsTooLargeError() => ImageDimensionsTooLargeError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ImageDimensionsTooLargeError' but the value was {ToString()}.");

        /// <summary>
        /// The agent went on without an image or document, because its File no longer exists or the session cannot access it.<br/>
        /// Example: {"type":"file_not_found_error","message":"The agent went on without an image or document whose File no longer exists or cannot be accessed.","retry_status":{"type":"retrying"},"event_id":"sevt_011CZkZXy8kGbPEW7fRoP1vU","content_index":1}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsFileNotFoundError? FileNotFoundError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsFileNotFoundError? FileNotFoundError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileNotFoundError))]
#endif
        public bool IsFileNotFoundError => FileNotFoundError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileNotFoundError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsFileNotFoundError? value)
        {
            value = FileNotFoundError;
            return IsFileNotFoundError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsFileNotFoundError PickFileNotFoundError() => FileNotFoundError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileNotFoundError' but the value was {ToString()}.");

        /// <summary>
        /// The agent went on without an image or document, because a model request was rejected for a cause that has no type of its own. The image or document may be fine.<br/>
        /// Example: {"type":"media_rejected_error","message":"The agent went on without an image or document after a model request was rejected. The image or document may be fine.","retry_status":{"type":"retrying"},"event_id":"sevt_011CZkZXy8kGbPEW7fRoP1vU","content_index":1}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsMediaRejectedError? MediaRejectedError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsMediaRejectedError? MediaRejectedError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MediaRejectedError))]
#endif
        public bool IsMediaRejectedError => MediaRejectedError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMediaRejectedError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsMediaRejectedError? value)
        {
            value = MediaRejectedError;
            return IsMediaRejectedError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMediaRejectedError PickMediaRejectedError() => MediaRejectedError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MediaRejectedError' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsUnknownError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsUnknownError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsUnknownError?(BetaManagedAgentsSessionErrorEventError @this) => @this.UnknownError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsUnknownError? value)
        {
            UnknownError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromUnknownError(global::Anthropic.BetaManagedAgentsUnknownError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsModelOverloadedError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsModelOverloadedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsModelOverloadedError?(BetaManagedAgentsSessionErrorEventError @this) => @this.ModelOverloadedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsModelOverloadedError? value)
        {
            ModelOverloadedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromModelOverloadedError(global::Anthropic.BetaManagedAgentsModelOverloadedError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsModelRateLimitedError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsModelRateLimitedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsModelRateLimitedError?(BetaManagedAgentsSessionErrorEventError @this) => @this.ModelRateLimitedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsModelRateLimitedError? value)
        {
            ModelRateLimitedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromModelRateLimitedError(global::Anthropic.BetaManagedAgentsModelRateLimitedError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsModelRequestFailedError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsModelRequestFailedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsModelRequestFailedError?(BetaManagedAgentsSessionErrorEventError @this) => @this.ModelRequestFailedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsModelRequestFailedError? value)
        {
            ModelRequestFailedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromModelRequestFailedError(global::Anthropic.BetaManagedAgentsModelRequestFailedError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsMcpConnectionFailedError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsMcpConnectionFailedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMcpConnectionFailedError?(BetaManagedAgentsSessionErrorEventError @this) => @this.McpConnectionFailedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsMcpConnectionFailedError? value)
        {
            McpConnectionFailedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromMcpConnectionFailedError(global::Anthropic.BetaManagedAgentsMcpConnectionFailedError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError?(BetaManagedAgentsSessionErrorEventError @this) => @this.McpAuthenticationFailedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError? value)
        {
            McpAuthenticationFailedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromMcpAuthenticationFailedError(global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsBillingError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsBillingError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBillingError?(BetaManagedAgentsSessionErrorEventError @this) => @this.BillingError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsBillingError? value)
        {
            BillingError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromBillingError(global::Anthropic.BetaManagedAgentsBillingError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError?(BetaManagedAgentsSessionErrorEventError @this) => @this.CredentialHostUnreachableError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError? value)
        {
            CredentialHostUnreachableError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromCredentialHostUnreachableError(global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsToolUseLimitReachedError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsToolUseLimitReachedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsToolUseLimitReachedError?(BetaManagedAgentsSessionErrorEventError @this) => @this.ToolUseLimitReachedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsToolUseLimitReachedError? value)
        {
            ToolUseLimitReachedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromToolUseLimitReachedError(global::Anthropic.BetaManagedAgentsToolUseLimitReachedError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsCompactionLimitReachedError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsCompactionLimitReachedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsCompactionLimitReachedError?(BetaManagedAgentsSessionErrorEventError @this) => @this.CompactionLimitReachedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsCompactionLimitReachedError? value)
        {
            CompactionLimitReachedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromCompactionLimitReachedError(global::Anthropic.BetaManagedAgentsCompactionLimitReachedError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError?(BetaManagedAgentsSessionErrorEventError @this) => @this.RepositoryAuthenticationError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError? value)
        {
            RepositoryAuthenticationError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromRepositoryAuthenticationError(global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsRepositoryForbiddenError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsRepositoryForbiddenError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsRepositoryForbiddenError?(BetaManagedAgentsSessionErrorEventError @this) => @this.RepositoryForbiddenError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsRepositoryForbiddenError? value)
        {
            RepositoryForbiddenError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromRepositoryForbiddenError(global::Anthropic.BetaManagedAgentsRepositoryForbiddenError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsRepositoryNotFoundError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsRepositoryNotFoundError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsRepositoryNotFoundError?(BetaManagedAgentsSessionErrorEventError @this) => @this.RepositoryNotFoundError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsRepositoryNotFoundError? value)
        {
            RepositoryNotFoundError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromRepositoryNotFoundError(global::Anthropic.BetaManagedAgentsRepositoryNotFoundError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsRepositoryCheckoutError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsRepositoryCheckoutError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsRepositoryCheckoutError?(BetaManagedAgentsSessionErrorEventError @this) => @this.RepositoryCheckoutError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsRepositoryCheckoutError? value)
        {
            RepositoryCheckoutError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromRepositoryCheckoutError(global::Anthropic.BetaManagedAgentsRepositoryCheckoutError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsRepositoryCloneError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsRepositoryCloneError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsRepositoryCloneError?(BetaManagedAgentsSessionErrorEventError @this) => @this.RepositoryCloneError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsRepositoryCloneError? value)
        {
            RepositoryCloneError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromRepositoryCloneError(global::Anthropic.BetaManagedAgentsRepositoryCloneError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsMediaDownloadFailedError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsMediaDownloadFailedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMediaDownloadFailedError?(BetaManagedAgentsSessionErrorEventError @this) => @this.MediaDownloadFailedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsMediaDownloadFailedError? value)
        {
            MediaDownloadFailedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromMediaDownloadFailedError(global::Anthropic.BetaManagedAgentsMediaDownloadFailedError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsMediaProcessingFailedError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsMediaProcessingFailedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMediaProcessingFailedError?(BetaManagedAgentsSessionErrorEventError @this) => @this.MediaProcessingFailedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsMediaProcessingFailedError? value)
        {
            MediaProcessingFailedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromMediaProcessingFailedError(global::Anthropic.BetaManagedAgentsMediaProcessingFailedError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError?(BetaManagedAgentsSessionErrorEventError @this) => @this.ImageDimensionsTooLargeError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError? value)
        {
            ImageDimensionsTooLargeError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromImageDimensionsTooLargeError(global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsFileNotFoundError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsFileNotFoundError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsFileNotFoundError?(BetaManagedAgentsSessionErrorEventError @this) => @this.FileNotFoundError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsFileNotFoundError? value)
        {
            FileNotFoundError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromFileNotFoundError(global::Anthropic.BetaManagedAgentsFileNotFoundError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsMediaRejectedError value) => new BetaManagedAgentsSessionErrorEventError((global::Anthropic.BetaManagedAgentsMediaRejectedError?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMediaRejectedError?(BetaManagedAgentsSessionErrorEventError @this) => @this.MediaRejectedError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(global::Anthropic.BetaManagedAgentsMediaRejectedError? value)
        {
            MediaRejectedError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventError FromMediaRejectedError(global::Anthropic.BetaManagedAgentsMediaRejectedError? value) => new BetaManagedAgentsSessionErrorEventError(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionErrorEventError(
            global::Anthropic.BetaManagedAgentsSessionErrorEventErrorDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsUnknownError? unknownError,
            global::Anthropic.BetaManagedAgentsModelOverloadedError? modelOverloadedError,
            global::Anthropic.BetaManagedAgentsModelRateLimitedError? modelRateLimitedError,
            global::Anthropic.BetaManagedAgentsModelRequestFailedError? modelRequestFailedError,
            global::Anthropic.BetaManagedAgentsMcpConnectionFailedError? mcpConnectionFailedError,
            global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError? mcpAuthenticationFailedError,
            global::Anthropic.BetaManagedAgentsBillingError? billingError,
            global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError? credentialHostUnreachableError,
            global::Anthropic.BetaManagedAgentsToolUseLimitReachedError? toolUseLimitReachedError,
            global::Anthropic.BetaManagedAgentsCompactionLimitReachedError? compactionLimitReachedError,
            global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError? repositoryAuthenticationError,
            global::Anthropic.BetaManagedAgentsRepositoryForbiddenError? repositoryForbiddenError,
            global::Anthropic.BetaManagedAgentsRepositoryNotFoundError? repositoryNotFoundError,
            global::Anthropic.BetaManagedAgentsRepositoryCheckoutError? repositoryCheckoutError,
            global::Anthropic.BetaManagedAgentsRepositoryCloneError? repositoryCloneError,
            global::Anthropic.BetaManagedAgentsMediaDownloadFailedError? mediaDownloadFailedError,
            global::Anthropic.BetaManagedAgentsMediaProcessingFailedError? mediaProcessingFailedError,
            global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError? imageDimensionsTooLargeError,
            global::Anthropic.BetaManagedAgentsFileNotFoundError? fileNotFoundError,
            global::Anthropic.BetaManagedAgentsMediaRejectedError? mediaRejectedError
            )
        {
            Type = type;

            UnknownError = unknownError;
            ModelOverloadedError = modelOverloadedError;
            ModelRateLimitedError = modelRateLimitedError;
            ModelRequestFailedError = modelRequestFailedError;
            McpConnectionFailedError = mcpConnectionFailedError;
            McpAuthenticationFailedError = mcpAuthenticationFailedError;
            BillingError = billingError;
            CredentialHostUnreachableError = credentialHostUnreachableError;
            ToolUseLimitReachedError = toolUseLimitReachedError;
            CompactionLimitReachedError = compactionLimitReachedError;
            RepositoryAuthenticationError = repositoryAuthenticationError;
            RepositoryForbiddenError = repositoryForbiddenError;
            RepositoryNotFoundError = repositoryNotFoundError;
            RepositoryCheckoutError = repositoryCheckoutError;
            RepositoryCloneError = repositoryCloneError;
            MediaDownloadFailedError = mediaDownloadFailedError;
            MediaProcessingFailedError = mediaProcessingFailedError;
            ImageDimensionsTooLargeError = imageDimensionsTooLargeError;
            FileNotFoundError = fileNotFoundError;
            MediaRejectedError = mediaRejectedError;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            MediaRejectedError as object ??
            FileNotFoundError as object ??
            ImageDimensionsTooLargeError as object ??
            MediaProcessingFailedError as object ??
            MediaDownloadFailedError as object ??
            RepositoryCloneError as object ??
            RepositoryCheckoutError as object ??
            RepositoryNotFoundError as object ??
            RepositoryForbiddenError as object ??
            RepositoryAuthenticationError as object ??
            CompactionLimitReachedError as object ??
            ToolUseLimitReachedError as object ??
            CredentialHostUnreachableError as object ??
            BillingError as object ??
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
            BillingError?.ToString() ??
            CredentialHostUnreachableError?.ToString() ??
            ToolUseLimitReachedError?.ToString() ??
            CompactionLimitReachedError?.ToString() ??
            RepositoryAuthenticationError?.ToString() ??
            RepositoryForbiddenError?.ToString() ??
            RepositoryNotFoundError?.ToString() ??
            RepositoryCheckoutError?.ToString() ??
            RepositoryCloneError?.ToString() ??
            MediaDownloadFailedError?.ToString() ??
            MediaProcessingFailedError?.ToString() ??
            ImageDimensionsTooLargeError?.ToString() ??
            FileNotFoundError?.ToString() ??
            MediaRejectedError?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && IsImageDimensionsTooLargeError && !IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && IsFileNotFoundError && !IsMediaRejectedError || !IsUnknownError && !IsModelOverloadedError && !IsModelRateLimitedError && !IsModelRequestFailedError && !IsMcpConnectionFailedError && !IsMcpAuthenticationFailedError && !IsBillingError && !IsCredentialHostUnreachableError && !IsToolUseLimitReachedError && !IsCompactionLimitReachedError && !IsRepositoryAuthenticationError && !IsRepositoryForbiddenError && !IsRepositoryNotFoundError && !IsRepositoryCheckoutError && !IsRepositoryCloneError && !IsMediaDownloadFailedError && !IsMediaProcessingFailedError && !IsImageDimensionsTooLargeError && !IsFileNotFoundError && IsMediaRejectedError;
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
            global::System.Func<global::Anthropic.BetaManagedAgentsBillingError, TResult>? billingError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError, TResult>? credentialHostUnreachableError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsToolUseLimitReachedError, TResult>? toolUseLimitReachedError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsCompactionLimitReachedError, TResult>? compactionLimitReachedError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError, TResult>? repositoryAuthenticationError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsRepositoryForbiddenError, TResult>? repositoryForbiddenError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsRepositoryNotFoundError, TResult>? repositoryNotFoundError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsRepositoryCheckoutError, TResult>? repositoryCheckoutError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsRepositoryCloneError, TResult>? repositoryCloneError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsMediaDownloadFailedError, TResult>? mediaDownloadFailedError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsMediaProcessingFailedError, TResult>? mediaProcessingFailedError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError, TResult>? imageDimensionsTooLargeError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsFileNotFoundError, TResult>? fileNotFoundError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsMediaRejectedError, TResult>? mediaRejectedError = null,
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
            else if (BillingError is { } __value6 && billingError != null)
            {
                return billingError(__value6);
            }
            else if (CredentialHostUnreachableError is { } __value7 && credentialHostUnreachableError != null)
            {
                return credentialHostUnreachableError(__value7);
            }
            else if (ToolUseLimitReachedError is { } __value8 && toolUseLimitReachedError != null)
            {
                return toolUseLimitReachedError(__value8);
            }
            else if (CompactionLimitReachedError is { } __value9 && compactionLimitReachedError != null)
            {
                return compactionLimitReachedError(__value9);
            }
            else if (RepositoryAuthenticationError is { } __value10 && repositoryAuthenticationError != null)
            {
                return repositoryAuthenticationError(__value10);
            }
            else if (RepositoryForbiddenError is { } __value11 && repositoryForbiddenError != null)
            {
                return repositoryForbiddenError(__value11);
            }
            else if (RepositoryNotFoundError is { } __value12 && repositoryNotFoundError != null)
            {
                return repositoryNotFoundError(__value12);
            }
            else if (RepositoryCheckoutError is { } __value13 && repositoryCheckoutError != null)
            {
                return repositoryCheckoutError(__value13);
            }
            else if (RepositoryCloneError is { } __value14 && repositoryCloneError != null)
            {
                return repositoryCloneError(__value14);
            }
            else if (MediaDownloadFailedError is { } __value15 && mediaDownloadFailedError != null)
            {
                return mediaDownloadFailedError(__value15);
            }
            else if (MediaProcessingFailedError is { } __value16 && mediaProcessingFailedError != null)
            {
                return mediaProcessingFailedError(__value16);
            }
            else if (ImageDimensionsTooLargeError is { } __value17 && imageDimensionsTooLargeError != null)
            {
                return imageDimensionsTooLargeError(__value17);
            }
            else if (FileNotFoundError is { } __value18 && fileNotFoundError != null)
            {
                return fileNotFoundError(__value18);
            }
            else if (MediaRejectedError is { } __value19 && mediaRejectedError != null)
            {
                return mediaRejectedError(__value19);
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

            global::System.Action<global::Anthropic.BetaManagedAgentsBillingError>? billingError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError>? credentialHostUnreachableError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsToolUseLimitReachedError>? toolUseLimitReachedError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsCompactionLimitReachedError>? compactionLimitReachedError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError>? repositoryAuthenticationError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsRepositoryForbiddenError>? repositoryForbiddenError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsRepositoryNotFoundError>? repositoryNotFoundError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsRepositoryCheckoutError>? repositoryCheckoutError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsRepositoryCloneError>? repositoryCloneError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsMediaDownloadFailedError>? mediaDownloadFailedError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsMediaProcessingFailedError>? mediaProcessingFailedError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError>? imageDimensionsTooLargeError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsFileNotFoundError>? fileNotFoundError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsMediaRejectedError>? mediaRejectedError = null,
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
            else if (BillingError is { } __value6)
            {
                billingError?.Invoke(__value6);
            }
            else if (CredentialHostUnreachableError is { } __value7)
            {
                credentialHostUnreachableError?.Invoke(__value7);
            }
            else if (ToolUseLimitReachedError is { } __value8)
            {
                toolUseLimitReachedError?.Invoke(__value8);
            }
            else if (CompactionLimitReachedError is { } __value9)
            {
                compactionLimitReachedError?.Invoke(__value9);
            }
            else if (RepositoryAuthenticationError is { } __value10)
            {
                repositoryAuthenticationError?.Invoke(__value10);
            }
            else if (RepositoryForbiddenError is { } __value11)
            {
                repositoryForbiddenError?.Invoke(__value11);
            }
            else if (RepositoryNotFoundError is { } __value12)
            {
                repositoryNotFoundError?.Invoke(__value12);
            }
            else if (RepositoryCheckoutError is { } __value13)
            {
                repositoryCheckoutError?.Invoke(__value13);
            }
            else if (RepositoryCloneError is { } __value14)
            {
                repositoryCloneError?.Invoke(__value14);
            }
            else if (MediaDownloadFailedError is { } __value15)
            {
                mediaDownloadFailedError?.Invoke(__value15);
            }
            else if (MediaProcessingFailedError is { } __value16)
            {
                mediaProcessingFailedError?.Invoke(__value16);
            }
            else if (ImageDimensionsTooLargeError is { } __value17)
            {
                imageDimensionsTooLargeError?.Invoke(__value17);
            }
            else if (FileNotFoundError is { } __value18)
            {
                fileNotFoundError?.Invoke(__value18);
            }
            else if (MediaRejectedError is { } __value19)
            {
                mediaRejectedError?.Invoke(__value19);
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
            global::System.Action<global::Anthropic.BetaManagedAgentsBillingError>? billingError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError>? credentialHostUnreachableError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsToolUseLimitReachedError>? toolUseLimitReachedError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsCompactionLimitReachedError>? compactionLimitReachedError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError>? repositoryAuthenticationError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsRepositoryForbiddenError>? repositoryForbiddenError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsRepositoryNotFoundError>? repositoryNotFoundError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsRepositoryCheckoutError>? repositoryCheckoutError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsRepositoryCloneError>? repositoryCloneError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsMediaDownloadFailedError>? mediaDownloadFailedError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsMediaProcessingFailedError>? mediaProcessingFailedError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError>? imageDimensionsTooLargeError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsFileNotFoundError>? fileNotFoundError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsMediaRejectedError>? mediaRejectedError = null,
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
            else if (BillingError is { } __value6)
            {
                billingError?.Invoke(__value6);
            }
            else if (CredentialHostUnreachableError is { } __value7)
            {
                credentialHostUnreachableError?.Invoke(__value7);
            }
            else if (ToolUseLimitReachedError is { } __value8)
            {
                toolUseLimitReachedError?.Invoke(__value8);
            }
            else if (CompactionLimitReachedError is { } __value9)
            {
                compactionLimitReachedError?.Invoke(__value9);
            }
            else if (RepositoryAuthenticationError is { } __value10)
            {
                repositoryAuthenticationError?.Invoke(__value10);
            }
            else if (RepositoryForbiddenError is { } __value11)
            {
                repositoryForbiddenError?.Invoke(__value11);
            }
            else if (RepositoryNotFoundError is { } __value12)
            {
                repositoryNotFoundError?.Invoke(__value12);
            }
            else if (RepositoryCheckoutError is { } __value13)
            {
                repositoryCheckoutError?.Invoke(__value13);
            }
            else if (RepositoryCloneError is { } __value14)
            {
                repositoryCloneError?.Invoke(__value14);
            }
            else if (MediaDownloadFailedError is { } __value15)
            {
                mediaDownloadFailedError?.Invoke(__value15);
            }
            else if (MediaProcessingFailedError is { } __value16)
            {
                mediaProcessingFailedError?.Invoke(__value16);
            }
            else if (ImageDimensionsTooLargeError is { } __value17)
            {
                imageDimensionsTooLargeError?.Invoke(__value17);
            }
            else if (FileNotFoundError is { } __value18)
            {
                fileNotFoundError?.Invoke(__value18);
            }
            else if (MediaRejectedError is { } __value19)
            {
                mediaRejectedError?.Invoke(__value19);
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
                BillingError,
                typeof(global::Anthropic.BetaManagedAgentsBillingError),
                CredentialHostUnreachableError,
                typeof(global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError),
                ToolUseLimitReachedError,
                typeof(global::Anthropic.BetaManagedAgentsToolUseLimitReachedError),
                CompactionLimitReachedError,
                typeof(global::Anthropic.BetaManagedAgentsCompactionLimitReachedError),
                RepositoryAuthenticationError,
                typeof(global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError),
                RepositoryForbiddenError,
                typeof(global::Anthropic.BetaManagedAgentsRepositoryForbiddenError),
                RepositoryNotFoundError,
                typeof(global::Anthropic.BetaManagedAgentsRepositoryNotFoundError),
                RepositoryCheckoutError,
                typeof(global::Anthropic.BetaManagedAgentsRepositoryCheckoutError),
                RepositoryCloneError,
                typeof(global::Anthropic.BetaManagedAgentsRepositoryCloneError),
                MediaDownloadFailedError,
                typeof(global::Anthropic.BetaManagedAgentsMediaDownloadFailedError),
                MediaProcessingFailedError,
                typeof(global::Anthropic.BetaManagedAgentsMediaProcessingFailedError),
                ImageDimensionsTooLargeError,
                typeof(global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError),
                FileNotFoundError,
                typeof(global::Anthropic.BetaManagedAgentsFileNotFoundError),
                MediaRejectedError,
                typeof(global::Anthropic.BetaManagedAgentsMediaRejectedError),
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
        public bool Equals(BetaManagedAgentsSessionErrorEventError other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsUnknownError?>.Default.Equals(UnknownError, other.UnknownError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsModelOverloadedError?>.Default.Equals(ModelOverloadedError, other.ModelOverloadedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsModelRateLimitedError?>.Default.Equals(ModelRateLimitedError, other.ModelRateLimitedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsModelRequestFailedError?>.Default.Equals(ModelRequestFailedError, other.ModelRequestFailedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMcpConnectionFailedError?>.Default.Equals(McpConnectionFailedError, other.McpConnectionFailedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError?>.Default.Equals(McpAuthenticationFailedError, other.McpAuthenticationFailedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBillingError?>.Default.Equals(BillingError, other.BillingError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsCredentialHostUnreachableError?>.Default.Equals(CredentialHostUnreachableError, other.CredentialHostUnreachableError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsToolUseLimitReachedError?>.Default.Equals(ToolUseLimitReachedError, other.ToolUseLimitReachedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsCompactionLimitReachedError?>.Default.Equals(CompactionLimitReachedError, other.CompactionLimitReachedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsRepositoryAuthenticationError?>.Default.Equals(RepositoryAuthenticationError, other.RepositoryAuthenticationError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsRepositoryForbiddenError?>.Default.Equals(RepositoryForbiddenError, other.RepositoryForbiddenError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsRepositoryNotFoundError?>.Default.Equals(RepositoryNotFoundError, other.RepositoryNotFoundError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsRepositoryCheckoutError?>.Default.Equals(RepositoryCheckoutError, other.RepositoryCheckoutError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsRepositoryCloneError?>.Default.Equals(RepositoryCloneError, other.RepositoryCloneError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMediaDownloadFailedError?>.Default.Equals(MediaDownloadFailedError, other.MediaDownloadFailedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMediaProcessingFailedError?>.Default.Equals(MediaProcessingFailedError, other.MediaProcessingFailedError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsImageDimensionsTooLargeError?>.Default.Equals(ImageDimensionsTooLargeError, other.ImageDimensionsTooLargeError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsFileNotFoundError?>.Default.Equals(FileNotFoundError, other.FileNotFoundError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMediaRejectedError?>.Default.Equals(MediaRejectedError, other.MediaRejectedError)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsSessionErrorEventError obj1, BetaManagedAgentsSessionErrorEventError obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsSessionErrorEventError>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsSessionErrorEventError obj1, BetaManagedAgentsSessionErrorEventError obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsSessionErrorEventError o && Equals(o);
        }
    }
}
