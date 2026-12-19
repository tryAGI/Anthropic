#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Connectors<br/>
        /// List the organization's Connectors, the most recently added first.<br/>
        /// A Connector is a remote MCP server the organization has added for its members: from<br/>
        /// the connector directory in claude.ai, as a custom connector by URL, by approving a<br/>
        /// Connector Request, or added by Anthropic (see `created_by`). A removed connector is not<br/>
        /// listed. `enabled` is the owner's on/off switch, and `tool_policies` are the most the<br/>
        /// owner lets members allow for each tool, with `*` as the connector-wide default. What<br/>
        /// each RBAC Role grants for a connector is on the List Connector RBAC Roles endpoint.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:connectors` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="installationSource">
        /// Only connectors added this way: `directory` or `custom`.
        /// </param>
        /// <param name="directoryConnectorIds">
        /// Only connectors added from these directory listings (prefixed `mcpd_`); at most 100.
        /// </param>
        /// <param name="enabled">
        /// Only connectors whose `enabled` switch has this value.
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
        /// <param name="page">
        /// Opaque cursor from a previous response's `next_page`.
        /// </param>
        /// <param name="limit">
        /// Page size; default 20, max 100.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="organizationId">
        /// For a `read:compliance_org_data` or `read:org_audit` key created for all of a parent organization's linked organizations: a child organization of that parent to read instead of the organization the key was created in, given as the organization's UUID or its `org_`-prefixed ID. A value that is neither returns a 400; an organization that is not a child of the key's parent, or where the Connectors API is not available, returns a 404. Any other key may pass only its own organization's ID here; another organization returns a 404. A key with no organization of its own must always pass `organization_id`.
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `ce-connectors-2026-09-16` in this header.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaConnectorListResponse> BetaListConnectorsV1OrganizationsConnectorsGetAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::Anthropic.BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource? installationSource = default,
            global::System.Collections.Generic.IList<string>? directoryConnectorIds = default,
            bool? enabled = default,
            global::System.DateTime? createdAtGte = default,
            global::System.DateTime? createdAtGt = default,
            global::System.DateTime? createdAtLte = default,
            global::System.DateTime? createdAtLt = default,
            string? page = default,
            int? limit = default,
            string? organizationId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Connectors<br/>
        /// List the organization's Connectors, the most recently added first.<br/>
        /// A Connector is a remote MCP server the organization has added for its members: from<br/>
        /// the connector directory in claude.ai, as a custom connector by URL, by approving a<br/>
        /// Connector Request, or added by Anthropic (see `created_by`). A removed connector is not<br/>
        /// listed. `enabled` is the owner's on/off switch, and `tool_policies` are the most the<br/>
        /// owner lets members allow for each tool, with `*` as the connector-wide default. What<br/>
        /// each RBAC Role grants for a connector is on the List Connector RBAC Roles endpoint.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:connectors` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="installationSource">
        /// Only connectors added this way: `directory` or `custom`.
        /// </param>
        /// <param name="directoryConnectorIds">
        /// Only connectors added from these directory listings (prefixed `mcpd_`); at most 100.
        /// </param>
        /// <param name="enabled">
        /// Only connectors whose `enabled` switch has this value.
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
        /// <param name="page">
        /// Opaque cursor from a previous response's `next_page`.
        /// </param>
        /// <param name="limit">
        /// Page size; default 20, max 100.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="organizationId">
        /// For a `read:compliance_org_data` or `read:org_audit` key created for all of a parent organization's linked organizations: a child organization of that parent to read instead of the organization the key was created in, given as the organization's UUID or its `org_`-prefixed ID. A value that is neither returns a 400; an organization that is not a child of the key's parent, or where the Connectors API is not available, returns a 404. Any other key may pass only its own organization's ID here; another organization returns a 404. A key with no organization of its own must always pass `organization_id`.
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `ce-connectors-2026-09-16` in this header.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaConnectorListResponse>> BetaListConnectorsV1OrganizationsConnectorsGetAsResponseAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::Anthropic.BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource? installationSource = default,
            global::System.Collections.Generic.IList<string>? directoryConnectorIds = default,
            bool? enabled = default,
            global::System.DateTime? createdAtGte = default,
            global::System.DateTime? createdAtGt = default,
            global::System.DateTime? createdAtLte = default,
            global::System.DateTime? createdAtLt = default,
            string? page = default,
            int? limit = default,
            string? organizationId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListConnectorsV1OrganizationsConnectorsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaConnectorSchema&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="installationSource">
        /// Only connectors added this way: `directory` or `custom`.
        /// </param>
        /// <param name="directoryConnectorIds">
        /// Only connectors added from these directory listings (prefixed `mcpd_`); at most 100.
        /// </param>
        /// <param name="enabled">
        /// Only connectors whose `enabled` switch has this value.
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
        /// <param name="limit">
        /// Page size; default 20, max 100.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="organizationId">
        /// For a `read:compliance_org_data` or `read:org_audit` key created for all of a parent organization's linked organizations: a child organization of that parent to read instead of the organization the key was created in, given as the organization's UUID or its `org_`-prefixed ID. A value that is neither returns a 400; an organization that is not a child of the key's parent, or where the Connectors API is not available, returns a 404. Any other key may pass only its own organization's ID here; another organization returns a 404. A key with no organization of its own must always pass `organization_id`.
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `ce-connectors-2026-09-16` in this header.
        /// </param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaConnectorSchema> BetaListConnectorsV1OrganizationsConnectorsGetAutoPagingAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,             global::Anthropic.BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource? installationSource = default,
            global::System.Collections.Generic.IList<string>? directoryConnectorIds = default,
            bool? enabled = default,
            global::System.DateTime? createdAtGte = default,
            global::System.DateTime? createdAtGt = default,
            global::System.DateTime? createdAtLte = default,
            global::System.DateTime? createdAtLt = default,
            int? limit = default,
            string? organizationId = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}