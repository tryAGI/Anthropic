#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Update Session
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
        global::System.Threading.Tasks.Task<global::Anthropic.BetaManagedAgentsBedrockSession> BetaUpdateBedrockSessionAsync(
            string sessionId,

            global::Anthropic.BetaManagedAgentsUpdateBedrockSessionParams request,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Session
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
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaManagedAgentsBedrockSession>> BetaUpdateBedrockSessionAsResponseAsync(
            string sessionId,

            global::Anthropic.BetaManagedAgentsUpdateBedrockSessionParams request,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Session
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in this header.
        /// </param>
        /// <param name="sessionId"></param>
        /// <param name="title">
        /// Human-readable session title. Null leaves the title unchanged.
        /// </param>
        /// <param name="metadata">
        /// Changes to the metadata. Set a key to a string to add or replace it, or to null to delete it. Omit this field to keep the metadata as it is. Do not set the whole field to null. It does not clear the metadata: the service either ignores the null or fails the request with a 400 error and saves nothing. To clear the metadata, set each key to null.
        /// </param>
        /// <param name="agent">
        /// Agent configuration update. Only `tools` and `mcp_servers` are updatable mid-session. The session must not be running. Null is treated as absent.
        /// </param>
        /// <param name="budget">
        /// Enforced spend ceiling for the session. Set an object to replace the budget of a session that was created with one, or `null` to remove it; omit this field to keep the budget. A budget cannot be added to a session created without one, and a removed budget cannot be re-added. You can change the budget until the session is terminated. An object fails with a 400 error if its `max_list_cost` is at or below the session's consumed list cost, or if the session has used a model that has no list price. `null` skips those two checks, and changes nothing on a session that has no budget. A change restarts the work that the budget stopped, with no new event from the client. In a session that has an `s3_mount` or `s3_object` resource, restarting the work also starts the sandbox if none is running. If the sandbox does not start, the update still succeeds. In such a session, `session.error` events report a failed mount or copy, or a `working_directory` that cannot be created, and can report other causes. If the service does not support this field, the request fails with a 400 error that names `budget`, even with `null`, and nothing is saved. A retry does not help. To make the other changes, send the request again without this field. The session's budget then stays as it was.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaManagedAgentsBedrockSession> BetaUpdateBedrockSessionAsync(
            string sessionId,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? title = default,
            object? metadata = default,
            global::Anthropic.BetaManagedAgentsBedrockSessionAgentUpdate? agent = default,
            global::Anthropic.BetaManagedAgentsBudget? budget = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}