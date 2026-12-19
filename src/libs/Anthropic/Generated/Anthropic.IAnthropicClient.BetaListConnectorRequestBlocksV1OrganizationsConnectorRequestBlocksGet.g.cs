#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Connector Request Blocks<br/>
        /// List the organization's Connector Request Blocks, the most recently set first.<br/>
        /// A Connector Request Block stops the organization's members from asking for one directory<br/>
        /// connector in claude.ai. It is identified by `directory_connector.id` and has no ID of<br/>
        /// its own. A block is set with the Set Connector Request Block endpoint, by denying a<br/>
        /// Connector Request with `block`, or by an owner who declines the connector with a block<br/>
        /// in claude.ai, and it does not expire. It is removed with the Delete Connector Request<br/>
        /// Block endpoint, by approving the connector's Connector Request, or when an owner enables<br/>
        /// the connector in claude.ai. A block can exist for a connector that nobody asked for,<br/>
        /// and is independent of a Connector Request's `status`.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:connectors` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="page">
        /// Opaque cursor from a previous response's `next_page`.
        /// </param>
        /// <param name="limit">
        /// Page size; default 20, max 1000.<br/>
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
        global::System.Threading.Tasks.Task<global::Anthropic.BetaConnectorRequestBlockListResponse> BetaListConnectorRequestBlocksV1OrganizationsConnectorRequestBlocksGetAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            string? page = default,
            int? limit = default,
            string? organizationId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Connector Request Blocks<br/>
        /// List the organization's Connector Request Blocks, the most recently set first.<br/>
        /// A Connector Request Block stops the organization's members from asking for one directory<br/>
        /// connector in claude.ai. It is identified by `directory_connector.id` and has no ID of<br/>
        /// its own. A block is set with the Set Connector Request Block endpoint, by denying a<br/>
        /// Connector Request with `block`, or by an owner who declines the connector with a block<br/>
        /// in claude.ai, and it does not expire. It is removed with the Delete Connector Request<br/>
        /// Block endpoint, by approving the connector's Connector Request, or when an owner enables<br/>
        /// the connector in claude.ai. A block can exist for a connector that nobody asked for,<br/>
        /// and is independent of a Connector Request's `status`.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:connectors` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="page">
        /// Opaque cursor from a previous response's `next_page`.
        /// </param>
        /// <param name="limit">
        /// Page size; default 20, max 1000.<br/>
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
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaConnectorRequestBlockListResponse>> BetaListConnectorRequestBlocksV1OrganizationsConnectorRequestBlocksGetAsResponseAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            string? page = default,
            int? limit = default,
            string? organizationId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListConnectorRequestBlocksV1OrganizationsConnectorRequestBlocksGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaConnectorRequestBlockSchema&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="limit">
        /// Page size; default 20, max 1000.<br/>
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
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaConnectorRequestBlockSchema> BetaListConnectorRequestBlocksV1OrganizationsConnectorRequestBlocksGetAutoPagingAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,             int? limit = default,
            string? organizationId = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}