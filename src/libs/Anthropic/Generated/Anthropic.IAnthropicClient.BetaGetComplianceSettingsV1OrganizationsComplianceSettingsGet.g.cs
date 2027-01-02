#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Get Compliance Settings<br/>
        /// Retrieve your organization's Compliance Settings.<br/>
        /// Compliance Settings is a singleton resource: there is exactly one per<br/>
        /// organization, addressed without an identifier. The `state` field reflects<br/>
        /// whether the Compliance API is enabled. An organization with a parent<br/>
        /// organization reads the state inherited from the parent's configuration.
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaComplianceSettings> BetaGetComplianceSettingsV1OrganizationsComplianceSettingsGetAsync(
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Compliance Settings<br/>
        /// Retrieve your organization's Compliance Settings.<br/>
        /// Compliance Settings is a singleton resource: there is exactly one per<br/>
        /// organization, addressed without an identifier. The `state` field reflects<br/>
        /// whether the Compliance API is enabled. An organization with a parent<br/>
        /// organization reads the state inherited from the parent's configuration.
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaComplianceSettings>> BetaGetComplianceSettingsV1OrganizationsComplianceSettingsGetAsResponseAsync(
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}