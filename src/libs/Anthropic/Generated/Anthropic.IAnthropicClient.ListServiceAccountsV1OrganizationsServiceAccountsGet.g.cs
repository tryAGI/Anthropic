#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Service Accounts<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// List service accounts in the caller's organization.<br/>
        /// Results are ordered by creation time, newest first. Use `limit` and the<br/>
        /// `next_page` cursor to paginate; set `include_archived=true` to include<br/>
        /// archived service accounts.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="includeArchived">
        /// Default Value: false
        /// </param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.ServiceAccountListResponse> ListServiceAccountsV1OrganizationsServiceAccountsGetAsync(
            int? limit = default,
            string? page = default,
            bool? includeArchived = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Service Accounts<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// List service accounts in the caller's organization.<br/>
        /// Results are ordered by creation time, newest first. Use `limit` and the<br/>
        /// `next_page` cursor to paginate; set `include_archived=true` to include<br/>
        /// archived service accounts.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="includeArchived">
        /// Default Value: false
        /// </param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.ServiceAccountListResponse>> ListServiceAccountsV1OrganizationsServiceAccountsGetAsResponseAsync(
            int? limit = default,
            string? page = default,
            bool? includeArchived = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps ListServiceAccountsV1OrganizationsServiceAccountsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.ServiceAccount&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="includeArchived">
        /// Default Value: false
        /// </param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.ServiceAccount> ListServiceAccountsV1OrganizationsServiceAccountsGetAutoPagingAsync(
              int? limit = default,
            bool? includeArchived = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}