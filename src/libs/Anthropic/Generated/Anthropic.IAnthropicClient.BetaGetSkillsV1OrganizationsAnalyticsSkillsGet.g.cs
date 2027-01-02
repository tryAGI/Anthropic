#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get Skill Usage<br/>
        /// Get per-skill usage for a given day, with cursor-based pagination.<br/>
        /// Returns skill usage metrics for the organization, sorted by skill name.<br/>
        /// Use `group_by[]` to break usage out per member, per RBAC group, or per<br/>
        /// product surface, and `filter[]` to scope results; the parameter<br/>
        /// descriptions list the supported dimensions. Available to organizations<br/>
        /// on a Claude Enterprise plan. Requires an API key with the<br/>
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
        global::System.Threading.Tasks.Task<global::Anthropic.BetaAnalyticsSkillsResponse> BetaGetSkillsV1OrganizationsAnalyticsSkillsGetAsync(
            global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsSkillGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Skill Usage<br/>
        /// Get per-skill usage for a given day, with cursor-based pagination.<br/>
        /// Returns skill usage metrics for the organization, sorted by skill name.<br/>
        /// Use `group_by[]` to break usage out per member, per RBAC group, or per<br/>
        /// product surface, and `filter[]` to scope results; the parameter<br/>
        /// descriptions list the supported dimensions. Available to organizations<br/>
        /// on a Claude Enterprise plan. Requires an API key with the<br/>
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
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaAnalyticsSkillsResponse>> BetaGetSkillsV1OrganizationsAnalyticsSkillsGetAsResponseAsync(
            global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsSkillGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaGetSkillsV1OrganizationsAnalyticsSkillsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaAnalyticsSkillActivity&gt; that auto-pages over the response.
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
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaAnalyticsSkillActivity> BetaGetSkillsV1OrganizationsAnalyticsSkillsGetAutoPagingAsync(
              global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsSkillGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}