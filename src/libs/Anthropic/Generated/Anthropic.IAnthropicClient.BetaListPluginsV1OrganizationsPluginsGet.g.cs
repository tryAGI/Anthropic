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
        /// Number of items to return per page.<br/>
        /// Defaults to `20`. Ranges from `1` to `100`.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="page">
        /// Optionally set to the `next_page` token from the previous response.
        /// </param>
        /// <param name="ownerType">
        /// `organization` for Plugins in the organization's plugin marketplaces, `user` for Plugins in members' personal plugin marketplaces.
        /// </param>
        /// <param name="ownerUserId">
        /// Only Plugins in this member's personal plugin marketplaces (prefixed `user_`); a removed member's ID is accepted.
        /// </param>
        /// <param name="marketplaceId">
        /// Only Plugins in this plugin marketplace (prefixed `marketplace_`).
        /// </param>
        /// <param name="createdAtGte">
        /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
        /// </param>
        /// <param name="createdAtGt">
        /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
        /// </param>
        /// <param name="createdAtLte">
        /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
        /// </param>
        /// <param name="createdAtLt">
        /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
        /// </param>
        /// <param name="organizationId">
        /// For a `read:org_audit` or `read:compliance_org_data` key created for all of a parent organization's linked organizations: a child organization of that parent to read instead of the organization the key was created in, given as the organization's UUID or its `org_`-prefixed ID. A value that is neither returns a 400; an organization that is not a child of the key's parent, or where the Plugins API is not available, returns a 404. Any other key may pass only its own organization's ID here; another organization returns a 404. A key with no organization of its own must always pass `organization_id`.
        /// </param>
        /// <param name="anthropicBeta">
        /// Optional header to specify the beta version(s) you want to use.
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaPluginList> BetaListPluginsV1OrganizationsPluginsGetAsync(
            int? limit = default,
            string? page = default,
            global::Anthropic.BetaPluginOwnerType? ownerType = default,
            string? ownerUserId = default,
            string? marketplaceId = default,
            global::System.DateTime? createdAtGte = default,
            global::System.DateTime? createdAtGt = default,
            global::System.DateTime? createdAtLte = default,
            global::System.DateTime? createdAtLt = default,
            string? organizationId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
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
        /// Number of items to return per page.<br/>
        /// Defaults to `20`. Ranges from `1` to `100`.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="page">
        /// Optionally set to the `next_page` token from the previous response.
        /// </param>
        /// <param name="ownerType">
        /// `organization` for Plugins in the organization's plugin marketplaces, `user` for Plugins in members' personal plugin marketplaces.
        /// </param>
        /// <param name="ownerUserId">
        /// Only Plugins in this member's personal plugin marketplaces (prefixed `user_`); a removed member's ID is accepted.
        /// </param>
        /// <param name="marketplaceId">
        /// Only Plugins in this plugin marketplace (prefixed `marketplace_`).
        /// </param>
        /// <param name="createdAtGte">
        /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
        /// </param>
        /// <param name="createdAtGt">
        /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
        /// </param>
        /// <param name="createdAtLte">
        /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
        /// </param>
        /// <param name="createdAtLt">
        /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
        /// </param>
        /// <param name="organizationId">
        /// For a `read:org_audit` or `read:compliance_org_data` key created for all of a parent organization's linked organizations: a child organization of that parent to read instead of the organization the key was created in, given as the organization's UUID or its `org_`-prefixed ID. A value that is neither returns a 400; an organization that is not a child of the key's parent, or where the Plugins API is not available, returns a 404. Any other key may pass only its own organization's ID here; another organization returns a 404. A key with no organization of its own must always pass `organization_id`.
        /// </param>
        /// <param name="anthropicBeta">
        /// Optional header to specify the beta version(s) you want to use.
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaPluginList>> BetaListPluginsV1OrganizationsPluginsGetAsResponseAsync(
            int? limit = default,
            string? page = default,
            global::Anthropic.BetaPluginOwnerType? ownerType = default,
            string? ownerUserId = default,
            string? marketplaceId = default,
            global::System.DateTime? createdAtGte = default,
            global::System.DateTime? createdAtGt = default,
            global::System.DateTime? createdAtLte = default,
            global::System.DateTime? createdAtLt = default,
            string? organizationId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListPluginsV1OrganizationsPluginsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaPlugin&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="limit">
        /// Number of items to return per page.<br/>
        /// Defaults to `20`. Ranges from `1` to `100`.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="ownerType">
        /// `organization` for Plugins in the organization's plugin marketplaces, `user` for Plugins in members' personal plugin marketplaces.
        /// </param>
        /// <param name="ownerUserId">
        /// Only Plugins in this member's personal plugin marketplaces (prefixed `user_`); a removed member's ID is accepted.
        /// </param>
        /// <param name="marketplaceId">
        /// Only Plugins in this plugin marketplace (prefixed `marketplace_`).
        /// </param>
        /// <param name="createdAtGte">
        /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
        /// </param>
        /// <param name="createdAtGt">
        /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
        /// </param>
        /// <param name="createdAtLte">
        /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
        /// </param>
        /// <param name="createdAtLt">
        /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
        /// </param>
        /// <param name="organizationId">
        /// For a `read:org_audit` or `read:compliance_org_data` key created for all of a parent organization's linked organizations: a child organization of that parent to read instead of the organization the key was created in, given as the organization's UUID or its `org_`-prefixed ID. A value that is neither returns a 400; an organization that is not a child of the key's parent, or where the Plugins API is not available, returns a 404. Any other key may pass only its own organization's ID here; another organization returns a 404. A key with no organization of its own must always pass `organization_id`.
        /// </param>
        /// <param name="anthropicBeta">
        /// Optional header to specify the beta version(s) you want to use.
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaPlugin> BetaListPluginsV1OrganizationsPluginsGetAutoPagingAsync(
              int? limit = default,
            global::Anthropic.BetaPluginOwnerType? ownerType = default,
            string? ownerUserId = default,
            string? marketplaceId = default,
            global::System.DateTime? createdAtGte = default,
            global::System.DateTime? createdAtGt = default,
            global::System.DateTime? createdAtLte = default,
            global::System.DateTime? createdAtLt = default,
            string? organizationId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}