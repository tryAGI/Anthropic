#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Federation Rule Workspaces<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// List workspaces where this federation rule is enabled.<br/>
        /// Returns all workspace enablements in a single response; the `limit` and<br/>
        /// `page` parameters are accepted but have no effect, and `next_page` is<br/>
        /// always `null`. Returns explicit per-workspace enablements only; for<br/>
        /// rules with `applies_to_all_workspaces` or a legacy single<br/>
        /// `workspace_id`, check those fields on the rule itself.
        /// </summary>
        /// <param name="federationRuleId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaFederationRuleWorkspaceListResponse> BetaListFederationRuleWorkspacesV1OrganizationsFederationRulesFederationRuleIdWorkspacesGetAsync(
            string federationRuleId,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Federation Rule Workspaces<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// List workspaces where this federation rule is enabled.<br/>
        /// Returns all workspace enablements in a single response; the `limit` and<br/>
        /// `page` parameters are accepted but have no effect, and `next_page` is<br/>
        /// always `null`. Returns explicit per-workspace enablements only; for<br/>
        /// rules with `applies_to_all_workspaces` or a legacy single<br/>
        /// `workspace_id`, check those fields on the rule itself.
        /// </summary>
        /// <param name="federationRuleId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaFederationRuleWorkspaceListResponse>> BetaListFederationRuleWorkspacesV1OrganizationsFederationRulesFederationRuleIdWorkspacesGetAsResponseAsync(
            string federationRuleId,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListFederationRuleWorkspacesV1OrganizationsFederationRulesFederationRuleIdWorkspacesGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaFederationRuleWorkspace&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="federationRuleId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaFederationRuleWorkspace> BetaListFederationRuleWorkspacesV1OrganizationsFederationRulesFederationRuleIdWorkspacesGetAutoPagingAsync(
            string federationRuleId,             int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}