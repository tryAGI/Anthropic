#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Archive Federation Issuer<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// Archive a federation issuer.<br/>
        /// Idempotent; re-archiving returns the issuer with its original<br/>
        /// `archived_at`. Rejected with 400 if any live (non-archived) federation<br/>
        /// rule still references the issuer; archive those rules first (a rule's<br/>
        /// issuer cannot be changed), or recreate them against another issuer.
        /// </summary>
        /// <param name="federationIssuerId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaFederationIssuer> BetaArchiveFederationIssuerV1OrganizationsFederationIssuersFederationIssuerIdArchivePostAsync(
            string federationIssuerId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Archive Federation Issuer<br/>
        /// **Requires an OAuth access token with the `org:admin` scope**, from `ant auth login --scope org:admin` or a workload identity federation rule; Admin API keys are not accepted. See [Manage WIF with the Admin API](/docs/en/manage-claude/wif-admin-api).<br/>
        /// Archive a federation issuer.<br/>
        /// Idempotent; re-archiving returns the issuer with its original<br/>
        /// `archived_at`. Rejected with 400 if any live (non-archived) federation<br/>
        /// rule still references the issuer; archive those rules first (a rule's<br/>
        /// issuer cannot be changed), or recreate them against another issuer.
        /// </summary>
        /// <param name="federationIssuerId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaFederationIssuer>> BetaArchiveFederationIssuerV1OrganizationsFederationIssuersFederationIssuerIdArchivePostAsResponseAsync(
            string federationIssuerId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}