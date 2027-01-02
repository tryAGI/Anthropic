#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get Messages Usage Report<br/>
        /// [Legacy] Get a report of your organization's Messages API usage, aggregated into time buckets.<br/>
        /// This endpoint is part of the legacy Usage and Cost API. For new integrations, use [`GET /v1/organizations/analytics/usage`](/docs/en/api/beta/organization/analytics/usage/list) in the Usage and Cost Analytics API instead. To move an existing integration, see [Migrate from the Usage and Cost API](/docs/en/manage-claude/usage-cost-analytics-api#migrate-from-usage-cost-api).
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="page"></param>
        /// <param name="startingAt"></param>
        /// <param name="endingAt"></param>
        /// <param name="apiKeyIds"></param>
        /// <param name="workspaceIds"></param>
        /// <param name="accountIds"></param>
        /// <param name="serviceAccountIds"></param>
        /// <param name="models"></param>
        /// <param name="serviceTiers"></param>
        /// <param name="contextWindow"></param>
        /// <param name="inferenceGeos"></param>
        /// <param name="speeds"></param>
        /// <param name="groupBy"></param>
        /// <param name="bucketWidth">
        /// Default Value: 1d
        /// </param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaGetMessagesUsageReportResponse> BetaGetMessagesUsageReportV1OrganizationsUsageReportMessagesGetAsync(
            global::System.DateTime startingAt,
            int? limit = default,
            string? page = default,
            global::System.DateTime? endingAt = default,
            global::System.Collections.Generic.IList<string>? apiKeyIds = default,
            global::System.Collections.Generic.IList<string>? workspaceIds = default,
            global::System.Collections.Generic.IList<string>? accountIds = default,
            global::System.Collections.Generic.IList<string>? serviceAccountIds = default,
            global::System.Collections.Generic.IList<string>? models = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaUsageReportServiceTier>? serviceTiers = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaMessagesUsageReportContextWindow>? contextWindow = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaInferenceGeoFilter>? inferenceGeos = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaSpeed>? speeds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaMessagesUsageReportGroupBy>? groupBy = default,
            global::Anthropic.BetaMessagesUsageReportTimeBucketWidth? bucketWidth = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Messages Usage Report<br/>
        /// [Legacy] Get a report of your organization's Messages API usage, aggregated into time buckets.<br/>
        /// This endpoint is part of the legacy Usage and Cost API. For new integrations, use [`GET /v1/organizations/analytics/usage`](/docs/en/api/beta/organization/analytics/usage/list) in the Usage and Cost Analytics API instead. To move an existing integration, see [Migrate from the Usage and Cost API](/docs/en/manage-claude/usage-cost-analytics-api#migrate-from-usage-cost-api).
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="page"></param>
        /// <param name="startingAt"></param>
        /// <param name="endingAt"></param>
        /// <param name="apiKeyIds"></param>
        /// <param name="workspaceIds"></param>
        /// <param name="accountIds"></param>
        /// <param name="serviceAccountIds"></param>
        /// <param name="models"></param>
        /// <param name="serviceTiers"></param>
        /// <param name="contextWindow"></param>
        /// <param name="inferenceGeos"></param>
        /// <param name="speeds"></param>
        /// <param name="groupBy"></param>
        /// <param name="bucketWidth">
        /// Default Value: 1d
        /// </param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaGetMessagesUsageReportResponse>> BetaGetMessagesUsageReportV1OrganizationsUsageReportMessagesGetAsResponseAsync(
            global::System.DateTime startingAt,
            int? limit = default,
            string? page = default,
            global::System.DateTime? endingAt = default,
            global::System.Collections.Generic.IList<string>? apiKeyIds = default,
            global::System.Collections.Generic.IList<string>? workspaceIds = default,
            global::System.Collections.Generic.IList<string>? accountIds = default,
            global::System.Collections.Generic.IList<string>? serviceAccountIds = default,
            global::System.Collections.Generic.IList<string>? models = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaUsageReportServiceTier>? serviceTiers = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaMessagesUsageReportContextWindow>? contextWindow = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaInferenceGeoFilter>? inferenceGeos = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaSpeed>? speeds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaMessagesUsageReportGroupBy>? groupBy = default,
            global::Anthropic.BetaMessagesUsageReportTimeBucketWidth? bucketWidth = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaGetMessagesUsageReportV1OrganizationsUsageReportMessagesGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaMessagesUsageReportTimeBucket&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="startingAt"></param>
        /// <param name="endingAt"></param>
        /// <param name="apiKeyIds"></param>
        /// <param name="workspaceIds"></param>
        /// <param name="accountIds"></param>
        /// <param name="serviceAccountIds"></param>
        /// <param name="models"></param>
        /// <param name="serviceTiers"></param>
        /// <param name="contextWindow"></param>
        /// <param name="inferenceGeos"></param>
        /// <param name="speeds"></param>
        /// <param name="groupBy"></param>
        /// <param name="bucketWidth">
        /// Default Value: 1d
        /// </param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaMessagesUsageReportTimeBucket> BetaGetMessagesUsageReportV1OrganizationsUsageReportMessagesGetAutoPagingAsync(
            global::System.DateTime startingAt,             int? limit = default,
            global::System.DateTime? endingAt = default,
            global::System.Collections.Generic.IList<string>? apiKeyIds = default,
            global::System.Collections.Generic.IList<string>? workspaceIds = default,
            global::System.Collections.Generic.IList<string>? accountIds = default,
            global::System.Collections.Generic.IList<string>? serviceAccountIds = default,
            global::System.Collections.Generic.IList<string>? models = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaUsageReportServiceTier>? serviceTiers = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaMessagesUsageReportContextWindow>? contextWindow = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaInferenceGeoFilter>? inferenceGeos = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaSpeed>? speeds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaMessagesUsageReportGroupBy>? groupBy = default,
            global::Anthropic.BetaMessagesUsageReportTimeBucketWidth? bucketWidth = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}