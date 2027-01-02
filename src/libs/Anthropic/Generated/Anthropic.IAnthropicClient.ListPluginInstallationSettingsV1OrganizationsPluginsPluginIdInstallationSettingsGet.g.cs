#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Plugin Installation Settings<br/>
        /// List an organization-owned Plugin's installation settings, which say which<br/>
        /// members it is for, most recently created first.<br/>
        /// The list holds the Plugin's own organization-wide setting (absent while the Plugin<br/>
        /// inherits its marketplace's default) and each RBAC Group's own setting. A<br/>
        /// member-owned Plugin has shares instead, so this path returns 404 for one.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:plugins` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// **Rate limit:** 300 requests per minute for the organization the key was created in (the parent organization, if the key has no organization of its own), shared by all Plugins API `GET` and validation requests.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="pluginId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="targetType"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.PluginInstallationSettingList> ListPluginInstallationSettingsV1OrganizationsPluginsPluginIdInstallationSettingsGetAsync(
            string pluginId,
            int? limit = default,
            string? page = default,
            global::Anthropic.InstallationSettingListTargetType? targetType = default,
            string? organizationId = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Plugin Installation Settings<br/>
        /// List an organization-owned Plugin's installation settings, which say which<br/>
        /// members it is for, most recently created first.<br/>
        /// The list holds the Plugin's own organization-wide setting (absent while the Plugin<br/>
        /// inherits its marketplace's default) and each RBAC Group's own setting. A<br/>
        /// member-owned Plugin has shares instead, so this path returns 404 for one.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:plugins` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// **Rate limit:** 300 requests per minute for the organization the key was created in (the parent organization, if the key has no organization of its own), shared by all Plugins API `GET` and validation requests.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="pluginId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="targetType"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.PluginInstallationSettingList>> ListPluginInstallationSettingsV1OrganizationsPluginsPluginIdInstallationSettingsGetAsResponseAsync(
            string pluginId,
            int? limit = default,
            string? page = default,
            global::Anthropic.InstallationSettingListTargetType? targetType = default,
            string? organizationId = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps ListPluginInstallationSettingsV1OrganizationsPluginsPluginIdInstallationSettingsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.PluginInstallationSetting&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="pluginId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="targetType"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.PluginInstallationSetting> ListPluginInstallationSettingsV1OrganizationsPluginsPluginIdInstallationSettingsGetAutoPagingAsync(
            string pluginId,             int? limit = default,
            global::Anthropic.InstallationSettingListTargetType? targetType = default,
            string? organizationId = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}