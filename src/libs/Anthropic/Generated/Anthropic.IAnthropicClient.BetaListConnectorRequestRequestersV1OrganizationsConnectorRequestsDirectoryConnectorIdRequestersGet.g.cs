#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Connector Request Requesters<br/>
        /// List the members who asked for one directory connector, one entry per request, newest<br/>
        /// first.<br/>
        /// A member who asked again after a decision has one entry per request, and only current<br/>
        /// members' requests are listed. The entries that one decision answered share its<br/>
        /// `resolution_id`, so filter by `resolution_ids[]` to list the members one decision<br/>
        /// answered. Returns `404` when no current member of the organization has asked for the<br/>
        /// connector.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:connectors` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="directoryConnectorId"></param>
        /// <param name="status"></param>
        /// <param name="actorIds"></param>
        /// <param name="resolutionIds"></param>
        /// <param name="page"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaConnectorRequestRequesterListResponse> BetaListConnectorRequestRequestersV1OrganizationsConnectorRequestsDirectoryConnectorIdRequestersGetAsync(
            string directoryConnectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::System.Collections.Generic.IList<global::Anthropic.BetaConnectorRequestStatus>? status = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            global::System.Collections.Generic.IList<string>? resolutionIds = default,
            string? page = default,
            int? limit = default,
            string? organizationId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Connector Request Requesters<br/>
        /// List the members who asked for one directory connector, one entry per request, newest<br/>
        /// first.<br/>
        /// A member who asked again after a decision has one entry per request, and only current<br/>
        /// members' requests are listed. The entries that one decision answered share its<br/>
        /// `resolution_id`, so filter by `resolution_ids[]` to list the members one decision<br/>
        /// answered. Returns `404` when no current member of the organization has asked for the<br/>
        /// connector.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:connectors` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the endpoint did not exist. The Connectors API is in beta and is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="directoryConnectorId"></param>
        /// <param name="status"></param>
        /// <param name="actorIds"></param>
        /// <param name="resolutionIds"></param>
        /// <param name="page"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaConnectorRequestRequesterListResponse>> BetaListConnectorRequestRequestersV1OrganizationsConnectorRequestsDirectoryConnectorIdRequestersGetAsResponseAsync(
            string directoryConnectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::System.Collections.Generic.IList<global::Anthropic.BetaConnectorRequestStatus>? status = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            global::System.Collections.Generic.IList<string>? resolutionIds = default,
            string? page = default,
            int? limit = default,
            string? organizationId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListConnectorRequestRequestersV1OrganizationsConnectorRequestsDirectoryConnectorIdRequestersGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaConnectorRequestRequesterSchema&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="directoryConnectorId"></param>
        /// <param name="status"></param>
        /// <param name="actorIds"></param>
        /// <param name="resolutionIds"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaConnectorRequestRequesterSchema> BetaListConnectorRequestRequestersV1OrganizationsConnectorRequestsDirectoryConnectorIdRequestersGetAutoPagingAsync(
            string directoryConnectorId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,             global::System.Collections.Generic.IList<global::Anthropic.BetaConnectorRequestStatus>? status = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            global::System.Collections.Generic.IList<string>? resolutionIds = default,
            int? limit = default,
            string? organizationId = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}