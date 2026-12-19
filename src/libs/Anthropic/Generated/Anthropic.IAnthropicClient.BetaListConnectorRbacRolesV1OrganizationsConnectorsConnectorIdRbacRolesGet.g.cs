#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Connector RBAC Roles<br/>
        /// List what each of the organization's RBAC Roles grants for one Connector.<br/>
        /// There is one entry per RBAC Role the organization has, whether or not the role grants<br/>
        /// the connector, in the order the List RBAC Roles endpoint returns the roles. RBAC Roles<br/>
        /// limit only members whose organization role is `managed`. Such a member may use the<br/>
        /// connector when any RBAC Role they hold grants it, and the Connector's `enabled` switch<br/>
        /// and `tool_policies` still apply. An organization with no RBAC Roles gets an empty<br/>
        /// list. Read a role's `display_name` with the Get RBAC Role endpoint, which needs its<br/>
        /// own scopes.<br/>
        /// An entry's `permission` is `unknown` when this endpoint did not determine that role's<br/>
        /// access, because the role holds more permissions than this endpoint reads or was no<br/>
        /// longer found when its permissions were read. Do not read `unknown` as `blocked`. Read<br/>
        /// the page again, and if the value persists, list that role's permissions with the List<br/>
        /// RBAC Role Permissions endpoint, which needs one of its own scopes, such as<br/>
        /// `read:org_audit`.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:connectors` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="connectorId">
        /// ID of the Connector (prefixed `mcpsrv_`).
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
        global::System.Threading.Tasks.Task<global::Anthropic.BetaConnectorRbacRoleListResponse> BetaListConnectorRbacRolesV1OrganizationsConnectorsConnectorIdRbacRolesGetAsync(
            string connectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            string? page = default,
            int? limit = default,
            string? organizationId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Connector RBAC Roles<br/>
        /// List what each of the organization's RBAC Roles grants for one Connector.<br/>
        /// There is one entry per RBAC Role the organization has, whether or not the role grants<br/>
        /// the connector, in the order the List RBAC Roles endpoint returns the roles. RBAC Roles<br/>
        /// limit only members whose organization role is `managed`. Such a member may use the<br/>
        /// connector when any RBAC Role they hold grants it, and the Connector's `enabled` switch<br/>
        /// and `tool_policies` still apply. An organization with no RBAC Roles gets an empty<br/>
        /// list. Read a role's `display_name` with the Get RBAC Role endpoint, which needs its<br/>
        /// own scopes.<br/>
        /// An entry's `permission` is `unknown` when this endpoint did not determine that role's<br/>
        /// access, because the role holds more permissions than this endpoint reads or was no<br/>
        /// longer found when its permissions were read. Do not read `unknown` as `blocked`. Read<br/>
        /// the page again, and if the value persists, list that role's permissions with the List<br/>
        /// RBAC Role Permissions endpoint, which needs one of its own scopes, such as<br/>
        /// `read:org_audit`.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:connectors` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="connectorId">
        /// ID of the Connector (prefixed `mcpsrv_`).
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
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaConnectorRbacRoleListResponse>> BetaListConnectorRbacRolesV1OrganizationsConnectorsConnectorIdRbacRolesGetAsResponseAsync(
            string connectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            string? page = default,
            int? limit = default,
            string? organizationId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListConnectorRbacRolesV1OrganizationsConnectorsConnectorIdRbacRolesGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaConnectorRbacRoleSchema&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="connectorId">
        /// ID of the Connector (prefixed `mcpsrv_`).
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
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaConnectorRbacRoleSchema> BetaListConnectorRbacRolesV1OrganizationsConnectorsConnectorIdRbacRolesGetAutoPagingAsync(
            string connectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,             int? limit = default,
            string? organizationId = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}