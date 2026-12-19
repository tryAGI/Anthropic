#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Delete Plugin<br/>
        /// Permanently delete a Plugin and every version it holds, exactly as when an<br/>
        /// administrator deletes it in claude.ai. The Plugin may belong to the organization or<br/>
        /// to a member, including a member who has since left the organization. Do not delete a<br/>
        /// Plugin only because your pipeline did not create it: a member or an administrator<br/>
        /// might have added it in claude.ai.<br/>
        /// An organization-owned Plugin's installation settings go with it; a member-owned<br/>
        /// Plugin's shares are withdrawn and its owner no longer has it.<br/>
        /// To take an organization-owned Plugin out of use reversibly, set its<br/>
        /// organization-wide installation setting to `not_available` instead (and<br/>
        /// remove or change any group settings, which override it for their members). Only a<br/>
        /// Plugin in a `manual` marketplace can be deleted here; one synchronized from a<br/>
        /// repository is removed by removing it from the repository (400).<br/>
        /// **Accepted credentials:** an Admin API key with the `write:plugins` scope.<br/>
        /// **Rate limit:** 60 requests per minute per organization, shared by all Plugins API requests that create, change, or delete something.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="pluginId">
        /// ID of the Plugin (prefixed `plugin_`).
        /// </param>
        /// <param name="anthropicBeta">
        /// Optional header to specify the beta version(s) you want to use.
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaPluginDeleted> BetaDeletePluginV1OrganizationsPluginsPluginIdDeleteAsync(
            string pluginId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Plugin<br/>
        /// Permanently delete a Plugin and every version it holds, exactly as when an<br/>
        /// administrator deletes it in claude.ai. The Plugin may belong to the organization or<br/>
        /// to a member, including a member who has since left the organization. Do not delete a<br/>
        /// Plugin only because your pipeline did not create it: a member or an administrator<br/>
        /// might have added it in claude.ai.<br/>
        /// An organization-owned Plugin's installation settings go with it; a member-owned<br/>
        /// Plugin's shares are withdrawn and its owner no longer has it.<br/>
        /// To take an organization-owned Plugin out of use reversibly, set its<br/>
        /// organization-wide installation setting to `not_available` instead (and<br/>
        /// remove or change any group settings, which override it for their members). Only a<br/>
        /// Plugin in a `manual` marketplace can be deleted here; one synchronized from a<br/>
        /// repository is removed by removing it from the repository (400).<br/>
        /// **Accepted credentials:** an Admin API key with the `write:plugins` scope.<br/>
        /// **Rate limit:** 60 requests per minute per organization, shared by all Plugins API requests that create, change, or delete something.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="pluginId">
        /// ID of the Plugin (prefixed `plugin_`).
        /// </param>
        /// <param name="anthropicBeta">
        /// Optional header to specify the beta version(s) you want to use.
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaPluginDeleted>> BetaDeletePluginV1OrganizationsPluginsPluginIdDeleteAsResponseAsync(
            string pluginId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}