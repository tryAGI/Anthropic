#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Remove Workspace From Service Account<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// Remove a service account from a workspace.<br/>
        /// Mirror of `DELETE /workspaces/{workspace_id}/service_accounts/{service_account_id}`,<br/>
        /// addressed from the service-account side. Removal is idempotent (returns<br/>
        /// 200 even if the membership was already removed). A DELETE against the<br/>
        /// implicit default-workspace membership returns 200 but is a no-op and the<br/>
        /// membership persists; deleting an explicit default-workspace row reverts<br/>
        /// to the implicit `workspace_user` membership. Archived workspaces return<br/>
        /// 400.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaServiceAccountWorkspaceMemberDeleteResponse> BetaRemoveWorkspaceFromServiceAccountV1OrganizationsServiceAccountsServiceAccountIdWorkspacesWorkspaceIdDeleteAsync(
            string workspaceId,
            string serviceAccountId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove Workspace From Service Account<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// Remove a service account from a workspace.<br/>
        /// Mirror of `DELETE /workspaces/{workspace_id}/service_accounts/{service_account_id}`,<br/>
        /// addressed from the service-account side. Removal is idempotent (returns<br/>
        /// 200 even if the membership was already removed). A DELETE against the<br/>
        /// implicit default-workspace membership returns 200 but is a no-op and the<br/>
        /// membership persists; deleting an explicit default-workspace row reverts<br/>
        /// to the implicit `workspace_user` membership. Archived workspaces return<br/>
        /// 400.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaServiceAccountWorkspaceMemberDeleteResponse>> BetaRemoveWorkspaceFromServiceAccountV1OrganizationsServiceAccountsServiceAccountIdWorkspacesWorkspaceIdDeleteAsResponseAsync(
            string workspaceId,
            string serviceAccountId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}