#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Spend Limits<br/>
        /// List the organization's spend limits.<br/>
        /// A Claude Console organization's limits, including any read-only `usage_tier`<br/>
        /// limit, come newest first. Listing them is in an early access preview. To<br/>
        /// request access, contact your Anthropic account team. A Claude Enterprise<br/>
        /// organization's limits are grouped by scope type, in the order `organization`,<br/>
        /// `seat_tier`, `rbac_group`, `organization_service`, `user`; within a type they<br/>
        /// come in a fixed order that is not creation order.
        /// </summary>
        /// <param name="scopeType"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="workspaceId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaListSpendLimitsResponse> BetaListSpendLimitsV1OrganizationsSpendLimitsGetAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::System.Collections.Generic.IList<global::Anthropic.BetaListSpendLimitsV1OrganizationsSpendLimitsGetScopeTypeVariant1Item>? scopeType = default,
            int? limit = default,
            string? page = default,
            string? workspaceId = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Spend Limits<br/>
        /// List the organization's spend limits.<br/>
        /// A Claude Console organization's limits, including any read-only `usage_tier`<br/>
        /// limit, come newest first. Listing them is in an early access preview. To<br/>
        /// request access, contact your Anthropic account team. A Claude Enterprise<br/>
        /// organization's limits are grouped by scope type, in the order `organization`,<br/>
        /// `seat_tier`, `rbac_group`, `organization_service`, `user`; within a type they<br/>
        /// come in a fixed order that is not creation order.
        /// </summary>
        /// <param name="scopeType"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="workspaceId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaListSpendLimitsResponse>> BetaListSpendLimitsV1OrganizationsSpendLimitsGetAsResponseAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::System.Collections.Generic.IList<global::Anthropic.BetaListSpendLimitsV1OrganizationsSpendLimitsGetScopeTypeVariant1Item>? scopeType = default,
            int? limit = default,
            string? page = default,
            string? workspaceId = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListSpendLimitsV1OrganizationsSpendLimitsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaSpendLimit&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="scopeType"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="workspaceId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaSpendLimit> BetaListSpendLimitsV1OrganizationsSpendLimitsGetAutoPagingAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,             global::System.Collections.Generic.IList<global::Anthropic.BetaListSpendLimitsV1OrganizationsSpendLimitsGetScopeTypeVariant1Item>? scopeType = default,
            int? limit = default,
            string? workspaceId = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}