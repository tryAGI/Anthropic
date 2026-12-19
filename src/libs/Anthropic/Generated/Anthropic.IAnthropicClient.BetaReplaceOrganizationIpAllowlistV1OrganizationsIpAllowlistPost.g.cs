#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Replace IP Allowlist<br/>
        /// Replace the organization's IP allowlist with a new list, in one atomic write. Ranges the request leaves out are removed. This does not turn enforcement on or off.<br/>
        /// Send the `ip_ranges_version` from the read the change is based on. If the list has changed since then and the request would change it, the request returns `409` with the error code `ip_allowlist_version_mismatch`: read the list again, reapply your change to it, and send the new version.<br/>
        /// While the list is enforced, it cannot be empty and must include the address the request comes from. Only that address is checked, so a replace can shut out your other systems. A change normally applies within about 15 minutes and can take longer. Until then, a removed range can still be accepted and an added one refused, so wait before you move traffic to a new range.<br/>
        /// A request cannot grow the list past 1,000 ranges, and a new range can be no broader than `/8` in IPv4 or `/32` in IPv6. One request can add and remove up to 450 ranges in total, so make a larger change over several requests.<br/>
        /// An SDK can retry a request by itself, so an error can follow an attempt that applied. Wait a few seconds and read the list before you retry.<br/>
        /// **Accepted credentials:** in a Claude Enterprise organization, an organization-level Admin API key with the `write:ip_allowlist` scope. In a Claude Console organization, an Admin API key, an OAuth access token with the `org:admin` scope, or a personal key or service account key that isn't scoped to a workspace and whose linked account has the admin role.<br/>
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
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaIpAllowlist> BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,

            global::Anthropic.BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostRequest request,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace IP Allowlist<br/>
        /// Replace the organization's IP allowlist with a new list, in one atomic write. Ranges the request leaves out are removed. This does not turn enforcement on or off.<br/>
        /// Send the `ip_ranges_version` from the read the change is based on. If the list has changed since then and the request would change it, the request returns `409` with the error code `ip_allowlist_version_mismatch`: read the list again, reapply your change to it, and send the new version.<br/>
        /// While the list is enforced, it cannot be empty and must include the address the request comes from. Only that address is checked, so a replace can shut out your other systems. A change normally applies within about 15 minutes and can take longer. Until then, a removed range can still be accepted and an added one refused, so wait before you move traffic to a new range.<br/>
        /// A request cannot grow the list past 1,000 ranges, and a new range can be no broader than `/8` in IPv4 or `/32` in IPv6. One request can add and remove up to 450 ranges in total, so make a larger change over several requests.<br/>
        /// An SDK can retry a request by itself, so an error can follow an attempt that applied. Wait a few seconds and read the list before you retry.<br/>
        /// **Accepted credentials:** in a Claude Enterprise organization, an organization-level Admin API key with the `write:ip_allowlist` scope. In a Claude Console organization, an Admin API key, an OAuth access token with the `org:admin` scope, or a personal key or service account key that isn't scoped to a workspace and whose linked account has the admin role.<br/>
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
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaIpAllowlist>> BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostAsResponseAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,

            global::Anthropic.BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostRequest request,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace IP Allowlist<br/>
        /// Replace the organization's IP allowlist with a new list, in one atomic write. Ranges the request leaves out are removed. This does not turn enforcement on or off.<br/>
        /// Send the `ip_ranges_version` from the read the change is based on. If the list has changed since then and the request would change it, the request returns `409` with the error code `ip_allowlist_version_mismatch`: read the list again, reapply your change to it, and send the new version.<br/>
        /// While the list is enforced, it cannot be empty and must include the address the request comes from. Only that address is checked, so a replace can shut out your other systems. A change normally applies within about 15 minutes and can take longer. Until then, a removed range can still be accepted and an added one refused, so wait before you move traffic to a new range.<br/>
        /// A request cannot grow the list past 1,000 ranges, and a new range can be no broader than `/8` in IPv4 or `/32` in IPv6. One request can add and remove up to 450 ranges in total, so make a larger change over several requests.<br/>
        /// An SDK can retry a request by itself, so an error can follow an attempt that applied. Wait a few seconds and read the list before you retry.<br/>
        /// **Accepted credentials:** in a Claude Enterprise organization, an organization-level Admin API key with the `write:ip_allowlist` scope. In a Claude Console organization, an Admin API key, an OAuth access token with the `org:admin` scope, or a personal key or service account key that isn't scoped to a workspace and whose linked account has the admin role.<br/>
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
        /// <param name="ipRanges">
        /// Every range the list should hold, each an IPv4 or IPv6 range in CIDR notation or a single address. The response returns each range in a normalized form, so `10.0.0.5/24` becomes `10.0.0.0/24`.
        /// </param>
        /// <param name="ipRangesVersion">
        /// The `ip_ranges_version` from the read or replace this change is based on.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaIpAllowlist> BetaReplaceOrganizationIpAllowlistV1OrganizationsIpAllowlistPostAsync(
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            global::System.Collections.Generic.IList<string> ipRanges,
            string ipRangesVersion,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}