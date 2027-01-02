#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Delete External Key<br/>
        /// Delete an external key config.<br/>
        /// The request is rejected if any workspace still references this config.
        /// </summary>
        /// <param name="externalKeyId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaDeleteExternalKeyResponse> BetaDeleteExternalKeyV1OrganizationsExternalKeysExternalKeyIdDeleteAsync(
            string externalKeyId,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete External Key<br/>
        /// Delete an external key config.<br/>
        /// The request is rejected if any workspace still references this config.
        /// </summary>
        /// <param name="externalKeyId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaDeleteExternalKeyResponse>> BetaDeleteExternalKeyV1OrganizationsExternalKeysExternalKeyIdDeleteAsResponseAsync(
            string externalKeyId,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}