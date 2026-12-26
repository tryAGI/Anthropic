#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Stream Session Thread Events<br/>
        /// Streams the thread's events. The result of a built-in tool call can be a `user.tool_result` event or an `agent.tool_result` event, so handle both.
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="sessionId"></param>
        /// <param name="threadId"></param>
        /// <param name="eventDeltas"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaManagedAgentsStreamBedrockSessionThreadEventsResponse> BetaStreamBedrockSessionThreadEventsAsync(
            string sessionId,
            string threadId,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockEventDeltaType>? eventDeltas = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stream Session Thread Events<br/>
        /// Streams the thread's events. The result of a built-in tool call can be a `user.tool_result` event or an `agent.tool_result` event, so handle both.
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="sessionId"></param>
        /// <param name="threadId"></param>
        /// <param name="eventDeltas"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaManagedAgentsStreamBedrockSessionThreadEventsResponse>> BetaStreamBedrockSessionThreadEventsAsResponseAsync(
            string sessionId,
            string threadId,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockEventDeltaType>? eventDeltas = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}