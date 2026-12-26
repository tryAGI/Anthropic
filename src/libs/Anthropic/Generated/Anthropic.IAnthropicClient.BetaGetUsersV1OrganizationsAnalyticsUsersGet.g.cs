#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List User Activity<br/>
        /// Get per-user activity for a given day, with cursor-based pagination.<br/>
        /// Returns activity metrics for each user in the organization, sorted by email<br/>
        /// address. Use `group_by[]` for per-RBAC-group aggregates, or `filter[]` to<br/>
        /// scope results to specific members, groups, or a chat project. Available<br/>
        /// to organizations on a Claude Enterprise plan. Requires an API key with<br/>
        /// the `read:analytics` scope.
        /// </summary>
        /// <param name="date"></param>
        /// <param name="startingDate"></param>
        /// <param name="endingDate"></param>
        /// <param name="limit"></param>
        /// <param name="page"></param>
        /// <param name="groupBy"></param>
        /// <param name="filter"></param>
        /// <param name="orderBy"></param>
        /// <param name="order"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaAnalyticsUsersResponse> BetaGetUsersV1OrganizationsAnalyticsUsersGetAsync(
            global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsUserGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List User Activity<br/>
        /// Get per-user activity for a given day, with cursor-based pagination.<br/>
        /// Returns activity metrics for each user in the organization, sorted by email<br/>
        /// address. Use `group_by[]` for per-RBAC-group aggregates, or `filter[]` to<br/>
        /// scope results to specific members, groups, or a chat project. Available<br/>
        /// to organizations on a Claude Enterprise plan. Requires an API key with<br/>
        /// the `read:analytics` scope.
        /// </summary>
        /// <param name="date"></param>
        /// <param name="startingDate"></param>
        /// <param name="endingDate"></param>
        /// <param name="limit"></param>
        /// <param name="page"></param>
        /// <param name="groupBy"></param>
        /// <param name="filter"></param>
        /// <param name="orderBy"></param>
        /// <param name="order"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaAnalyticsUsersResponse>> BetaGetUsersV1OrganizationsAnalyticsUsersGetAsResponseAsync(
            global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsUserGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaGetUsersV1OrganizationsAnalyticsUsersGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaAnalyticsUserActivity&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="date"></param>
        /// <param name="startingDate"></param>
        /// <param name="endingDate"></param>
        /// <param name="limit"></param>
        /// <param name="groupBy"></param>
        /// <param name="filter"></param>
        /// <param name="orderBy"></param>
        /// <param name="order"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaAnalyticsUserActivity> BetaGetUsersV1OrganizationsAnalyticsUsersGetAutoPagingAsync(
              global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsUserGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}