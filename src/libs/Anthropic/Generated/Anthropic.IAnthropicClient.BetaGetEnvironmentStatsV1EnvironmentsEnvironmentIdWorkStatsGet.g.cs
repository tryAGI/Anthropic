#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get Queue Statistics<br/>
        /// Get statistics about the work queue for an environment.
        /// </summary>
        /// <param name="environmentId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="authorization"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaSelfHostedWorkQueueStats> BetaGetEnvironmentStatsV1EnvironmentsEnvironmentIdWorkStatsGetAsync(
            string environmentId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            string? authorization = default,
            string? anthropicWorkspaceId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Queue Statistics<br/>
        /// Get statistics about the work queue for an environment.
        /// </summary>
        /// <param name="environmentId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="authorization"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaSelfHostedWorkQueueStats>> BetaGetEnvironmentStatsV1EnvironmentsEnvironmentIdWorkStatsGetAsResponseAsync(
            string environmentId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            string? authorization = default,
            string? anthropicWorkspaceId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}