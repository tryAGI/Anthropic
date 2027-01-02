#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get Spend Limit Increase Request<br/>
        /// Retrieve a spend limit increase request.<br/>
        /// While `pending`, the response includes a live `spend_summary` for the<br/>
        /// requester at the request's period.
        /// </summary>
        /// <param name="spendLimitIncreaseRequestId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaSpendLimitIncreaseRequestSchema> BetaGetSpendLimitIncreaseRequestV1OrganizationsSpendLimitIncreaseRequestsSpendLimitIncreaseRequestIdGetAsync(
            string spendLimitIncreaseRequestId,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Spend Limit Increase Request<br/>
        /// Retrieve a spend limit increase request.<br/>
        /// While `pending`, the response includes a live `spend_summary` for the<br/>
        /// requester at the request's period.
        /// </summary>
        /// <param name="spendLimitIncreaseRequestId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaSpendLimitIncreaseRequestSchema>> BetaGetSpendLimitIncreaseRequestV1OrganizationsSpendLimitIncreaseRequestsSpendLimitIncreaseRequestIdGetAsResponseAsync(
            string spendLimitIncreaseRequestId,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}