#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Files
        /// </summary>
        /// <param name="page"></param>
        /// <param name="ids"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="scopeId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaFileListResponse> BetaListFilesV1FilesGetAsync(
            string? page = default,
            global::System.Collections.Generic.IList<string>? ids = default,
            int? limit = default,
            string? scopeId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            string? anthropicWorkspaceId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Files
        /// </summary>
        /// <param name="page"></param>
        /// <param name="ids"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="scopeId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaFileListResponse>> BetaListFilesV1FilesGetAsResponseAsync(
            string? page = default,
            global::System.Collections.Generic.IList<string>? ids = default,
            int? limit = default,
            string? scopeId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            string? anthropicWorkspaceId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListFilesV1FilesGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaFileMetadataSchema&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="scopeId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaFileMetadataSchema> BetaListFilesV1FilesGetAutoPagingAsync(
              global::System.Collections.Generic.IList<string>? ids = default,
            int? limit = default,
            string? scopeId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            string? anthropicWorkspaceId = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}