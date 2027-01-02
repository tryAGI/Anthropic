#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Workspace Rate Limits<br/>
        /// List a workspace's rate limits.<br/>
        /// By default, returns only the groups and limiter types that have a<br/>
        /// workspace-level override. With `include_inherited=true`, returns every<br/>
        /// group with organization-level limits the workspace can see, listing for<br/>
        /// each the values it inherits from the organization as well as its own<br/>
        /// overrides. Each value's `source` says which it is.<br/>
        /// When `limit` is omitted, every matching entry is returned in a single<br/>
        /// page; when `limit` truncates the result, follow `next_page` to fetch<br/>
        /// the remaining entries.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="groupType"></param>
        /// <param name="includeInherited">
        /// Default Value: false
        /// </param>
        /// <param name="limit"></param>
        /// <param name="page"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaWorkspaceRateLimitListResponse> BetaGetWorkspaceRateLimitsV1OrganizationsWorkspacesWorkspaceIdRateLimitsGetAsync(
            string workspaceId,
            global::Anthropic.BetaGetWorkspaceRateLimitsV1OrganizationsWorkspacesWorkspaceIdRateLimitsGetGroupType? groupType = default,
            bool? includeInherited = default,
            int? limit = default,
            string? page = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Workspace Rate Limits<br/>
        /// List a workspace's rate limits.<br/>
        /// By default, returns only the groups and limiter types that have a<br/>
        /// workspace-level override. With `include_inherited=true`, returns every<br/>
        /// group with organization-level limits the workspace can see, listing for<br/>
        /// each the values it inherits from the organization as well as its own<br/>
        /// overrides. Each value's `source` says which it is.<br/>
        /// When `limit` is omitted, every matching entry is returned in a single<br/>
        /// page; when `limit` truncates the result, follow `next_page` to fetch<br/>
        /// the remaining entries.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="groupType"></param>
        /// <param name="includeInherited">
        /// Default Value: false
        /// </param>
        /// <param name="limit"></param>
        /// <param name="page"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaWorkspaceRateLimitListResponse>> BetaGetWorkspaceRateLimitsV1OrganizationsWorkspacesWorkspaceIdRateLimitsGetAsResponseAsync(
            string workspaceId,
            global::Anthropic.BetaGetWorkspaceRateLimitsV1OrganizationsWorkspacesWorkspaceIdRateLimitsGetGroupType? groupType = default,
            bool? includeInherited = default,
            int? limit = default,
            string? page = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaGetWorkspaceRateLimitsV1OrganizationsWorkspacesWorkspaceIdRateLimitsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaWorkspaceRateLimit&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="groupType"></param>
        /// <param name="includeInherited">
        /// Default Value: false
        /// </param>
        /// <param name="limit"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaWorkspaceRateLimit> BetaGetWorkspaceRateLimitsV1OrganizationsWorkspacesWorkspaceIdRateLimitsGetAutoPagingAsync(
            string workspaceId,             global::Anthropic.BetaGetWorkspaceRateLimitsV1OrganizationsWorkspacesWorkspaceIdRateLimitsGetGroupType? groupType = default,
            bool? includeInherited = default,
            int? limit = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}