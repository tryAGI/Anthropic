#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Download Plugin Version Archive<br/>
        /// Download one version's `.zip` archive, exactly as stored. Downloads of Plugins from<br/>
        /// members' personal plugin marketplaces can be recorded on the Compliance API activity<br/>
        /// feed.<br/>
        /// The response body is the archive (`Content-Type: application/zip`), sent as an<br/>
        /// attachment whose filename is derived from the Plugin's name; name saved files from<br/>
        /// the IDs in the request path, since that filename is not unique.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:plugins` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every read scope above (`read:plugins`, `read:org_audit`, and<br/>
        /// `read:compliance_org_data`) can download the files of plugins in members' personal<br/>
        /// marketplaces, including files that claude.ai's admin settings do not show, and a<br/>
        /// `read:org_audit` or `read:compliance_org_data` key created for all of your parent<br/>
        /// organization's linked organizations can do this in any organization under it that has<br/>
        /// access to this API, by passing `organization_id`. The Compliance API activity feed can<br/>
        /// record such a download as a `claude_plugin_archive_accessed` event, which identifies<br/>
        /// the key, the plugin, the version, and the member. It does so only while activity<br/>
        /// events are captured for the plugin's organization, and a record is not guaranteed even<br/>
        /// then. The files are served whether or not the download is recorded. Downloads of<br/>
        /// organization-owned plugins are not recorded.<br/>
        /// **Rate limit:** 300 requests per minute for the organization the key was created in (the parent organization, if the key has no organization of its own), shared by all Plugins API `GET` and validation requests.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="pluginId"></param>
        /// <param name="version"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> BetaGetPluginVersionContentV1OrganizationsPluginsPluginIdVersionsVersionContentGetAsync(
            string pluginId,
            string version,
            string? organizationId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download Plugin Version Archive<br/>
        /// Download one version's `.zip` archive, exactly as stored. Downloads of Plugins from<br/>
        /// members' personal plugin marketplaces can be recorded on the Compliance API activity<br/>
        /// feed.<br/>
        /// The response body is the archive (`Content-Type: application/zip`), sent as an<br/>
        /// attachment whose filename is derived from the Plugin's name; name saved files from<br/>
        /// the IDs in the request path, since that filename is not unique.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:plugins` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every read scope above (`read:plugins`, `read:org_audit`, and<br/>
        /// `read:compliance_org_data`) can download the files of plugins in members' personal<br/>
        /// marketplaces, including files that claude.ai's admin settings do not show, and a<br/>
        /// `read:org_audit` or `read:compliance_org_data` key created for all of your parent<br/>
        /// organization's linked organizations can do this in any organization under it that has<br/>
        /// access to this API, by passing `organization_id`. The Compliance API activity feed can<br/>
        /// record such a download as a `claude_plugin_archive_accessed` event, which identifies<br/>
        /// the key, the plugin, the version, and the member. It does so only while activity<br/>
        /// events are captured for the plugin's organization, and a record is not guaranteed even<br/>
        /// then. The files are served whether or not the download is recorded. Downloads of<br/>
        /// organization-owned plugins are not recorded.<br/>
        /// **Rate limit:** 300 requests per minute for the organization the key was created in (the parent organization, if the key has no organization of its own), shared by all Plugins API `GET` and validation requests.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="pluginId"></param>
        /// <param name="version"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> BetaGetPluginVersionContentV1OrganizationsPluginsPluginIdVersionsVersionContentGetAsStreamAsync(
            string pluginId,
            string version,
            string? organizationId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download Plugin Version Archive<br/>
        /// Download one version's `.zip` archive, exactly as stored. Downloads of Plugins from<br/>
        /// members' personal plugin marketplaces can be recorded on the Compliance API activity<br/>
        /// feed.<br/>
        /// The response body is the archive (`Content-Type: application/zip`), sent as an<br/>
        /// attachment whose filename is derived from the Plugin's name; name saved files from<br/>
        /// the IDs in the request path, since that filename is not unique.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:plugins` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every read scope above (`read:plugins`, `read:org_audit`, and<br/>
        /// `read:compliance_org_data`) can download the files of plugins in members' personal<br/>
        /// marketplaces, including files that claude.ai's admin settings do not show, and a<br/>
        /// `read:org_audit` or `read:compliance_org_data` key created for all of your parent<br/>
        /// organization's linked organizations can do this in any organization under it that has<br/>
        /// access to this API, by passing `organization_id`. The Compliance API activity feed can<br/>
        /// record such a download as a `claude_plugin_archive_accessed` event, which identifies<br/>
        /// the key, the plugin, the version, and the member. It does so only while activity<br/>
        /// events are captured for the plugin's organization, and a record is not guaranteed even<br/>
        /// then. The files are served whether or not the download is recorded. Downloads of<br/>
        /// organization-owned plugins are not recorded.<br/>
        /// **Rate limit:** 300 requests per minute for the organization the key was created in (the parent organization, if the key has no organization of its own), shared by all Plugins API `GET` and validation requests.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="pluginId"></param>
        /// <param name="version"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::System.IO.Stream>> BetaGetPluginVersionContentV1OrganizationsPluginsPluginIdVersionsVersionContentGetAsStreamAsResponseAsync(
            string pluginId,
            string version,
            string? organizationId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download Plugin Version Archive<br/>
        /// Download one version's `.zip` archive, exactly as stored. Downloads of Plugins from<br/>
        /// members' personal plugin marketplaces can be recorded on the Compliance API activity<br/>
        /// feed.<br/>
        /// The response body is the archive (`Content-Type: application/zip`), sent as an<br/>
        /// attachment whose filename is derived from the Plugin's name; name saved files from<br/>
        /// the IDs in the request path, since that filename is not unique.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:plugins` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every read scope above (`read:plugins`, `read:org_audit`, and<br/>
        /// `read:compliance_org_data`) can download the files of plugins in members' personal<br/>
        /// marketplaces, including files that claude.ai's admin settings do not show, and a<br/>
        /// `read:org_audit` or `read:compliance_org_data` key created for all of your parent<br/>
        /// organization's linked organizations can do this in any organization under it that has<br/>
        /// access to this API, by passing `organization_id`. The Compliance API activity feed can<br/>
        /// record such a download as a `claude_plugin_archive_accessed` event, which identifies<br/>
        /// the key, the plugin, the version, and the member. It does so only while activity<br/>
        /// events are captured for the plugin's organization, and a record is not guaranteed even<br/>
        /// then. The files are served whether or not the download is recorded. Downloads of<br/>
        /// organization-owned plugins are not recorded.<br/>
        /// **Rate limit:** 300 requests per minute for the organization the key was created in (the parent organization, if the key has no organization of its own), shared by all Plugins API `GET` and validation requests.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="pluginId"></param>
        /// <param name="version"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> BetaGetPluginVersionContentV1OrganizationsPluginsPluginIdVersionsVersionContentGetWriteToAsync(
            string pluginId,
            string version,
            global::System.Buffers.IBufferWriter<byte> destination,
            string? organizationId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download Plugin Version Archive<br/>
        /// Download one version's `.zip` archive, exactly as stored. Downloads of Plugins from<br/>
        /// members' personal plugin marketplaces can be recorded on the Compliance API activity<br/>
        /// feed.<br/>
        /// The response body is the archive (`Content-Type: application/zip`), sent as an<br/>
        /// attachment whose filename is derived from the Plugin's name; name saved files from<br/>
        /// the IDs in the request path, since that filename is not unique.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:plugins` or `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data` scope. That scope is accepted only while the Compliance API is enabled.<br/>
        /// Every read scope above (`read:plugins`, `read:org_audit`, and<br/>
        /// `read:compliance_org_data`) can download the files of plugins in members' personal<br/>
        /// marketplaces, including files that claude.ai's admin settings do not show, and a<br/>
        /// `read:org_audit` or `read:compliance_org_data` key created for all of your parent<br/>
        /// organization's linked organizations can do this in any organization under it that has<br/>
        /// access to this API, by passing `organization_id`. The Compliance API activity feed can<br/>
        /// record such a download as a `claude_plugin_archive_accessed` event, which identifies<br/>
        /// the key, the plugin, the version, and the member. It does so only while activity<br/>
        /// events are captured for the plugin's organization, and a record is not guaranteed even<br/>
        /// then. The files are served whether or not the download is recorded. Downloads of<br/>
        /// organization-owned plugins are not recorded.<br/>
        /// **Rate limit:** 300 requests per minute for the organization the key was created in (the parent organization, if the key has no organization of its own), shared by all Plugins API `GET` and validation requests.<br/>
        /// The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not required. A request without it must send `anthropic-version`. The Plugins API is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="pluginId"></param>
        /// <param name="version"></param>
        /// <param name="organizationId"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<byte[]>> BetaGetPluginVersionContentV1OrganizationsPluginsPluginIdVersionsVersionContentGetAsResponseAsync(
            string pluginId,
            string version,
            string? organizationId = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}