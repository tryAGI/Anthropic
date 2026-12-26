#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get Service Account Workspace Member<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// Retrieve a service account's membership in a workspace.<br/>
        /// Returns the membership record, including the service account's<br/>
        /// `workspace_role` in this workspace. Archived workspaces return 400. For<br/>
        /// the default workspace, returns the implicit (`implicit: true`)<br/>
        /// membership when no explicit membership exists; an explicitly added<br/>
        /// membership is returned with its assigned role. An archived service<br/>
        /// account returns 404.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaServiceAccountWorkspaceMember> BetaGetServiceAccountWorkspaceMemberV1OrganizationsWorkspacesWorkspaceIdServiceAccountsServiceAccountIdGetAsync(
            string workspaceId,
            string serviceAccountId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Service Account Workspace Member<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// Retrieve a service account's membership in a workspace.<br/>
        /// Returns the membership record, including the service account's<br/>
        /// `workspace_role` in this workspace. Archived workspaces return 400. For<br/>
        /// the default workspace, returns the implicit (`implicit: true`)<br/>
        /// membership when no explicit membership exists; an explicitly added<br/>
        /// membership is returned with its assigned role. An archived service<br/>
        /// account returns 404.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaServiceAccountWorkspaceMember>> BetaGetServiceAccountWorkspaceMemberV1OrganizationsWorkspacesWorkspaceIdServiceAccountsServiceAccountIdGetAsResponseAsync(
            string workspaceId,
            string serviceAccountId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}