#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Effective Spend Limits<br/>
        /// List each member's effective spend limit and period-to-date spend.<br/>
        /// Returns one row per (member, period) the member resolves a spend limit<br/>
        /// for, with the `source` scope the spend limit was inherited from.<br/>
        /// Paginates by member, so a member's periods never split across pages.<br/>
        /// Supported for Claude Enterprise organizations only, not for Claude Console<br/>
        /// organizations.
        /// </summary>
        /// <param name="userIds"></param>
        /// <param name="period"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaListEffectiveSpendLimitsResponse> BetaListEffectiveSpendLimitsV1OrganizationsSpendLimitsEffectiveGetAsync(
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaSpendLimitPeriod>? period = default,
            int? limit = default,
            string? page = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Effective Spend Limits<br/>
        /// List each member's effective spend limit and period-to-date spend.<br/>
        /// Returns one row per (member, period) the member resolves a spend limit<br/>
        /// for, with the `source` scope the spend limit was inherited from.<br/>
        /// Paginates by member, so a member's periods never split across pages.<br/>
        /// Supported for Claude Enterprise organizations only, not for Claude Console<br/>
        /// organizations.
        /// </summary>
        /// <param name="userIds"></param>
        /// <param name="period"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaListEffectiveSpendLimitsResponse>> BetaListEffectiveSpendLimitsV1OrganizationsSpendLimitsEffectiveGetAsResponseAsync(
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaSpendLimitPeriod>? period = default,
            int? limit = default,
            string? page = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListEffectiveSpendLimitsV1OrganizationsSpendLimitsEffectiveGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaSpendSummary&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="userIds"></param>
        /// <param name="period"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaSpendSummary> BetaListEffectiveSpendLimitsV1OrganizationsSpendLimitsEffectiveGetAutoPagingAsync(
              global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaSpendLimitPeriod>? period = default,
            int? limit = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}