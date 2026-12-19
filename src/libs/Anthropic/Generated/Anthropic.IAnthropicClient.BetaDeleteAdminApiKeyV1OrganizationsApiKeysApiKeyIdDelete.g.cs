#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Delete Admin API Key<br/>
        /// Only an Admin API key can be deleted. Archive any other API key instead.<br/>
        /// Requires an API key that acts as a user or service account.
        /// </summary>
        /// <param name="apiKeyId">
        /// ID of the API key.
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaDeletedApiKey> BetaDeleteAdminApiKeyV1OrganizationsApiKeysApiKeyIdDeleteAsync(
            string apiKeyId,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Admin API Key<br/>
        /// Only an Admin API key can be deleted. Archive any other API key instead.<br/>
        /// Requires an API key that acts as a user or service account.
        /// </summary>
        /// <param name="apiKeyId">
        /// ID of the API key.
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaDeletedApiKey>> BetaDeleteAdminApiKeyV1OrganizationsApiKeysApiKeyIdDeleteAsResponseAsync(
            string apiKeyId,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}