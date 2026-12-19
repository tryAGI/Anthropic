#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Deny Connector Request<br/>
        /// Deny the organization's Connector Request for one directory connector: every member<br/>
        /// waiting on it is denied, and with `block` the connector is also blocked, so that<br/>
        /// members can no longer ask for it.<br/>
        /// The denial uses this key as `resolved_by` and one new `resolution_id`. Members are not<br/>
        /// emailed, and claude.ai shows them the outcome. The call is also accepted as a retry<br/>
        /// while the Connector Request is `denied`, and then sets the block if `block` is true<br/>
        /// and no block is set yet. While the Connector Request is `approved`, the call returns a `400`<br/>
        /// with error code `connector_request_approved`. Set a Connector Request Block instead if<br/>
        /// members should not be able to ask for the connector again.<br/>
        /// Denying is done in steps that each take effect on their own. A `503` means the call may<br/>
        /// have stopped part of the way: members it denied stay denied, and repeating the call<br/>
        /// finishes it. A `503` with error code `block_not_recorded` means that the members were<br/>
        /// denied but the block was not recorded. Repeat the call to finish.<br/>
        /// **Accepted credentials:** an Admin API key with the `write:connector_requests` scope.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="directoryConnectorId">
        /// ID of the connector's listing in the connector directory (prefixed `mcpd_`), the same ID as `directory_connector.id` on Connector Requests and Connector Request Blocks.
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `ce-connectors-2026-09-16` in this header.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaConnectorRequestSchema> BetaDenyConnectorRequestV1OrganizationsConnectorRequestsDirectoryConnectorIdDenyPostAsync(
            string directoryConnectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,

            global::Anthropic.BetaDenyConnectorRequestV1OrganizationsConnectorRequestsDirectoryConnectorIdDenyPostRequest request,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deny Connector Request<br/>
        /// Deny the organization's Connector Request for one directory connector: every member<br/>
        /// waiting on it is denied, and with `block` the connector is also blocked, so that<br/>
        /// members can no longer ask for it.<br/>
        /// The denial uses this key as `resolved_by` and one new `resolution_id`. Members are not<br/>
        /// emailed, and claude.ai shows them the outcome. The call is also accepted as a retry<br/>
        /// while the Connector Request is `denied`, and then sets the block if `block` is true<br/>
        /// and no block is set yet. While the Connector Request is `approved`, the call returns a `400`<br/>
        /// with error code `connector_request_approved`. Set a Connector Request Block instead if<br/>
        /// members should not be able to ask for the connector again.<br/>
        /// Denying is done in steps that each take effect on their own. A `503` means the call may<br/>
        /// have stopped part of the way: members it denied stay denied, and repeating the call<br/>
        /// finishes it. A `503` with error code `block_not_recorded` means that the members were<br/>
        /// denied but the block was not recorded. Repeat the call to finish.<br/>
        /// **Accepted credentials:** an Admin API key with the `write:connector_requests` scope.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="directoryConnectorId">
        /// ID of the connector's listing in the connector directory (prefixed `mcpd_`), the same ID as `directory_connector.id` on Connector Requests and Connector Request Blocks.
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `ce-connectors-2026-09-16` in this header.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaConnectorRequestSchema>> BetaDenyConnectorRequestV1OrganizationsConnectorRequestsDirectoryConnectorIdDenyPostAsResponseAsync(
            string directoryConnectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,

            global::Anthropic.BetaDenyConnectorRequestV1OrganizationsConnectorRequestsDirectoryConnectorIdDenyPostRequest request,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deny Connector Request<br/>
        /// Deny the organization's Connector Request for one directory connector: every member<br/>
        /// waiting on it is denied, and with `block` the connector is also blocked, so that<br/>
        /// members can no longer ask for it.<br/>
        /// The denial uses this key as `resolved_by` and one new `resolution_id`. Members are not<br/>
        /// emailed, and claude.ai shows them the outcome. The call is also accepted as a retry<br/>
        /// while the Connector Request is `denied`, and then sets the block if `block` is true<br/>
        /// and no block is set yet. While the Connector Request is `approved`, the call returns a `400`<br/>
        /// with error code `connector_request_approved`. Set a Connector Request Block instead if<br/>
        /// members should not be able to ask for the connector again.<br/>
        /// Denying is done in steps that each take effect on their own. A `503` means the call may<br/>
        /// have stopped part of the way: members it denied stay denied, and repeating the call<br/>
        /// finishes it. A `503` with error code `block_not_recorded` means that the members were<br/>
        /// denied but the block was not recorded. Repeat the call to finish.<br/>
        /// **Accepted credentials:** an Admin API key with the `write:connector_requests` scope.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="directoryConnectorId">
        /// ID of the connector's listing in the connector directory (prefixed `mcpd_`), the same ID as `directory_connector.id` on Connector Requests and Connector Request Blocks.
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `ce-connectors-2026-09-16` in this header.
        /// </param>
        /// <param name="block">
        /// Also set a Connector Request Block on the connector, so that members can no longer ask for it. Defaults to `false`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaConnectorRequestSchema> BetaDenyConnectorRequestV1OrganizationsConnectorRequestsDirectoryConnectorIdDenyPostAsync(
            string directoryConnectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            bool? block = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}