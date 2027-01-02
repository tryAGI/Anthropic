#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Workspaces
        /// </summary>
        /// <param name="includeArchived">
        /// Default Value: false
        /// </param>
        /// <param name="includeDefault">
        /// Default Value: false
        /// </param>
        /// <param name="userProfileIds"></param>
        /// <param name="ids"></param>
        /// <param name="beforeId"></param>
        /// <param name="afterId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaListResponseWorkspace> BetaListWorkspacesV1OrganizationsWorkspacesGetAsync(
            bool? includeArchived = default,
            bool? includeDefault = default,
            global::System.Collections.Generic.IList<string>? userProfileIds = default,
            global::System.Collections.Generic.IList<string>? ids = default,
            string? beforeId = default,
            string? afterId = default,
            int? limit = default,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Workspaces
        /// </summary>
        /// <param name="includeArchived">
        /// Default Value: false
        /// </param>
        /// <param name="includeDefault">
        /// Default Value: false
        /// </param>
        /// <param name="userProfileIds"></param>
        /// <param name="ids"></param>
        /// <param name="beforeId"></param>
        /// <param name="afterId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaListResponseWorkspace>> BetaListWorkspacesV1OrganizationsWorkspacesGetAsResponseAsync(
            bool? includeArchived = default,
            bool? includeDefault = default,
            global::System.Collections.Generic.IList<string>? userProfileIds = default,
            global::System.Collections.Generic.IList<string>? ids = default,
            string? beforeId = default,
            string? afterId = default,
            int? limit = default,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListWorkspacesV1OrganizationsWorkspacesGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaWorkspace&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="includeArchived">
        /// Default Value: false
        /// </param>
        /// <param name="includeDefault">
        /// Default Value: false
        /// </param>
        /// <param name="userProfileIds"></param>
        /// <param name="ids"></param>
        /// <param name="beforeId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="afterId">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaWorkspace> BetaListWorkspacesV1OrganizationsWorkspacesGetAutoPagingAsync(
              bool? includeArchived = default,
            bool? includeDefault = default,
            global::System.Collections.Generic.IList<string>? userProfileIds = default,
            global::System.Collections.Generic.IList<string>? ids = default,
            string? beforeId = default,
            int? limit = default,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? afterId = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}