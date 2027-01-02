#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Project Tag Keys<br/>
        /// List the organization's tag keys, newest first.<br/>
        /// **Accepted credentials:** an organization-level Admin API key with the `read:project_tags` scope.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-project-tags-2026-10-09`. The SDKs and the `ant` CLI send it for you. A request without it, or from an organization that doesn't have access to project tags, returns `404`. The Admin API for project tags is in beta for eligible Claude Enterprise organizations. See [Before you begin](/docs/en/manage-claude/project-tags#before-you-begin).
        /// </summary>
        /// <param name="includeArchived">
        /// Default Value: false
        /// </param>
        /// <param name="page"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaProjectTagKeyListResponse> BetaListProjectTagKeysV1OrganizationsAppsProjectTagKeysGetAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            bool? includeArchived = default,
            string? page = default,
            int? limit = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Project Tag Keys<br/>
        /// List the organization's tag keys, newest first.<br/>
        /// **Accepted credentials:** an organization-level Admin API key with the `read:project_tags` scope.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-project-tags-2026-10-09`. The SDKs and the `ant` CLI send it for you. A request without it, or from an organization that doesn't have access to project tags, returns `404`. The Admin API for project tags is in beta for eligible Claude Enterprise organizations. See [Before you begin](/docs/en/manage-claude/project-tags#before-you-begin).
        /// </summary>
        /// <param name="includeArchived">
        /// Default Value: false
        /// </param>
        /// <param name="page"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaProjectTagKeyListResponse>> BetaListProjectTagKeysV1OrganizationsAppsProjectTagKeysGetAsResponseAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            bool? includeArchived = default,
            string? page = default,
            int? limit = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListProjectTagKeysV1OrganizationsAppsProjectTagKeysGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaProjectTagKeySchema&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="includeArchived">
        /// Default Value: false
        /// </param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaProjectTagKeySchema> BetaListProjectTagKeysV1OrganizationsAppsProjectTagKeysGetAutoPagingAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,             bool? includeArchived = default,
            int? limit = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}