#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Plugin Marketplaces<br/>
        /// List the plugin marketplaces Plugins live in, newest first: the organization's own<br/>
        /// and its members' personal ones.<br/>
        /// Plugin marketplaces are created, connected to a repository and deleted in<br/>
        /// claude.ai, not through this API. The organization's library marketplace, the<br/>
        /// organization-owned `manual` marketplace that uploads go to when no marketplace is<br/>
        /// named, is created the first time something is put in it and is listed from then on.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:plugins` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// **Rate limit:** 300 requests per minute for the organization the key was created in (the parent organization, if the key has no organization of its own), shared by all Plugins API `GET` and validation requests.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="ownerType"></param>
        /// <param name="source"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaPluginMarketplaceList> BetaListPluginMarketplacesV1OrganizationsPluginMarketplacesGetAsync(
            int? limit = default,
            string? page = default,
            global::Anthropic.BetaPluginOwnerType? ownerType = default,
            global::Anthropic.BetaPluginMarketplaceSource? source = default,
            string? organizationId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Plugin Marketplaces<br/>
        /// List the plugin marketplaces Plugins live in, newest first: the organization's own<br/>
        /// and its members' personal ones.<br/>
        /// Plugin marketplaces are created, connected to a repository and deleted in<br/>
        /// claude.ai, not through this API. The organization's library marketplace, the<br/>
        /// organization-owned `manual` marketplace that uploads go to when no marketplace is<br/>
        /// named, is created the first time something is put in it and is listed from then on.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:plugins` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// **Rate limit:** 300 requests per minute for the organization the key was created in (the parent organization, if the key has no organization of its own), shared by all Plugins API `GET` and validation requests.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="ownerType"></param>
        /// <param name="source"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaPluginMarketplaceList>> BetaListPluginMarketplacesV1OrganizationsPluginMarketplacesGetAsResponseAsync(
            int? limit = default,
            string? page = default,
            global::Anthropic.BetaPluginOwnerType? ownerType = default,
            global::Anthropic.BetaPluginMarketplaceSource? source = default,
            string? organizationId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListPluginMarketplacesV1OrganizationsPluginMarketplacesGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaPluginMarketplace&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="ownerType"></param>
        /// <param name="source"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaPluginMarketplace> BetaListPluginMarketplacesV1OrganizationsPluginMarketplacesGetAutoPagingAsync(
              int? limit = default,
            global::Anthropic.BetaPluginOwnerType? ownerType = default,
            global::Anthropic.BetaPluginMarketplaceSource? source = default,
            string? organizationId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}