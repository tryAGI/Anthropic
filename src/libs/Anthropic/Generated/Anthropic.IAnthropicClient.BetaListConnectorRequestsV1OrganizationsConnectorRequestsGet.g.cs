#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Connector Requests<br/>
        /// List the organization's Connector Requests, the most recently requested first.<br/>
        /// A Connector Request gathers the requests that the organization's members make, in<br/>
        /// claude.ai's connector directory, for one connector. There is one per directory connector<br/>
        /// that a current member has asked for, identified by `directory_connector.id`, with no ID<br/>
        /// of its own. Its `status` is `pending` while any member is waiting for a decision, and<br/>
        /// otherwise reports the most recent decision, made through this API or by an owner in<br/>
        /// claude.ai. When a member asks again after a decision, the same Connector Request<br/>
        /// returns to `pending`. Only current members' requests count: when a member leaves,<br/>
        /// their requests stop counting, and a Connector Request with no requester left is no<br/>
        /// longer returned.<br/>
        /// Filters combine, and apply again on every page, so a Connector Request decided while<br/>
        /// you page through `status[]=pending` drops out of later pages, and one asked for again<br/>
        /// while you page can appear twice or be skipped. A recent decision or block change,<br/>
        /// made through this API or in claude.ai, may not show in reads right away.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:connectors` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="status">
        /// Only Connector Requests with these statuses. Omit for all.
        /// </param>
        /// <param name="directoryConnectorIds">
        /// Only the Connector Requests for these directory connectors (prefixed `mcpd_`); at most 100.
        /// </param>
        /// <param name="actorIds">
        /// Only the Connector Requests these members asked for (user IDs, prefixed `user_`); at most 100.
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
        global::System.Threading.Tasks.Task<global::Anthropic.BetaConnectorRequestListResponse> BetaListConnectorRequestsV1OrganizationsConnectorRequestsGetAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::System.Collections.Generic.IList<global::Anthropic.BetaConnectorRequestStatus>? status = default,
            global::System.Collections.Generic.IList<string>? directoryConnectorIds = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            string? page = default,
            int? limit = default,
            string? organizationId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Connector Requests<br/>
        /// List the organization's Connector Requests, the most recently requested first.<br/>
        /// A Connector Request gathers the requests that the organization's members make, in<br/>
        /// claude.ai's connector directory, for one connector. There is one per directory connector<br/>
        /// that a current member has asked for, identified by `directory_connector.id`, with no ID<br/>
        /// of its own. Its `status` is `pending` while any member is waiting for a decision, and<br/>
        /// otherwise reports the most recent decision, made through this API or by an owner in<br/>
        /// claude.ai. When a member asks again after a decision, the same Connector Request<br/>
        /// returns to `pending`. Only current members' requests count: when a member leaves,<br/>
        /// their requests stop counting, and a Connector Request with no requester left is no<br/>
        /// longer returned.<br/>
        /// Filters combine, and apply again on every page, so a Connector Request decided while<br/>
        /// you page through `status[]=pending` drops out of later pages, and one asked for again<br/>
        /// while you page can appear twice or be skipped. A recent decision or block change,<br/>
        /// made through this API or in claude.ai, may not show in reads right away.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:connectors` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="status">
        /// Only Connector Requests with these statuses. Omit for all.
        /// </param>
        /// <param name="directoryConnectorIds">
        /// Only the Connector Requests for these directory connectors (prefixed `mcpd_`); at most 100.
        /// </param>
        /// <param name="actorIds">
        /// Only the Connector Requests these members asked for (user IDs, prefixed `user_`); at most 100.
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
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaConnectorRequestListResponse>> BetaListConnectorRequestsV1OrganizationsConnectorRequestsGetAsResponseAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::System.Collections.Generic.IList<global::Anthropic.BetaConnectorRequestStatus>? status = default,
            global::System.Collections.Generic.IList<string>? directoryConnectorIds = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            string? page = default,
            int? limit = default,
            string? organizationId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListConnectorRequestsV1OrganizationsConnectorRequestsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaConnectorRequestSchema&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="status">
        /// Only Connector Requests with these statuses. Omit for all.
        /// </param>
        /// <param name="directoryConnectorIds">
        /// Only the Connector Requests for these directory connectors (prefixed `mcpd_`); at most 100.
        /// </param>
        /// <param name="actorIds">
        /// Only the Connector Requests these members asked for (user IDs, prefixed `user_`); at most 100.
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
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaConnectorRequestSchema> BetaListConnectorRequestsV1OrganizationsConnectorRequestsGetAutoPagingAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,             global::System.Collections.Generic.IList<global::Anthropic.BetaConnectorRequestStatus>? status = default,
            global::System.Collections.Generic.IList<string>? directoryConnectorIds = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            int? limit = default,
            string? organizationId = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}