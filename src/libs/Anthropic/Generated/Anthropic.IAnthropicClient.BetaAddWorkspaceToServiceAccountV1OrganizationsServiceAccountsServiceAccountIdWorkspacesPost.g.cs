#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Add Workspace To Service Account<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// Add a service account to a workspace with the given `workspace_role`.<br/>
        /// Mirror of `POST /workspaces/{workspace_id}/service_accounts`, addressed<br/>
        /// from the service-account side; both create the same membership. If the<br/>
        /// service account is already an explicit member of the workspace, its<br/>
        /// `workspace_role` is replaced with the value supplied here. Archived<br/>
        /// workspaces return 400. Archived service accounts cannot be added and are<br/>
        /// rejected.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaServiceAccountWorkspaceMember> BetaAddWorkspaceToServiceAccountV1OrganizationsServiceAccountsServiceAccountIdWorkspacesPostAsync(
            string serviceAccountId,

            global::Anthropic.BetaServiceAccountWorkspaceMemberCreateFromSAParams request,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Workspace To Service Account<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// Add a service account to a workspace with the given `workspace_role`.<br/>
        /// Mirror of `POST /workspaces/{workspace_id}/service_accounts`, addressed<br/>
        /// from the service-account side; both create the same membership. If the<br/>
        /// service account is already an explicit member of the workspace, its<br/>
        /// `workspace_role` is replaced with the value supplied here. Archived<br/>
        /// workspaces return 400. Archived service accounts cannot be added and are<br/>
        /// rejected.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaServiceAccountWorkspaceMember>> BetaAddWorkspaceToServiceAccountV1OrganizationsServiceAccountsServiceAccountIdWorkspacesPostAsResponseAsync(
            string serviceAccountId,

            global::Anthropic.BetaServiceAccountWorkspaceMemberCreateFromSAParams request,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Workspace To Service Account<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// Add a service account to a workspace with the given `workspace_role`.<br/>
        /// Mirror of `POST /workspaces/{workspace_id}/service_accounts`, addressed<br/>
        /// from the service-account side; both create the same membership. If the<br/>
        /// service account is already an explicit member of the workspace, its<br/>
        /// `workspace_role` is replaced with the value supplied here. Archived<br/>
        /// workspaces return 400. Archived service accounts cannot be added and are<br/>
        /// rejected.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="workspaceId">
        /// Tagged workspace ID to add the service account to.
        /// </param>
        /// <param name="workspaceRole">
        /// Role to assign to the service account in this workspace.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaServiceAccountWorkspaceMember> BetaAddWorkspaceToServiceAccountV1OrganizationsServiceAccountsServiceAccountIdWorkspacesPostAsync(
            string serviceAccountId,
            string workspaceId,
            global::Anthropic.BetaNoBillingWorkspaceRoleSchema workspaceRole,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}