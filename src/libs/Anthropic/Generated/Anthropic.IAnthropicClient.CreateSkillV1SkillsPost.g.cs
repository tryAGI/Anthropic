#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Create Skill
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.Skill> CreateSkillV1SkillsPostAsync(

            global::Anthropic.BodyCreateSkillV1SkillsPost request,
            string? anthropicVersion = default,
            string? anthropicWorkspaceId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Skill
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.Skill>> CreateSkillV1SkillsPostAsResponseAsync(

            global::Anthropic.BodyCreateSkillV1SkillsPost request,
            string? anthropicVersion = default,
            string? anthropicWorkspaceId = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Skill
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="files">
        /// Files to upload for the skill.<br/>
        /// All files must be in the same top-level directory and must include a SKILL.md file at the root of that directory.
        /// </param>
        /// <param name="displayName">
        /// Human-readable, single-line label for the Skill. Maximum 255 characters.<br/>
        /// Always set: derived from the SKILL.md frontmatter `name` when omitted at<br/>
        /// creation. Not unique.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.Skill> CreateSkillV1SkillsPostAsync(
            global::System.Collections.Generic.IList<byte[]> files,
            string? anthropicVersion = default,
            string? anthropicWorkspaceId = default,
            string? displayName = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Skill
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="files">
        /// Files to upload for the skill.<br/>
        /// All files must be in the same top-level directory and must include a SKILL.md file at the root of that directory.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="displayName">
        /// Human-readable, single-line label for the Skill. Maximum 255 characters.<br/>
        /// Always set: derived from the SKILL.md frontmatter `name` when omitted at<br/>
        /// creation. Not unique.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.Skill> CreateSkillV1SkillsPostAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> files,
            string? anthropicVersion = default,
            string? anthropicWorkspaceId = default,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            string? displayName = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Skill
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="files">
        /// Files to upload for the skill.<br/>
        /// All files must be in the same top-level directory and must include a SKILL.md file at the root of that directory.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="displayName">
        /// Human-readable, single-line label for the Skill. Maximum 255 characters.<br/>
        /// Always set: derived from the SKILL.md frontmatter `name` when omitted at<br/>
        /// creation. Not unique.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.Skill>> CreateSkillV1SkillsPostAsResponseAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> files,
            string? anthropicVersion = default,
            string? anthropicWorkspaceId = default,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            string? displayName = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Skill
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="files">
        /// The memory parts to send as multipart 'files' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="displayName">
        /// Human-readable, single-line label for the Skill. Maximum 255 characters.<br/>
        /// Always set: derived from the SKILL.md frontmatter `name` when omitted at<br/>
        /// creation. Not unique.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.Skill> CreateSkillV1SkillsPostAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.ReadOnlyMemory<byte>> files,
            string? anthropicVersion = default,
            string? anthropicWorkspaceId = default,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            string? displayName = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Skill
        /// </summary>
        /// <param name="anthropicVersion"></param>
        /// <param name="anthropicWorkspaceId"></param>
        /// <param name="files">
        /// The sequence parts to send as multipart 'files' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="displayName">
        /// Human-readable, single-line label for the Skill. Maximum 255 characters.<br/>
        /// Always set: derived from the SKILL.md frontmatter `name` when omitted at<br/>
        /// creation. Not unique.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.Skill> CreateSkillV1SkillsPostAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.Buffers.ReadOnlySequence<byte>> files,
            string? anthropicVersion = default,
            string? anthropicWorkspaceId = default,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            string? displayName = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}