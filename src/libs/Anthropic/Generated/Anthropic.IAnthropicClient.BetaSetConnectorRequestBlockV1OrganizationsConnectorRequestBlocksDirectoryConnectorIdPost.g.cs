#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Set Connector Request Block<br/>
        /// Block one directory connector for the organization, whether or not any member asked<br/>
        /// for it.<br/>
        /// Members can no longer ask for the connector, and every member waiting on it is denied,<br/>
        /// as the Deny Connector Request endpoint does. The block is set whatever the Connector<br/>
        /// Request's `status`. A block that is already present is left as it is and returned. Only<br/>
        /// a connector that the connector directory lists and shows to the organization can be<br/>
        /// blocked with this endpoint, and any other returns `404`. To block one that it no longer<br/>
        /// shows, deny its Connector Request with `block`. A block on a connector that the<br/>
        /// organization has enabled takes effect once the connector is removed.<br/>
        /// Setting a block is done in steps that each take effect on their own. A `503` means the<br/>
        /// call may have stopped part of the way: members it denied stay denied, no block was<br/>
        /// recorded, and repeating the call finishes it. A `503` with error code<br/>
        /// `block_not_recorded` means that every waiting member was denied but the block was not<br/>
        /// recorded. Repeat the call to finish. If the directory has stopped showing the<br/>
        /// connector meanwhile, the repeat returns `404`, and denying its Connector Request with<br/>
        /// `block` sets the block instead.<br/>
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
        global::System.Threading.Tasks.Task<global::Anthropic.BetaConnectorRequestBlockSchema> BetaSetConnectorRequestBlockV1OrganizationsConnectorRequestBlocksDirectoryConnectorIdPostAsync(
            string directoryConnectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Connector Request Block<br/>
        /// Block one directory connector for the organization, whether or not any member asked<br/>
        /// for it.<br/>
        /// Members can no longer ask for the connector, and every member waiting on it is denied,<br/>
        /// as the Deny Connector Request endpoint does. The block is set whatever the Connector<br/>
        /// Request's `status`. A block that is already present is left as it is and returned. Only<br/>
        /// a connector that the connector directory lists and shows to the organization can be<br/>
        /// blocked with this endpoint, and any other returns `404`. To block one that it no longer<br/>
        /// shows, deny its Connector Request with `block`. A block on a connector that the<br/>
        /// organization has enabled takes effect once the connector is removed.<br/>
        /// Setting a block is done in steps that each take effect on their own. A `503` means the<br/>
        /// call may have stopped part of the way: members it denied stay denied, no block was<br/>
        /// recorded, and repeating the call finishes it. A `503` with error code<br/>
        /// `block_not_recorded` means that every waiting member was denied but the block was not<br/>
        /// recorded. Repeat the call to finish. If the directory has stopped showing the<br/>
        /// connector meanwhile, the repeat returns `404`, and denying its Connector Request with<br/>
        /// `block` sets the block instead.<br/>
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
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaConnectorRequestBlockSchema>> BetaSetConnectorRequestBlockV1OrganizationsConnectorRequestBlocksDirectoryConnectorIdPostAsResponseAsync(
            string directoryConnectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}