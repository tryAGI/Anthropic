#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Send Events<br/>
        /// Sends events to the session. Unless it holds only `user.interrupt` events, the request tries to start the session's sandbox if none is running. In a session that has an `s3_mount` or `s3_object` resource, the request does not wait for the sandbox: if the sandbox does not start, the request still succeeds. In such a session, `session.error` events report a failed mount or copy, or a `working_directory` that cannot be created, and can report other causes. Messages the session accepted are kept if the sandbox does not start, so do not send them again. In a session with no S3 resource and no S3 skills folder, the request can wait for the sandbox and fail if it does not start.
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in this header.
        /// </param>
        /// <param name="sessionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaManagedAgentsSendBedrockSessionEventsResponse> BetaSendBedrockSessionEventsAsync(
            string sessionId,

            global::Anthropic.BetaManagedAgentsSendBedrockSessionEventsParams request,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Send Events<br/>
        /// Sends events to the session. Unless it holds only `user.interrupt` events, the request tries to start the session's sandbox if none is running. In a session that has an `s3_mount` or `s3_object` resource, the request does not wait for the sandbox: if the sandbox does not start, the request still succeeds. In such a session, `session.error` events report a failed mount or copy, or a `working_directory` that cannot be created, and can report other causes. Messages the session accepted are kept if the sandbox does not start, so do not send them again. In a session with no S3 resource and no S3 skills folder, the request can wait for the sandbox and fail if it does not start.
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in this header.
        /// </param>
        /// <param name="sessionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaManagedAgentsSendBedrockSessionEventsResponse>> BetaSendBedrockSessionEventsAsResponseAsync(
            string sessionId,

            global::Anthropic.BetaManagedAgentsSendBedrockSessionEventsParams request,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Send Events<br/>
        /// Sends events to the session. Unless it holds only `user.interrupt` events, the request tries to start the session's sandbox if none is running. In a session that has an `s3_mount` or `s3_object` resource, the request does not wait for the sandbox: if the sandbox does not start, the request still succeeds. In such a session, `session.error` events report a failed mount or copy, or a `working_directory` that cannot be created, and can report other causes. Messages the session accepted are kept if the sandbox does not start, so do not send them again. In a session with no S3 resource and no S3 skills folder, the request can wait for the sandbox and fail if it does not start.
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in this header.
        /// </param>
        /// <param name="sessionId"></param>
        /// <param name="events">
        /// Events to send to the `session`, applied in order. Maximum 1000 events.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaManagedAgentsSendBedrockSessionEventsResponse> BetaSendBedrockSessionEventsAsync(
            string sessionId,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockEventParams> events,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}