#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Create Bundle Credential<br/>
        /// Add a credential to a Bundle. Sessions that use the Bundle can then reach the credential's hosts and paths with any HTTP method. Claude Tag adds the credential to those requests. In an Anthropic-hosted environment, this does not apply to Claude's fetch tool or to API requests and Git operations on GitHub. The secret is not tried against the service, and no response returns it. The request can be sent again after a timeout or a 5xx: it returns 409 if the credential was stored.
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="bundleId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaClaudeTagBundleCredential> BetaCreateBundleCredentialAsync(
            string bundleId,

            global::Anthropic.BetaClaudeTagCreateBundleCredentialRequestBody request,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Bundle Credential<br/>
        /// Add a credential to a Bundle. Sessions that use the Bundle can then reach the credential's hosts and paths with any HTTP method. Claude Tag adds the credential to those requests. In an Anthropic-hosted environment, this does not apply to Claude's fetch tool or to API requests and Git operations on GitHub. The secret is not tried against the service, and no response returns it. The request can be sent again after a timeout or a 5xx: it returns 409 if the credential was stored.
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="bundleId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaClaudeTagBundleCredential>> BetaCreateBundleCredentialAsResponseAsync(
            string bundleId,

            global::Anthropic.BetaClaudeTagCreateBundleCredentialRequestBody request,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Bundle Credential<br/>
        /// Add a credential to a Bundle. Sessions that use the Bundle can then reach the credential's hosts and paths with any HTTP method. Claude Tag adds the credential to those requests. In an Anthropic-hosted environment, this does not apply to Claude's fetch tool or to API requests and Git operations on GitHub. The secret is not tried against the service, and no response returns it. The request can be sent again after a timeout or a 5xx: it returns 409 if the credential was stored.
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="bundleId"></param>
        /// <param name="displayName">
        /// A single-line name, up to 255 characters.
        /// </param>
        /// <param name="allowedHosts">
        /// The hosts to send the credential to. 1 to 100 entries. An entry is a hostname, or `*.` followed by a domain.
        /// </param>
        /// <param name="pathPrefixes">
        /// The starts of the paths to send the credential to. Up to 8 entries of up to 128 bytes, each starting with `/`. Null or an empty list allows every path.
        /// </param>
        /// <param name="auth">
        /// How the credential authenticates.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaClaudeTagBundleCredential> BetaCreateBundleCredentialAsync(
            string bundleId,
            string displayName,
            global::System.Collections.Generic.IList<string> allowedHosts,
            global::Anthropic.BetaClaudeTagBundleCredentialAuthParam auth,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::System.Collections.Generic.IList<string>? pathPrefixes = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}