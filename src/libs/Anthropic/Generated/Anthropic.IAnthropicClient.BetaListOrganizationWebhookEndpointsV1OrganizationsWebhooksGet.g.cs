#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Organization Webhook Endpoints<br/>
        /// List the organization's webhook endpoints.<br/>
        /// An organization webhook endpoint belongs to the organization rather than to one of its workspaces. The list does not include webhook endpoints that<br/>
        /// belong to a workspace.<br/>
        /// Every request must include the beta header `anthropic-beta: webhooks-2026-10-07`. A request without it returns `404`, exactly as if this API did not exist. Anthropic turns organization webhook endpoints on for each organization; until yours is on, requests also return `404`. Organization webhook endpoints are in beta and are not available to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 0
        /// </param>
        /// <param name="beforeId"></param>
        /// <param name="afterId"></param>
        /// <param name="order"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaOrganizationWebhookEndpointList> BetaListOrganizationWebhookEndpointsV1OrganizationsWebhooksGetAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            int? limit = default,
            string? beforeId = default,
            string? afterId = default,
            global::Anthropic.BetaListOrganizationWebhookEndpointsV1OrganizationsWebhooksGetOrder? order = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Organization Webhook Endpoints<br/>
        /// List the organization's webhook endpoints.<br/>
        /// An organization webhook endpoint belongs to the organization rather than to one of its workspaces. The list does not include webhook endpoints that<br/>
        /// belong to a workspace.<br/>
        /// Every request must include the beta header `anthropic-beta: webhooks-2026-10-07`. A request without it returns `404`, exactly as if this API did not exist. Anthropic turns organization webhook endpoints on for each organization; until yours is on, requests also return `404`. Organization webhook endpoints are in beta and are not available to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 0
        /// </param>
        /// <param name="beforeId"></param>
        /// <param name="afterId"></param>
        /// <param name="order"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaOrganizationWebhookEndpointList>> BetaListOrganizationWebhookEndpointsV1OrganizationsWebhooksGetAsResponseAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            int? limit = default,
            string? beforeId = default,
            string? afterId = default,
            global::Anthropic.BetaListOrganizationWebhookEndpointsV1OrganizationsWebhooksGetOrder? order = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListOrganizationWebhookEndpointsV1OrganizationsWebhooksGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaOrganizationWebhookEndpoint&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 0
        /// </param>
        /// <param name="beforeId"></param>
        /// <param name="order"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="afterId">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaOrganizationWebhookEndpoint> BetaListOrganizationWebhookEndpointsV1OrganizationsWebhooksGetAutoPagingAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,             int? limit = default,
            string? beforeId = default,
            global::Anthropic.BetaListOrganizationWebhookEndpointsV1OrganizationsWebhooksGetOrder? order = default,
            string? anthropicVersion = default,
            string? afterId = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}