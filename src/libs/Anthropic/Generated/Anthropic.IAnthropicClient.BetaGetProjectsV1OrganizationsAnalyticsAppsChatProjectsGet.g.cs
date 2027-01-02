#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get Chat Project Usage<br/>
        /// Get per-project activity for a given day, with cursor-based pagination.<br/>
        /// Returns activity metrics for each project in the organization, sorted by<br/>
        /// project ID. Use `group_by[]` to break projects out per member or per RBAC<br/>
        /// group, and `filter[]` to scope results; the parameter descriptions list the<br/>
        /// supported dimensions. Available to organizations on a Claude Enterprise<br/>
        /// plan. Requires an API key with the `read:analytics` scope.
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
        global::System.Threading.Tasks.Task<global::Anthropic.BetaAnalyticsProjectsResponse> BetaGetProjectsV1OrganizationsAnalyticsAppsChatProjectsGetAsync(
            global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsProjectGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Chat Project Usage<br/>
        /// Get per-project activity for a given day, with cursor-based pagination.<br/>
        /// Returns activity metrics for each project in the organization, sorted by<br/>
        /// project ID. Use `group_by[]` to break projects out per member or per RBAC<br/>
        /// group, and `filter[]` to scope results; the parameter descriptions list the<br/>
        /// supported dimensions. Available to organizations on a Claude Enterprise<br/>
        /// plan. Requires an API key with the `read:analytics` scope.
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
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaAnalyticsProjectsResponse>> BetaGetProjectsV1OrganizationsAnalyticsAppsChatProjectsGetAsResponseAsync(
            global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsProjectGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaGetProjectsV1OrganizationsAnalyticsAppsChatProjectsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaAnalyticsProjectActivity&gt; that auto-pages over the response.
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
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaAnalyticsProjectActivity> BetaGetProjectsV1OrganizationsAnalyticsAppsChatProjectsGetAutoPagingAsync(
              global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsProjectGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}