#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Service Account Workspace Members<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// List the service accounts that are members of a workspace.<br/>
        /// Each entry includes the service account's `workspace_role`. Use `limit`<br/>
        /// and the `next_page` cursor to paginate. Archived workspaces return 400;<br/>
        /// use `GET /service_accounts/{id}/workspaces` to audit memberships of an<br/>
        /// archived workspace. The implicit default-workspace membership is not<br/>
        /// included in this list. Memberships of archived service accounts are<br/>
        /// omitted from the results.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaServiceAccountWorkspaceMemberListResponse> BetaListServiceAccountWorkspaceMembersV1OrganizationsWorkspacesWorkspaceIdServiceAccountsGetAsync(
            string workspaceId,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Service Account Workspace Members<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// List the service accounts that are members of a workspace.<br/>
        /// Each entry includes the service account's `workspace_role`. Use `limit`<br/>
        /// and the `next_page` cursor to paginate. Archived workspaces return 400;<br/>
        /// use `GET /service_accounts/{id}/workspaces` to audit memberships of an<br/>
        /// archived workspace. The implicit default-workspace membership is not<br/>
        /// included in this list. Memberships of archived service accounts are<br/>
        /// omitted from the results.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaServiceAccountWorkspaceMemberListResponse>> BetaListServiceAccountWorkspaceMembersV1OrganizationsWorkspacesWorkspaceIdServiceAccountsGetAsResponseAsync(
            string workspaceId,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListServiceAccountWorkspaceMembersV1OrganizationsWorkspacesWorkspaceIdServiceAccountsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaServiceAccountWorkspaceMember&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaServiceAccountWorkspaceMember> BetaListServiceAccountWorkspaceMembersV1OrganizationsWorkspacesWorkspaceIdServiceAccountsGetAutoPagingAsync(
            string workspaceId,             int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}