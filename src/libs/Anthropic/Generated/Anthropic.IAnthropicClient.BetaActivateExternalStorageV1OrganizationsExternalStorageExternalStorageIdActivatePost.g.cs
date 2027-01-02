#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Activate External Storage<br/>
        /// Verify pending External Storage and make it available. Storage that is<br/>
        /// already available, active or draining comes back unchanged, without any<br/>
        /// check.
        /// </summary>
        /// <param name="externalStorageId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaExternalStorage> BetaActivateExternalStorageV1OrganizationsExternalStorageExternalStorageIdActivatePostAsync(
            string externalStorageId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Activate External Storage<br/>
        /// Verify pending External Storage and make it available. Storage that is<br/>
        /// already available, active or draining comes back unchanged, without any<br/>
        /// check.
        /// </summary>
        /// <param name="externalStorageId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaExternalStorage>> BetaActivateExternalStorageV1OrganizationsExternalStorageExternalStorageIdActivatePostAsResponseAsync(
            string externalStorageId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}