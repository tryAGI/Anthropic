#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get Connector Usage<br/>
        /// Get per-connector usage for a given day, with cursor-based pagination.<br/>
        /// Returns connector usage metrics for the organization, sorted by connector<br/>
        /// name. Connector names are normalized from their various sources — for<br/>
        /// example, "Atlassian MCP server" and "mcp-atlassian" both appear as<br/>
        /// "atlassian". Use `group_by[]` to break usage out per member, per RBAC<br/>
        /// group, or per product surface, and `filter[]` to scope results; the<br/>
        /// parameter descriptions list the supported dimensions. Available to<br/>
        /// organizations on a Claude Enterprise plan. Requires an API key with the<br/>
        /// `read:analytics` scope.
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
        global::System.Threading.Tasks.Task<global::Anthropic.BetaAnalyticsConnectorsResponse> BetaGetConnectorsV1OrganizationsAnalyticsConnectorsGetAsync(
            global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsConnectorGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Connector Usage<br/>
        /// Get per-connector usage for a given day, with cursor-based pagination.<br/>
        /// Returns connector usage metrics for the organization, sorted by connector<br/>
        /// name. Connector names are normalized from their various sources — for<br/>
        /// example, "Atlassian MCP server" and "mcp-atlassian" both appear as<br/>
        /// "atlassian". Use `group_by[]` to break usage out per member, per RBAC<br/>
        /// group, or per product surface, and `filter[]` to scope results; the<br/>
        /// parameter descriptions list the supported dimensions. Available to<br/>
        /// organizations on a Claude Enterprise plan. Requires an API key with the<br/>
        /// `read:analytics` scope.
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
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaAnalyticsConnectorsResponse>> BetaGetConnectorsV1OrganizationsAnalyticsConnectorsGetAsResponseAsync(
            global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsConnectorGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaGetConnectorsV1OrganizationsAnalyticsConnectorsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaAnalyticsConnectorActivity&gt; that auto-pages over the response.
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
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaAnalyticsConnectorActivity> BetaGetConnectorsV1OrganizationsAnalyticsConnectorsGetAutoPagingAsync(
              global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsConnectorGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}