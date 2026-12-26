#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List External Keys<br/>
        /// List external key configs in the caller's organization.<br/>
        /// Results are ordered by creation time (newest first). Use the<br/>
        /// `next_page` cursor from the response to fetch subsequent pages.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaExternalKeyListResponse> BetaListExternalKeysV1OrganizationsExternalKeysGetAsync(
            int? limit = default,
            string? page = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List External Keys<br/>
        /// List external key configs in the caller's organization.<br/>
        /// Results are ordered by creation time (newest first). Use the<br/>
        /// `next_page` cursor from the response to fetch subsequent pages.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaExternalKeyListResponse>> BetaListExternalKeysV1OrganizationsExternalKeysGetAsResponseAsync(
            int? limit = default,
            string? page = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListExternalKeysV1OrganizationsExternalKeysGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaExternalKey&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaExternalKey> BetaListExternalKeysV1OrganizationsExternalKeysGetAutoPagingAsync(
              int? limit = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}