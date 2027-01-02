#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get Plugin Usage<br/>
        /// Get per-plugin install + invocation usage for a given day, with pagination.<br/>
        /// Returns plugin usage metrics for the organization across Claude Code,<br/>
        /// Cowork, and Chat and Cowork unified (Cowork's features inside claude.ai<br/>
        /// chat), sorted by plugin name. The `plugin_name` value `third-party` is an<br/>
        /// aggregate bucket, not a plugin: it collects plugin activity, from any<br/>
        /// surface, for which the reporting client did not provide a plugin name — so<br/>
        /// an organization's own plugins can contribute both to their own named rows<br/>
        /// and to this bucket.<br/>
        /// The `plugin_name` value `anthropic-skills` is usually not a plugin that<br/>
        /// members installed. It collects use of skills that the Claude desktop app<br/>
        /// adds to some of the Cowork and Claude Code sessions it runs, such as<br/>
        /// Anthropic's built-in skills and skills enabled on a member's account.<br/>
        /// Skills used in chat or in cloud sessions almost never add to this row. So<br/>
        /// it can fall even when skill use does not, for example when work moves to<br/>
        /// chat or cloud sessions after Chat and Cowork unified is turned on.<br/>
        /// Skill use recorded without any plugin is in no `/plugins` row.<br/>
        /// `third-party` does not collect it, because that row is for plugins whose<br/>
        /// name was not provided. Outside those desktop sessions, this can include<br/>
        /// skills enabled on a member's account. Use `/skills` to track skill use.<br/>
        /// Use `group_by[]` to break usage out per member, per RBAC group, or per<br/>
        /// product surface, and `filter[]` to scope results; the parameter<br/>
        /// descriptions list the supported dimensions. Requires an API key with the<br/>
        /// `read:analytics` scope. `starting_date` / `ending_date` select<br/>
        /// range-rollup mode like `/skills`.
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
        global::System.Threading.Tasks.Task<global::Anthropic.BetaAnalyticsPluginsResponse> BetaGetPluginsV1OrganizationsAnalyticsPluginsGetAsync(
            global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsPluginGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Plugin Usage<br/>
        /// Get per-plugin install + invocation usage for a given day, with pagination.<br/>
        /// Returns plugin usage metrics for the organization across Claude Code,<br/>
        /// Cowork, and Chat and Cowork unified (Cowork's features inside claude.ai<br/>
        /// chat), sorted by plugin name. The `plugin_name` value `third-party` is an<br/>
        /// aggregate bucket, not a plugin: it collects plugin activity, from any<br/>
        /// surface, for which the reporting client did not provide a plugin name — so<br/>
        /// an organization's own plugins can contribute both to their own named rows<br/>
        /// and to this bucket.<br/>
        /// The `plugin_name` value `anthropic-skills` is usually not a plugin that<br/>
        /// members installed. It collects use of skills that the Claude desktop app<br/>
        /// adds to some of the Cowork and Claude Code sessions it runs, such as<br/>
        /// Anthropic's built-in skills and skills enabled on a member's account.<br/>
        /// Skills used in chat or in cloud sessions almost never add to this row. So<br/>
        /// it can fall even when skill use does not, for example when work moves to<br/>
        /// chat or cloud sessions after Chat and Cowork unified is turned on.<br/>
        /// Skill use recorded without any plugin is in no `/plugins` row.<br/>
        /// `third-party` does not collect it, because that row is for plugins whose<br/>
        /// name was not provided. Outside those desktop sessions, this can include<br/>
        /// skills enabled on a member's account. Use `/skills` to track skill use.<br/>
        /// Use `group_by[]` to break usage out per member, per RBAC group, or per<br/>
        /// product surface, and `filter[]` to scope results; the parameter<br/>
        /// descriptions list the supported dimensions. Requires an API key with the<br/>
        /// `read:analytics` scope. `starting_date` / `ending_date` select<br/>
        /// range-rollup mode like `/skills`.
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
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaAnalyticsPluginsResponse>> BetaGetPluginsV1OrganizationsAnalyticsPluginsGetAsResponseAsync(
            global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsPluginGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaGetPluginsV1OrganizationsAnalyticsPluginsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaAnalyticsPluginActivity&gt; that auto-pages over the response.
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
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaAnalyticsPluginActivity> BetaGetPluginsV1OrganizationsAnalyticsPluginsGetAutoPagingAsync(
              global::System.DateTime? date = default,
            global::System.DateTime? startingDate = default,
            global::System.DateTime? endingDate = default,
            int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaAnalyticsPluginGroupBy>? groupBy = default,
            global::System.Collections.Generic.IList<string>? filter = default,
            string? orderBy = default,
            global::Anthropic.BetaAnalyticsOrder? order = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}