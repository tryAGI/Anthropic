#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Models<br/>
        /// List available models.<br/>
        /// The Models API response can be used to determine which models are available for use in the API. More recently released models are listed first.
        /// </summary>
        /// <param name="beforeId"></param>
        /// <param name="afterId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="lifecycle"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaListResponseModelInfo> BetaModelsListAsync(
            string? beforeId = default,
            string? afterId = default,
            int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaModelsListLifecycleItem>? lifecycle = default,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicWorkspaceId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Models<br/>
        /// List available models.<br/>
        /// The Models API response can be used to determine which models are available for use in the API. More recently released models are listed first.
        /// </summary>
        /// <param name="beforeId"></param>
        /// <param name="afterId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="lifecycle"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaListResponseModelInfo>> BetaModelsListAsResponseAsync(
            string? beforeId = default,
            string? afterId = default,
            int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaModelsListLifecycleItem>? lifecycle = default,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicWorkspaceId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaModelsListAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaModelInfo&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="beforeId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="lifecycle"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="afterId">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaModelInfo> BetaModelsListAutoPagingAsync(
              string? beforeId = default,
            int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaModelsListLifecycleItem>? lifecycle = default,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicWorkspaceId = default,
            string? afterId = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}