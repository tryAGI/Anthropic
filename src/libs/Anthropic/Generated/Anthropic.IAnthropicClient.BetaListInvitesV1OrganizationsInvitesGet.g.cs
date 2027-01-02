#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Invites<br/>
        /// List the organization's invites.
        /// </summary>
        /// <param name="beforeId"></param>
        /// <param name="afterId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="statuses"></param>
        /// <param name="email"></param>
        /// <param name="roles"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaListResponseInviteSchema> BetaListInvitesV1OrganizationsInvitesGetAsync(
            string? beforeId = default,
            string? afterId = default,
            int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaListInvitesV1OrganizationsInvitesGetStatuse>? statuses = default,
            string? email = default,
            global::System.Collections.Generic.IList<string>? roles = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Invites<br/>
        /// List the organization's invites.
        /// </summary>
        /// <param name="beforeId"></param>
        /// <param name="afterId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="statuses"></param>
        /// <param name="email"></param>
        /// <param name="roles"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaListResponseInviteSchema>> BetaListInvitesV1OrganizationsInvitesGetAsResponseAsync(
            string? beforeId = default,
            string? afterId = default,
            int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaListInvitesV1OrganizationsInvitesGetStatuse>? statuses = default,
            string? email = default,
            global::System.Collections.Generic.IList<string>? roles = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListInvitesV1OrganizationsInvitesGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaInviteSchema&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="beforeId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="statuses"></param>
        /// <param name="email"></param>
        /// <param name="roles"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="afterId">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaInviteSchema> BetaListInvitesV1OrganizationsInvitesGetAutoPagingAsync(
              string? beforeId = default,
            int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaListInvitesV1OrganizationsInvitesGetStatuse>? statuses = default,
            string? email = default,
            global::System.Collections.Generic.IList<string>? roles = default,
            string? anthropicVersion = default,
            string? afterId = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}