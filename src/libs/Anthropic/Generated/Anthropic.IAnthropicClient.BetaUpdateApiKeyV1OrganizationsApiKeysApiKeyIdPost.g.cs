#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Update API Key
        /// </summary>
        /// <param name="apiKeyId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaApiKey> BetaUpdateApiKeyV1OrganizationsApiKeysApiKeyIdPostAsync(
            string apiKeyId,

            global::Anthropic.BetaApiKeyUpdateParams request,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update API Key
        /// </summary>
        /// <param name="apiKeyId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaApiKey>> BetaUpdateApiKeyV1OrganizationsApiKeysApiKeyIdPostAsResponseAsync(
            string apiKeyId,

            global::Anthropic.BetaApiKeyUpdateParams request,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update API Key
        /// </summary>
        /// <param name="apiKeyId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="name">
        /// Name of the API key.
        /// </param>
        /// <param name="status">
        /// Status of the API key.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaApiKey> BetaUpdateApiKeyV1OrganizationsApiKeysApiKeyIdPostAsync(
            string apiKeyId,
            string? anthropicVersion = default,
            string? name = default,
            global::Anthropic.BetaApiKeyUpdateParamsStatus? status = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}