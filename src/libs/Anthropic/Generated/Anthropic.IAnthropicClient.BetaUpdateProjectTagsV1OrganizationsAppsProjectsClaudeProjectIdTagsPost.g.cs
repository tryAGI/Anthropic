#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Update Project Tags<br/>
        /// Set or remove a project's tags, merging the changes into the tags it has. Values for keys you don't name are kept.<br/>
        /// Not every project can have tags. See [Which projects can have tags](/docs/en/manage-claude/project-tags#which-projects-can-have-tags).<br/>
        /// A tag set with an upgraded project's classic ID stays on the classic project and doesn't reach the upgraded project.<br/>
        /// On the project that the request names, all of the changes apply, or none do. A project can have values for at most 16 tag keys, archived keys included. The limit applies to the result, so one request can remove a tag and add another.<br/>
        /// **Accepted credentials:** an organization-level Admin API key with the `write:project_tags` scope.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-project-tags-2026-10-09`. The SDKs and the `ant` CLI send it for you. A request without it, or from an organization that doesn't have access to project tags, returns `404`. The Admin API for project tags is in beta for eligible Claude Enterprise organizations. See [Before you begin](/docs/en/manage-claude/project-tags#before-you-begin).<br/>
        /// A write that returns `503` may have applied. Retrying it is safe.
        /// </summary>
        /// <param name="claudeProjectId">
        /// ID of the project. Treat it as an opaque string. These endpoints don't list projects. To get the ID, see [Find a project's ID](/docs/en/manage-claude/project-tags#find-a-projects-id).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `ce-project-tags-2026-10-09` in this header.
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaProjectTagsSchema> BetaUpdateProjectTagsV1OrganizationsAppsProjectsClaudeProjectIdTagsPostAsync(
            string claudeProjectId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,

            global::Anthropic.BetaUpdateProjectTagsV1OrganizationsAppsProjectsClaudeProjectIdTagsPostRequest request,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Project Tags<br/>
        /// Set or remove a project's tags, merging the changes into the tags it has. Values for keys you don't name are kept.<br/>
        /// Not every project can have tags. See [Which projects can have tags](/docs/en/manage-claude/project-tags#which-projects-can-have-tags).<br/>
        /// A tag set with an upgraded project's classic ID stays on the classic project and doesn't reach the upgraded project.<br/>
        /// On the project that the request names, all of the changes apply, or none do. A project can have values for at most 16 tag keys, archived keys included. The limit applies to the result, so one request can remove a tag and add another.<br/>
        /// **Accepted credentials:** an organization-level Admin API key with the `write:project_tags` scope.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-project-tags-2026-10-09`. The SDKs and the `ant` CLI send it for you. A request without it, or from an organization that doesn't have access to project tags, returns `404`. The Admin API for project tags is in beta for eligible Claude Enterprise organizations. See [Before you begin](/docs/en/manage-claude/project-tags#before-you-begin).<br/>
        /// A write that returns `503` may have applied. Retrying it is safe.
        /// </summary>
        /// <param name="claudeProjectId">
        /// ID of the project. Treat it as an opaque string. These endpoints don't list projects. To get the ID, see [Find a project's ID](/docs/en/manage-claude/project-tags#find-a-projects-id).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `ce-project-tags-2026-10-09` in this header.
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaProjectTagsSchema>> BetaUpdateProjectTagsV1OrganizationsAppsProjectsClaudeProjectIdTagsPostAsResponseAsync(
            string claudeProjectId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,

            global::Anthropic.BetaUpdateProjectTagsV1OrganizationsAppsProjectsClaudeProjectIdTagsPostRequest request,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Project Tags<br/>
        /// Set or remove a project's tags, merging the changes into the tags it has. Values for keys you don't name are kept.<br/>
        /// Not every project can have tags. See [Which projects can have tags](/docs/en/manage-claude/project-tags#which-projects-can-have-tags).<br/>
        /// A tag set with an upgraded project's classic ID stays on the classic project and doesn't reach the upgraded project.<br/>
        /// On the project that the request names, all of the changes apply, or none do. A project can have values for at most 16 tag keys, archived keys included. The limit applies to the result, so one request can remove a tag and add another.<br/>
        /// **Accepted credentials:** an organization-level Admin API key with the `write:project_tags` scope.<br/>
        /// Every request must include the beta header `anthropic-beta: ce-project-tags-2026-10-09`. The SDKs and the `ant` CLI send it for you. A request without it, or from an organization that doesn't have access to project tags, returns `404`. The Admin API for project tags is in beta for eligible Claude Enterprise organizations. See [Before you begin](/docs/en/manage-claude/project-tags#before-you-begin).<br/>
        /// A write that returns `503` may have applied. Retrying it is safe.
        /// </summary>
        /// <param name="claudeProjectId">
        /// ID of the project. Treat it as an opaque string. These endpoints don't list projects. To get the ID, see [Find a project's ID](/docs/en/manage-claude/project-tags#find-a-projects-id).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `ce-project-tags-2026-10-09` in this header.
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="tags">
        /// Changes to merge into the project's tags, at most 64 tag keys. Each name must match a tag key's `key` exactly, including letter case. A string of 1 to 256 characters sets or replaces the tag key's value, and `null` removes it. Tag keys that you don't name keep their values, and `{}` changes nothing.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaProjectTagsSchema> BetaUpdateProjectTagsV1OrganizationsAppsProjectsClaudeProjectIdTagsPostAsync(
            string claudeProjectId,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta> anthropicBeta,
            object tags,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}