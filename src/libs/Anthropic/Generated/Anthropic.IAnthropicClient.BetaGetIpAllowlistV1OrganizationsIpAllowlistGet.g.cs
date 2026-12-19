#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get IP Allowlist<br/>
        /// Retrieve the organization's IP allowlist and whether it is enforced.<br/>
        /// **Accepted credentials:** in a Claude Enterprise organization, an organization-level Admin API key with the `read:ip_allowlist`, `write:ip_allowlist` or `read:org_audit` scope. In a Claude Console organization, an Admin API key, an OAuth access token with the `org:admin` scope, or a personal key or service account key that isn't scoped to a workspace and whose linked account has the admin role.<br/>
        /// While the list is enforced and holds a range, a request from an address outside it returns `403`.<br/>
        /// Every request must include the beta header `anthropic-beta: admin-ip-allowlist-2026-10-22`. A request without it, or from an organization not enabled for this beta, returns `404`. The IP Allowlist API is in beta and is available to Claude Enterprise and Claude Console organizations. It is not available to organizations managed through a cloud provider.
        /// </summary>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `admin-ip-allowlist-2026-10-22` in this header.
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaIpAllowlist> BetaGetIpAllowlistV1OrganizationsIpAllowlistGetAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get IP Allowlist<br/>
        /// Retrieve the organization's IP allowlist and whether it is enforced.<br/>
        /// **Accepted credentials:** in a Claude Enterprise organization, an organization-level Admin API key with the `read:ip_allowlist`, `write:ip_allowlist` or `read:org_audit` scope. In a Claude Console organization, an Admin API key, an OAuth access token with the `org:admin` scope, or a personal key or service account key that isn't scoped to a workspace and whose linked account has the admin role.<br/>
        /// While the list is enforced and holds a range, a request from an address outside it returns `403`.<br/>
        /// Every request must include the beta header `anthropic-beta: admin-ip-allowlist-2026-10-22`. A request without it, or from an organization not enabled for this beta, returns `404`. The IP Allowlist API is in beta and is available to Claude Enterprise and Claude Console organizations. It is not available to organizations managed through a cloud provider.
        /// </summary>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `admin-ip-allowlist-2026-10-22` in this header.
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaIpAllowlist>> BetaGetIpAllowlistV1OrganizationsIpAllowlistGetAsResponseAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}