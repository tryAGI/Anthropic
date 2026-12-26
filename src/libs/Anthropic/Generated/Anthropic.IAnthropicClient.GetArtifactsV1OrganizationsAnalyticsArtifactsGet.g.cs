#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get Artifact Activity<br/>
        /// Get artifact-creation activity for a given day, broken out by MIME type.<br/>
        /// Returns the full (`artifact_type`, `is_shared`) cube for the organization;<br/>
        /// `next_page` is null except for grouped queries, which paginate. The cube<br/>
        /// can be broken out per product, per member, or per RBAC group via<br/>
        /// `group_by[]`, and scoped via `filter[]`. Requires an API key with the<br/>
        /// `read:analytics` scope.
        /// </summary>
        /// <param name="date"></param>
        /// <param name="limit"></param>
        /// <param name="page"></param>
        /// <param name="groupBy"></param>
        /// <param name="filter"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AnalyticsArtifactsResponse> GetArtifactsV1OrganizationsAnalyticsArtifactsGetAsync(
            global::System.DateTime date,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnalyticsArtifactGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Artifact Activity<br/>
        /// Get artifact-creation activity for a given day, broken out by MIME type.<br/>
        /// Returns the full (`artifact_type`, `is_shared`) cube for the organization;<br/>
        /// `next_page` is null except for grouped queries, which paginate. The cube<br/>
        /// can be broken out per product, per member, or per RBAC group via<br/>
        /// `group_by[]`, and scoped via `filter[]`. Requires an API key with the<br/>
        /// `read:analytics` scope.
        /// </summary>
        /// <param name="date"></param>
        /// <param name="limit"></param>
        /// <param name="page"></param>
        /// <param name="groupBy"></param>
        /// <param name="filter"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.AnalyticsArtifactsResponse>> GetArtifactsV1OrganizationsAnalyticsArtifactsGetAsResponseAsync(
            global::System.DateTime date,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnalyticsArtifactGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps GetArtifactsV1OrganizationsAnalyticsArtifactsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.AnalyticsArtifactActivity&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="date"></param>
        /// <param name="limit"></param>
        /// <param name="groupBy"></param>
        /// <param name="filter"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.AnalyticsArtifactActivity> GetArtifactsV1OrganizationsAnalyticsArtifactsGetAutoPagingAsync(
            global::System.DateTime date,             int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnalyticsArtifactGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}