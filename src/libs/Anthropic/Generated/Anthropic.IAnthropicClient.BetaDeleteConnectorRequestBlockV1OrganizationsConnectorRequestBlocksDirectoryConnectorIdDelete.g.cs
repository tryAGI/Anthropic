#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Delete Connector Request Block<br/>
        /// Remove the organization's Connector Request Block for one directory connector, so that<br/>
        /// members can ask for the connector again.<br/>
        /// Nothing else changes: members waiting on the connector keep waiting, and the connector<br/>
        /// is not enabled. Returns `404` when the connector is not blocked, including when its<br/>
        /// block was already removed.<br/>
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
        global::System.Threading.Tasks.Task<global::Anthropic.BetaConnectorRequestBlockDeletedResponse> BetaDeleteConnectorRequestBlockV1OrganizationsConnectorRequestBlocksDirectoryConnectorIdDeleteAsync(
            string directoryConnectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Connector Request Block<br/>
        /// Remove the organization's Connector Request Block for one directory connector, so that<br/>
        /// members can ask for the connector again.<br/>
        /// Nothing else changes: members waiting on the connector keep waiting, and the connector<br/>
        /// is not enabled. Returns `404` when the connector is not blocked, including when its<br/>
        /// block was already removed.<br/>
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
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaConnectorRequestBlockDeletedResponse>> BetaDeleteConnectorRequestBlockV1OrganizationsConnectorRequestBlocksDirectoryConnectorIdDeleteAsResponseAsync(
            string directoryConnectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}