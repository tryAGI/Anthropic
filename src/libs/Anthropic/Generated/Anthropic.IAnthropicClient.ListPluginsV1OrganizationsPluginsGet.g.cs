#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Plugins<br/>
        /// List the Plugins created under the organization, newest first: those in the<br/>
        /// organization's own plugin marketplaces and those in members' personal plugin<br/>
        /// marketplaces.<br/>
        /// Plugins in members' personal marketplaces are listed with the same detail as the<br/>
        /// organization's own, and their files can be downloaded through the version archive<br/>
        /// endpoint. Those downloads can be recorded on the Compliance API activity feed; the<br/>
        /// version archive endpoint says when.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:plugins` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// **Rate limit:** 300 requests per minute for the organization the key was created in (the parent organization, if the key has no organization of its own), shared by all Plugins API `GET` and validation requests.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="ownerType"></param>
        /// <param name="ownerUserId"></param>
        /// <param name="marketplaceId"></param>
        /// <param name="createdAtGte"></param>
        /// <param name="createdAtGt"></param>
        /// <param name="createdAtLte"></param>
        /// <param name="createdAtLt"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.PluginList> ListPluginsV1OrganizationsPluginsGetAsync(
            int? limit = default,
            string? page = default,
            global::Anthropic.PluginOwnerType? ownerType = default,
            string? ownerUserId = default,
            string? marketplaceId = default,
            global::System.DateTime? createdAtGte = default,
            global::System.DateTime? createdAtGt = default,
            global::System.DateTime? createdAtLte = default,
            global::System.DateTime? createdAtLt = default,
            string? organizationId = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Plugins<br/>
        /// List the Plugins created under the organization, newest first: those in the<br/>
        /// organization's own plugin marketplaces and those in members' personal plugin<br/>
        /// marketplaces.<br/>
        /// Plugins in members' personal marketplaces are listed with the same detail as the<br/>
        /// organization's own, and their files can be downloaded through the version archive<br/>
        /// endpoint. Those downloads can be recorded on the Compliance API activity feed; the<br/>
        /// version archive endpoint says when.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:plugins` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// **Rate limit:** 300 requests per minute for the organization the key was created in (the parent organization, if the key has no organization of its own), shared by all Plugins API `GET` and validation requests.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="ownerType"></param>
        /// <param name="ownerUserId"></param>
        /// <param name="marketplaceId"></param>
        /// <param name="createdAtGte"></param>
        /// <param name="createdAtGt"></param>
        /// <param name="createdAtLte"></param>
        /// <param name="createdAtLt"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.PluginList>> ListPluginsV1OrganizationsPluginsGetAsResponseAsync(
            int? limit = default,
            string? page = default,
            global::Anthropic.PluginOwnerType? ownerType = default,
            string? ownerUserId = default,
            string? marketplaceId = default,
            global::System.DateTime? createdAtGte = default,
            global::System.DateTime? createdAtGt = default,
            global::System.DateTime? createdAtLte = default,
            global::System.DateTime? createdAtLt = default,
            string? organizationId = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps ListPluginsV1OrganizationsPluginsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.Plugin&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="ownerType"></param>
        /// <param name="ownerUserId"></param>
        /// <param name="marketplaceId"></param>
        /// <param name="createdAtGte"></param>
        /// <param name="createdAtGt"></param>
        /// <param name="createdAtLte"></param>
        /// <param name="createdAtLt"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.Plugin> ListPluginsV1OrganizationsPluginsGetAutoPagingAsync(
              int? limit = default,
            global::Anthropic.PluginOwnerType? ownerType = default,
            string? ownerUserId = default,
            string? marketplaceId = default,
            global::System.DateTime? createdAtGte = default,
            global::System.DateTime? createdAtGt = default,
            global::System.DateTime? createdAtLte = default,
            global::System.DateTime? createdAtLt = default,
            string? organizationId = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}