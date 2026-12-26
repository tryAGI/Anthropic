#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get Token Usage By Dimension<br/>
        /// Get token usage across a date range, broken out by dimension.<br/>
        /// Returns one row per combination of the requested `group_by[]`<br/>
        /// dimensions (and time bucket, when `time_bucket_width` is set) that has<br/>
        /// usage in the range, ranked by the `order_by` metric or ordered by time<br/>
        /// bucket; every combination is returned across pages. With no `group_by[]`<br/>
        /// and no `time_bucket_width`, a single row aggregates the whole range.<br/>
        /// Includes all usage, whether or not it is attributable to a seat user.<br/>
        /// Requires an API key with the `read:analytics` scope, or an Admin API key.<br/>
        /// This endpoint is in beta and is not available to organizations with HIPAA<br/>
        /// readiness enabled: their API requests return a 400 error. A parent<br/>
        /// organization's report across its child organizations leaves out the child<br/>
        /// organizations that have HIPAA readiness enabled. If the parent has child<br/>
        /// organizations and all of them have HIPAA readiness enabled, the request<br/>
        /// returns a 400 error.
        /// </summary>
        /// <param name="startingAt"></param>
        /// <param name="endingAt"></param>
        /// <param name="products"></param>
        /// <param name="models"></param>
        /// <param name="contextWindows"></param>
        /// <param name="inferenceGeos"></param>
        /// <param name="speeds"></param>
        /// <param name="slackChannelIds"></param>
        /// <param name="claudeTagCategories"></param>
        /// <param name="claudeTagUserIds"></param>
        /// <param name="workspaceIds"></param>
        /// <param name="serviceTiers"></param>
        /// <param name="rbacGroupIds"></param>
        /// <param name="userProfileIds"></param>
        /// <param name="agentIds"></param>
        /// <param name="environmentIds"></param>
        /// <param name="deploymentIds"></param>
        /// <param name="sessionIds"></param>
        /// <param name="actorIds"></param>
        /// <param name="actorTypes"></param>
        /// <param name="apiKeyIds"></param>
        /// <param name="claudeProjectIds"></param>
        /// <param name="organizationIds"></param>
        /// <param name="timeBucketWidth"></param>
        /// <param name="order">
        /// Default Value: desc
        /// </param>
        /// <param name="excludeDeletedUsers">
        /// Default Value: false
        /// </param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="orderBy">
        /// Default Value: total_tokens
        /// </param>
        /// <param name="groupBy"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="tags"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaAnalyticsFlatUsageResponse> BetaGetUsageV1OrganizationsAnalyticsUsageGetAsync(
            global::System.DateTime startingAt,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::System.DateTime? endingAt = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsUsageCostProductFilter>? products = default,
            global::System.Collections.Generic.IList<string>? models = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaMessagesUsageReportContextWindow>? contextWindows = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaInferenceGeoFilter>? inferenceGeos = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsSpeed>? speeds = default,
            global::System.Collections.Generic.IList<string>? slackChannelIds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsClaudeTagCategory>? claudeTagCategories = default,
            global::System.Collections.Generic.IList<string>? claudeTagUserIds = default,
            global::System.Collections.Generic.IList<string>? workspaceIds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaUsageReportServiceTier>? serviceTiers = default,
            global::System.Collections.Generic.IList<string>? rbacGroupIds = default,
            global::System.Collections.Generic.IList<string>? userProfileIds = default,
            global::System.Collections.Generic.IList<string>? agentIds = default,
            global::System.Collections.Generic.IList<string>? environmentIds = default,
            global::System.Collections.Generic.IList<string>? deploymentIds = default,
            global::System.Collections.Generic.IList<string>? sessionIds = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsActorType>? actorTypes = default,
            global::System.Collections.Generic.IList<string>? apiKeyIds = default,
            global::System.Collections.Generic.IList<string>? claudeProjectIds = default,
            global::System.Collections.Generic.IList<string>? organizationIds = default,
            global::Anthropic.BetaAnalyticsTimeBucketWidth? timeBucketWidth = default,
            global::Anthropic.BetaAnalyticsUsageCostSortOrder? order = default,
            bool? excludeDeletedUsers = default,
            int? limit = default,
            string? page = default,
            global::Anthropic.BetaAnalyticsFlatUsageOrderBy? orderBy = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnyOf<global::Anthropic.BetaAnalyticsUsageGroupBy?, string>>? groupBy = default,
            string? anthropicVersion = default,
            global::Anthropic.BetaGetUsageV1OrganizationsAnalyticsUsageGetTags? tags = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Token Usage By Dimension<br/>
        /// Get token usage across a date range, broken out by dimension.<br/>
        /// Returns one row per combination of the requested `group_by[]`<br/>
        /// dimensions (and time bucket, when `time_bucket_width` is set) that has<br/>
        /// usage in the range, ranked by the `order_by` metric or ordered by time<br/>
        /// bucket; every combination is returned across pages. With no `group_by[]`<br/>
        /// and no `time_bucket_width`, a single row aggregates the whole range.<br/>
        /// Includes all usage, whether or not it is attributable to a seat user.<br/>
        /// Requires an API key with the `read:analytics` scope, or an Admin API key.<br/>
        /// This endpoint is in beta and is not available to organizations with HIPAA<br/>
        /// readiness enabled: their API requests return a 400 error. A parent<br/>
        /// organization's report across its child organizations leaves out the child<br/>
        /// organizations that have HIPAA readiness enabled. If the parent has child<br/>
        /// organizations and all of them have HIPAA readiness enabled, the request<br/>
        /// returns a 400 error.
        /// </summary>
        /// <param name="startingAt"></param>
        /// <param name="endingAt"></param>
        /// <param name="products"></param>
        /// <param name="models"></param>
        /// <param name="contextWindows"></param>
        /// <param name="inferenceGeos"></param>
        /// <param name="speeds"></param>
        /// <param name="slackChannelIds"></param>
        /// <param name="claudeTagCategories"></param>
        /// <param name="claudeTagUserIds"></param>
        /// <param name="workspaceIds"></param>
        /// <param name="serviceTiers"></param>
        /// <param name="rbacGroupIds"></param>
        /// <param name="userProfileIds"></param>
        /// <param name="agentIds"></param>
        /// <param name="environmentIds"></param>
        /// <param name="deploymentIds"></param>
        /// <param name="sessionIds"></param>
        /// <param name="actorIds"></param>
        /// <param name="actorTypes"></param>
        /// <param name="apiKeyIds"></param>
        /// <param name="claudeProjectIds"></param>
        /// <param name="organizationIds"></param>
        /// <param name="timeBucketWidth"></param>
        /// <param name="order">
        /// Default Value: desc
        /// </param>
        /// <param name="excludeDeletedUsers">
        /// Default Value: false
        /// </param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="orderBy">
        /// Default Value: total_tokens
        /// </param>
        /// <param name="groupBy"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="tags"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaAnalyticsFlatUsageResponse>> BetaGetUsageV1OrganizationsAnalyticsUsageGetAsResponseAsync(
            global::System.DateTime startingAt,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::System.DateTime? endingAt = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsUsageCostProductFilter>? products = default,
            global::System.Collections.Generic.IList<string>? models = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaMessagesUsageReportContextWindow>? contextWindows = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaInferenceGeoFilter>? inferenceGeos = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsSpeed>? speeds = default,
            global::System.Collections.Generic.IList<string>? slackChannelIds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsClaudeTagCategory>? claudeTagCategories = default,
            global::System.Collections.Generic.IList<string>? claudeTagUserIds = default,
            global::System.Collections.Generic.IList<string>? workspaceIds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaUsageReportServiceTier>? serviceTiers = default,
            global::System.Collections.Generic.IList<string>? rbacGroupIds = default,
            global::System.Collections.Generic.IList<string>? userProfileIds = default,
            global::System.Collections.Generic.IList<string>? agentIds = default,
            global::System.Collections.Generic.IList<string>? environmentIds = default,
            global::System.Collections.Generic.IList<string>? deploymentIds = default,
            global::System.Collections.Generic.IList<string>? sessionIds = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsActorType>? actorTypes = default,
            global::System.Collections.Generic.IList<string>? apiKeyIds = default,
            global::System.Collections.Generic.IList<string>? claudeProjectIds = default,
            global::System.Collections.Generic.IList<string>? organizationIds = default,
            global::Anthropic.BetaAnalyticsTimeBucketWidth? timeBucketWidth = default,
            global::Anthropic.BetaAnalyticsUsageCostSortOrder? order = default,
            bool? excludeDeletedUsers = default,
            int? limit = default,
            string? page = default,
            global::Anthropic.BetaAnalyticsFlatUsageOrderBy? orderBy = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnyOf<global::Anthropic.BetaAnalyticsUsageGroupBy?, string>>? groupBy = default,
            string? anthropicVersion = default,
            global::Anthropic.BetaGetUsageV1OrganizationsAnalyticsUsageGetTags? tags = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaGetUsageV1OrganizationsAnalyticsUsageGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaAnalyticsFlatUsageItem&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="startingAt"></param>
        /// <param name="endingAt"></param>
        /// <param name="products"></param>
        /// <param name="models"></param>
        /// <param name="contextWindows"></param>
        /// <param name="inferenceGeos"></param>
        /// <param name="speeds"></param>
        /// <param name="slackChannelIds"></param>
        /// <param name="claudeTagCategories"></param>
        /// <param name="claudeTagUserIds"></param>
        /// <param name="workspaceIds"></param>
        /// <param name="serviceTiers"></param>
        /// <param name="rbacGroupIds"></param>
        /// <param name="userProfileIds"></param>
        /// <param name="agentIds"></param>
        /// <param name="environmentIds"></param>
        /// <param name="deploymentIds"></param>
        /// <param name="sessionIds"></param>
        /// <param name="actorIds"></param>
        /// <param name="actorTypes"></param>
        /// <param name="apiKeyIds"></param>
        /// <param name="claudeProjectIds"></param>
        /// <param name="organizationIds"></param>
        /// <param name="timeBucketWidth"></param>
        /// <param name="order">
        /// Default Value: desc
        /// </param>
        /// <param name="excludeDeletedUsers">
        /// Default Value: false
        /// </param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="orderBy">
        /// Default Value: total_tokens
        /// </param>
        /// <param name="groupBy"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="tags"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaAnalyticsFlatUsageItem> BetaGetUsageV1OrganizationsAnalyticsUsageGetAutoPagingAsync(
            global::System.DateTime startingAt,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,             global::System.DateTime? endingAt = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsUsageCostProductFilter>? products = default,
            global::System.Collections.Generic.IList<string>? models = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaMessagesUsageReportContextWindow>? contextWindows = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaInferenceGeoFilter>? inferenceGeos = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsSpeed>? speeds = default,
            global::System.Collections.Generic.IList<string>? slackChannelIds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsClaudeTagCategory>? claudeTagCategories = default,
            global::System.Collections.Generic.IList<string>? claudeTagUserIds = default,
            global::System.Collections.Generic.IList<string>? workspaceIds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaUsageReportServiceTier>? serviceTiers = default,
            global::System.Collections.Generic.IList<string>? rbacGroupIds = default,
            global::System.Collections.Generic.IList<string>? userProfileIds = default,
            global::System.Collections.Generic.IList<string>? agentIds = default,
            global::System.Collections.Generic.IList<string>? environmentIds = default,
            global::System.Collections.Generic.IList<string>? deploymentIds = default,
            global::System.Collections.Generic.IList<string>? sessionIds = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsActorType>? actorTypes = default,
            global::System.Collections.Generic.IList<string>? apiKeyIds = default,
            global::System.Collections.Generic.IList<string>? claudeProjectIds = default,
            global::System.Collections.Generic.IList<string>? organizationIds = default,
            global::Anthropic.BetaAnalyticsTimeBucketWidth? timeBucketWidth = default,
            global::Anthropic.BetaAnalyticsUsageCostSortOrder? order = default,
            bool? excludeDeletedUsers = default,
            int? limit = default,
            global::Anthropic.BetaAnalyticsFlatUsageOrderBy? orderBy = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnyOf<global::Anthropic.BetaAnalyticsUsageGroupBy?, string>>? groupBy = default,
            string? anthropicVersion = default,
            global::Anthropic.BetaGetUsageV1OrganizationsAnalyticsUsageGetTags? tags = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}