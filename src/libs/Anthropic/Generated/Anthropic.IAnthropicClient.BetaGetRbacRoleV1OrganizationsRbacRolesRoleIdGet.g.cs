#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get RBAC Role<br/>
        /// Retrieve an RBAC Role by ID.<br/>
        /// The RBAC Roles API is available to Claude Enterprise organizations only.
        /// </summary>
        /// <param name="rbacRoleId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaRbacRole> BetaGetRbacRoleV1OrganizationsRbacRolesRoleIdGetAsync(
            string rbacRoleId,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get RBAC Role<br/>
        /// Retrieve an RBAC Role by ID.<br/>
        /// The RBAC Roles API is available to Claude Enterprise organizations only.
        /// </summary>
        /// <param name="rbacRoleId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaRbacRole>> BetaGetRbacRoleV1OrganizationsRbacRolesRoleIdGetAsResponseAsync(
            string rbacRoleId,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}