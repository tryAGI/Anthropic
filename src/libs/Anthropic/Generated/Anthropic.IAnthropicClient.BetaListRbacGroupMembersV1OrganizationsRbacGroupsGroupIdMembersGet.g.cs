#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List RBAC Group Members<br/>
        /// List members of an RBAC Group.<br/>
        /// The RBAC Groups API is available to Claude Enterprise organizations only.
        /// </summary>
        /// <param name="rbacGroupId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaRbacGroupMemberList> BetaListRbacGroupMembersV1OrganizationsRbacGroupsGroupIdMembersGetAsync(
            string rbacGroupId,
            int? limit = default,
            string? page = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List RBAC Group Members<br/>
        /// List members of an RBAC Group.<br/>
        /// The RBAC Groups API is available to Claude Enterprise organizations only.
        /// </summary>
        /// <param name="rbacGroupId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaRbacGroupMemberList>> BetaListRbacGroupMembersV1OrganizationsRbacGroupsGroupIdMembersGetAsResponseAsync(
            string rbacGroupId,
            int? limit = default,
            string? page = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListRbacGroupMembersV1OrganizationsRbacGroupsGroupIdMembersGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaRbacGroupMember&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="rbacGroupId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaRbacGroupMember> BetaListRbacGroupMembersV1OrganizationsRbacGroupsGroupIdMembersGetAutoPagingAsync(
            string rbacGroupId,             int? limit = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}