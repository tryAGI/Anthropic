#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List API Keys
        /// </summary>
        /// <param name="beforeId"></param>
        /// <param name="afterId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="status"></param>
        /// <param name="workspaceId"></param>
        /// <param name="createdByUserId"></param>
        /// <param name="keyTypes"></param>
        /// <param name="principalIds"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.ListResponseApiKey> ListApiKeysV1OrganizationsApiKeysGetAsync(
            string? beforeId = default,
            string? afterId = default,
            int? limit = default,
            global::Anthropic.ListApiKeysV1OrganizationsApiKeysGetStatus? status = default,
            string? workspaceId = default,
            string? createdByUserId = default,
            global::System.Collections.Generic.IList<global::Anthropic.ApiKeyType>? keyTypes = default,
            global::System.Collections.Generic.IList<string>? principalIds = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List API Keys
        /// </summary>
        /// <param name="beforeId"></param>
        /// <param name="afterId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="status"></param>
        /// <param name="workspaceId"></param>
        /// <param name="createdByUserId"></param>
        /// <param name="keyTypes"></param>
        /// <param name="principalIds"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.ListResponseApiKey>> ListApiKeysV1OrganizationsApiKeysGetAsResponseAsync(
            string? beforeId = default,
            string? afterId = default,
            int? limit = default,
            global::Anthropic.ListApiKeysV1OrganizationsApiKeysGetStatus? status = default,
            string? workspaceId = default,
            string? createdByUserId = default,
            global::System.Collections.Generic.IList<global::Anthropic.ApiKeyType>? keyTypes = default,
            global::System.Collections.Generic.IList<string>? principalIds = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps ListApiKeysV1OrganizationsApiKeysGetAsync as an IAsyncEnumerable&lt;global::Anthropic.ApiKey&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="beforeId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="status"></param>
        /// <param name="workspaceId"></param>
        /// <param name="createdByUserId"></param>
        /// <param name="keyTypes"></param>
        /// <param name="principalIds"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="afterId">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.ApiKey> ListApiKeysV1OrganizationsApiKeysGetAutoPagingAsync(
              string? beforeId = default,
            int? limit = default,
            global::Anthropic.ListApiKeysV1OrganizationsApiKeysGetStatus? status = default,
            string? workspaceId = default,
            string? createdByUserId = default,
            global::System.Collections.Generic.IList<global::Anthropic.ApiKeyType>? keyTypes = default,
            global::System.Collections.Generic.IList<string>? principalIds = default,
            string? anthropicVersion = default,
            string? afterId = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}