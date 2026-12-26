#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Delete External Storage<br/>
        /// Delete External Storage. Storage that is pending configuration, available, or active<br/>
        /// but never attached is deleted at once, unless an Enterprise Frontier Safeguards workspace<br/>
        /// policy lists it. Other storage gets a 400 that says what to do next. On `draining`<br/>
        /// storage that 400 can mean this delete started a removal that can't be undone. To check,<br/>
        /// get the storage: if `status.removal_started` is true, delete it again later to finish.
        /// </summary>
        /// <param name="externalStorageId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaExternalStorageDeletedResponse> BetaDeleteExternalStorageV1OrganizationsExternalStorageExternalStorageIdDeleteAsync(
            string externalStorageId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete External Storage<br/>
        /// Delete External Storage. Storage that is pending configuration, available, or active<br/>
        /// but never attached is deleted at once, unless an Enterprise Frontier Safeguards workspace<br/>
        /// policy lists it. Other storage gets a 400 that says what to do next. On `draining`<br/>
        /// storage that 400 can mean this delete started a removal that can't be undone. To check,<br/>
        /// get the storage: if `status.removal_started` is true, delete it again later to finish.
        /// </summary>
        /// <param name="externalStorageId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaExternalStorageDeletedResponse>> BetaDeleteExternalStorageV1OrganizationsExternalStorageExternalStorageIdDeleteAsResponseAsync(
            string externalStorageId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}