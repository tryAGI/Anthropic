#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Update Plugin<br/>
        /// Change which stored version of an organization-owned Plugin is served to members,<br/>
        /// for example to roll back to an earlier one. This pins the served version: later<br/>
        /// uploads through this API are stored but no longer change what is served, and pinning<br/>
        /// cannot currently be undone, here or in claude.ai.<br/>
        /// A version from claude.ai might still change what is served: see [Versions and the served version](/docs/en/manage-claude/plugins-api#versions-and-the-served-version)<br/>
        /// in the Plugins API guide.<br/>
        /// Pass the version as `served_version_id`: an earlier one to roll back, a later one to<br/>
        /// start serving a version that was stored without being served, or the one already<br/>
        /// served to pin it without changing what is served. No new version is created.<br/>
        /// When the organization has content scanning enabled, a version whose<br/>
        /// `content_scan.status` is `processing` is refused with a 409 (`error_code`<br/>
        /// `scan_pending`; retry once the scan finishes). A version whose `content_scan.status`<br/>
        /// is `errored`, or whose `content_scan.assessment` is `fail` or `unknown`, is refused<br/>
        /// with a 400 (`error_code` `scan_failed`); a `warn` is accepted. If the scan outcome<br/>
        /// cannot be read at that moment, the request fails with a retryable 503 instead.<br/>
        /// When the Plugin is in the organization's<br/>
        /// library marketplace, a version other than the one served is also refused with a 409<br/>
        /// when it would add a skill with the name of an organization skill that this API does<br/>
        /// not list: `error_code` `skill_name_taken`, with that name in<br/>
        /// `details.skill_name`. A member-owned Plugin cannot be updated here (403).<br/>
        /// This endpoint does not write installation settings; they are written at<br/>
        /// `/v1/organizations/plugins/{plugin_id}/installation_settings/{target}`.<br/>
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
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaPlugin> BetaUpdatePluginV1OrganizationsPluginsPluginIdPostAsync(
            string pluginId,

            global::Anthropic.BetaUpdatePluginV1OrganizationsPluginsPluginIdPostRequest request,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Plugin<br/>
        /// Change which stored version of an organization-owned Plugin is served to members,<br/>
        /// for example to roll back to an earlier one. This pins the served version: later<br/>
        /// uploads through this API are stored but no longer change what is served, and pinning<br/>
        /// cannot currently be undone, here or in claude.ai.<br/>
        /// A version from claude.ai might still change what is served: see [Versions and the served version](/docs/en/manage-claude/plugins-api#versions-and-the-served-version)<br/>
        /// in the Plugins API guide.<br/>
        /// Pass the version as `served_version_id`: an earlier one to roll back, a later one to<br/>
        /// start serving a version that was stored without being served, or the one already<br/>
        /// served to pin it without changing what is served. No new version is created.<br/>
        /// When the organization has content scanning enabled, a version whose<br/>
        /// `content_scan.status` is `processing` is refused with a 409 (`error_code`<br/>
        /// `scan_pending`; retry once the scan finishes). A version whose `content_scan.status`<br/>
        /// is `errored`, or whose `content_scan.assessment` is `fail` or `unknown`, is refused<br/>
        /// with a 400 (`error_code` `scan_failed`); a `warn` is accepted. If the scan outcome<br/>
        /// cannot be read at that moment, the request fails with a retryable 503 instead.<br/>
        /// When the Plugin is in the organization's<br/>
        /// library marketplace, a version other than the one served is also refused with a 409<br/>
        /// when it would add a skill with the name of an organization skill that this API does<br/>
        /// not list: `error_code` `skill_name_taken`, with that name in<br/>
        /// `details.skill_name`. A member-owned Plugin cannot be updated here (403).<br/>
        /// This endpoint does not write installation settings; they are written at<br/>
        /// `/v1/organizations/plugins/{plugin_id}/installation_settings/{target}`.<br/>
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
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaPlugin>> BetaUpdatePluginV1OrganizationsPluginsPluginIdPostAsResponseAsync(
            string pluginId,

            global::Anthropic.BetaUpdatePluginV1OrganizationsPluginsPluginIdPostRequest request,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Plugin<br/>
        /// Change which stored version of an organization-owned Plugin is served to members,<br/>
        /// for example to roll back to an earlier one. This pins the served version: later<br/>
        /// uploads through this API are stored but no longer change what is served, and pinning<br/>
        /// cannot currently be undone, here or in claude.ai.<br/>
        /// A version from claude.ai might still change what is served: see [Versions and the served version](/docs/en/manage-claude/plugins-api#versions-and-the-served-version)<br/>
        /// in the Plugins API guide.<br/>
        /// Pass the version as `served_version_id`: an earlier one to roll back, a later one to<br/>
        /// start serving a version that was stored without being served, or the one already<br/>
        /// served to pin it without changing what is served. No new version is created.<br/>
        /// When the organization has content scanning enabled, a version whose<br/>
        /// `content_scan.status` is `processing` is refused with a 409 (`error_code`<br/>
        /// `scan_pending`; retry once the scan finishes). A version whose `content_scan.status`<br/>
        /// is `errored`, or whose `content_scan.assessment` is `fail` or `unknown`, is refused<br/>
        /// with a 400 (`error_code` `scan_failed`); a `warn` is accepted. If the scan outcome<br/>
        /// cannot be read at that moment, the request fails with a retryable 503 instead.<br/>
        /// When the Plugin is in the organization's<br/>
        /// library marketplace, a version other than the one served is also refused with a 409<br/>
        /// when it would add a skill with the name of an organization skill that this API does<br/>
        /// not list: `error_code` `skill_name_taken`, with that name in<br/>
        /// `details.skill_name`. A member-owned Plugin cannot be updated here (403).<br/>
        /// This endpoint does not write installation settings; they are written at<br/>
        /// `/v1/organizations/plugins/{plugin_id}/installation_settings/{target}`.<br/>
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
        /// <param name="servedVersionId">
        /// Serve this version of the Plugin (prefixed `pluginver_`) and pin the served version to it; `latest` is not accepted.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaPlugin> BetaUpdatePluginV1OrganizationsPluginsPluginIdPostAsync(
            string pluginId,
            string servedVersionId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}