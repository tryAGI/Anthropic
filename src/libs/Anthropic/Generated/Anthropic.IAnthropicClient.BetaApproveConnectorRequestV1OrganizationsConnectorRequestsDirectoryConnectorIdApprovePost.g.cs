#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Approve Connector Request<br/>
        /// Approve the organization's Connector Request for one directory connector: enable the<br/>
        /// connector for the organization and approve every member waiting on it.<br/>
        /// The connector is enabled exactly as when an owner enables it in claude.ai with no<br/>
        /// options: under the listing's name and URL, without managed sign-in, and with no RBAC<br/>
        /// Role assignment, so members whose role grants all connectors can use it at once. Every<br/>
        /// waiting member is approved, with this key as `resolved_by` and one new `resolution_id`,<br/>
        /// any Connector Request Block on the connector is removed, and the returned Connector<br/>
        /// Request's `connector_id` is the enabled Connector's ID. If the organization already has<br/>
        /// a Connector for the listing, nothing is created and the members are approved against it.<br/>
        /// The call is accepted while the Connector Request is `pending` or `approved`. While it is<br/>
        /// `approved` and the organization still has the Connector, the call enables nothing and<br/>
        /// only removes any block. While it is `denied`, the call returns a `400` with error code<br/>
        /// `connector_request_denied`, because enabling a connector with nobody waiting would<br/>
        /// leave the status `denied`. Enable the connector in claude.ai's settings instead, or<br/>
        /// remove any Connector Request Block and approve after a member asks again.<br/>
        /// Some connectors cannot be enabled through this API while the organization has no<br/>
        /// Connector for the listing, and return a `400`: one that needs input at enable time that<br/>
        /// only claude.ai's settings can take (`connector_requires_setup`, whose `details.setup`<br/>
        /// says which input), one the organization enabled earlier and has since removed<br/>
        /// (`connector_previously_removed`), any connector while the organization must accept<br/>
        /// legal terms each time it enables one (`legal_attestation_required`), and one that<br/>
        /// cannot be enabled in claude.ai either (`connector_unavailable`). In the first three<br/>
        /// cases an owner can enable the connector in claude.ai, which approves this request; in<br/>
        /// the last, deny the request so that the members waiting on it are answered. Approvals<br/>
        /// that enable a connector are also rate limited for each organization, beyond the Admin<br/>
        /// API's request limits, and a `429` means nothing changed.<br/>
        /// Approving is done in steps that each take effect on their own. A `503` means the call<br/>
        /// may have stopped part of the way: a Connector it enabled stays enabled, members it<br/>
        /// approved stay approved, and repeating the call finishes it. A `503` with error code<br/>
        /// `block_not_removed` means that everything but removing the block was done. Repeat the<br/>
        /// call, or delete the Connector Request Block, to finish.<br/>
        /// **Accepted credentials:** an Admin API key with the `write:connector_requests` scope.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="directoryConnectorId">
        /// ID of the connector's listing in the connector directory (prefixed `mcpd_`), the same ID as `directory_connector.id` on Connector Requests and Connector Request Blocks.
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `ce-connectors-2026-09-16` in this header.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaConnectorRequestSchema> BetaApproveConnectorRequestV1OrganizationsConnectorRequestsDirectoryConnectorIdApprovePostAsync(
            string directoryConnectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Approve Connector Request<br/>
        /// Approve the organization's Connector Request for one directory connector: enable the<br/>
        /// connector for the organization and approve every member waiting on it.<br/>
        /// The connector is enabled exactly as when an owner enables it in claude.ai with no<br/>
        /// options: under the listing's name and URL, without managed sign-in, and with no RBAC<br/>
        /// Role assignment, so members whose role grants all connectors can use it at once. Every<br/>
        /// waiting member is approved, with this key as `resolved_by` and one new `resolution_id`,<br/>
        /// any Connector Request Block on the connector is removed, and the returned Connector<br/>
        /// Request's `connector_id` is the enabled Connector's ID. If the organization already has<br/>
        /// a Connector for the listing, nothing is created and the members are approved against it.<br/>
        /// The call is accepted while the Connector Request is `pending` or `approved`. While it is<br/>
        /// `approved` and the organization still has the Connector, the call enables nothing and<br/>
        /// only removes any block. While it is `denied`, the call returns a `400` with error code<br/>
        /// `connector_request_denied`, because enabling a connector with nobody waiting would<br/>
        /// leave the status `denied`. Enable the connector in claude.ai's settings instead, or<br/>
        /// remove any Connector Request Block and approve after a member asks again.<br/>
        /// Some connectors cannot be enabled through this API while the organization has no<br/>
        /// Connector for the listing, and return a `400`: one that needs input at enable time that<br/>
        /// only claude.ai's settings can take (`connector_requires_setup`, whose `details.setup`<br/>
        /// says which input), one the organization enabled earlier and has since removed<br/>
        /// (`connector_previously_removed`), any connector while the organization must accept<br/>
        /// legal terms each time it enables one (`legal_attestation_required`), and one that<br/>
        /// cannot be enabled in claude.ai either (`connector_unavailable`). In the first three<br/>
        /// cases an owner can enable the connector in claude.ai, which approves this request; in<br/>
        /// the last, deny the request so that the members waiting on it are answered. Approvals<br/>
        /// that enable a connector are also rate limited for each organization, beyond the Admin<br/>
        /// API's request limits, and a `429` means nothing changed.<br/>
        /// Approving is done in steps that each take effect on their own. A `503` means the call<br/>
        /// may have stopped part of the way: a Connector it enabled stays enabled, members it<br/>
        /// approved stay approved, and repeating the call finishes it. A `503` with error code<br/>
        /// `block_not_removed` means that everything but removing the block was done. Repeat the<br/>
        /// call, or delete the Connector Request Block, to finish.<br/>
        /// **Accepted credentials:** an Admin API key with the `write:connector_requests` scope.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="directoryConnectorId">
        /// ID of the connector's listing in the connector directory (prefixed `mcpd_`), the same ID as `directory_connector.id` on Connector Requests and Connector Request Blocks.
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `ce-connectors-2026-09-16` in this header.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaConnectorRequestSchema>> BetaApproveConnectorRequestV1OrganizationsConnectorRequestsDirectoryConnectorIdApprovePostAsResponseAsync(
            string directoryConnectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}