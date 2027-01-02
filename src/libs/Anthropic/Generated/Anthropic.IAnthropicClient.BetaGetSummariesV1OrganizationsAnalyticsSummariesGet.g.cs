#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get Activity Summaries<br/>
        /// Get organization-wide activity summaries for a date range.<br/>
        /// Returns one entry per day from `starting_date` (inclusive) to `ending_date`<br/>
        /// (exclusive) in `data`, the same `data` / `next_page` envelope as the other<br/>
        /// analytics list endpoints; the series is currently returned in full, so<br/>
        /// `next_page` is always null.<br/>
        /// Data is typically available with a 1-day lag and may be revised by a few<br/>
        /// percent over the following days: when `ending_date` is omitted it<br/>
        /// defaults to the most recent available day + 1, so the last entry covers<br/>
        /// the most recent available day. The series can be scoped to an RBAC group<br/>
        /// via `filter[]=rbac_group_id:{id}`. Available to organizations on a Claude<br/>
        /// Enterprise plan. Requires an API key with the `read:analytics` scope.
        /// </summary>
        /// <param name="startingDate"></param>
        /// <param name="endingDate"></param>
        /// <param name="limit"></param>
        /// <param name="page"></param>
        /// <param name="filter"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaAnalyticsActivitySummaryResponse> BetaGetSummariesV1OrganizationsAnalyticsSummariesGetAsync(
            global::System.DateTime startingDate,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Activity Summaries<br/>
        /// Get organization-wide activity summaries for a date range.<br/>
        /// Returns one entry per day from `starting_date` (inclusive) to `ending_date`<br/>
        /// (exclusive) in `data`, the same `data` / `next_page` envelope as the other<br/>
        /// analytics list endpoints; the series is currently returned in full, so<br/>
        /// `next_page` is always null.<br/>
        /// Data is typically available with a 1-day lag and may be revised by a few<br/>
        /// percent over the following days: when `ending_date` is omitted it<br/>
        /// defaults to the most recent available day + 1, so the last entry covers<br/>
        /// the most recent available day. The series can be scoped to an RBAC group<br/>
        /// via `filter[]=rbac_group_id:{id}`. Available to organizations on a Claude<br/>
        /// Enterprise plan. Requires an API key with the `read:analytics` scope.
        /// </summary>
        /// <param name="startingDate"></param>
        /// <param name="endingDate"></param>
        /// <param name="limit"></param>
        /// <param name="page"></param>
        /// <param name="filter"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaAnalyticsActivitySummaryResponse>> BetaGetSummariesV1OrganizationsAnalyticsSummariesGetAsResponseAsync(
            global::System.DateTime startingDate,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaGetSummariesV1OrganizationsAnalyticsSummariesGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaAnalyticsSingleDayActivitySummary&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="startingDate"></param>
        /// <param name="endingDate"></param>
        /// <param name="limit"></param>
        /// <param name="filter"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaAnalyticsSingleDayActivitySummary> BetaGetSummariesV1OrganizationsAnalyticsSummariesGetAutoPagingAsync(
            global::System.DateTime startingDate,             global::System.DateTime? endingDate = default,
            int? limit = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}