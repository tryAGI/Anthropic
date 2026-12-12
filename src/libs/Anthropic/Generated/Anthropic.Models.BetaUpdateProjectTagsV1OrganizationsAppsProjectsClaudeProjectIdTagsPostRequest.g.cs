
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Changes to make to a project's tags.
    /// </summary>
    public sealed partial class BetaUpdateProjectTagsV1OrganizationsAppsProjectsClaudeProjectIdTagsPostRequest
    {
        /// <summary>
        /// Changes to merge into the project's tags, at most 64 tag keys. Each name must match a tag key's `key` exactly, including letter case. A string of 1 to 256 characters sets or replaces the tag key's value, and `null` removes it. Tag keys that you don't name keep their values, and `{}` changes nothing.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Tags { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUpdateProjectTagsV1OrganizationsAppsProjectsClaudeProjectIdTagsPostRequest" /> class.
        /// </summary>
        /// <param name="tags">
        /// Changes to merge into the project's tags, at most 64 tag keys. Each name must match a tag key's `key` exactly, including letter case. A string of 1 to 256 characters sets or replaces the tag key's value, and `null` removes it. Tag keys that you don't name keep their values, and `{}` changes nothing.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaUpdateProjectTagsV1OrganizationsAppsProjectsClaudeProjectIdTagsPostRequest(
            object tags)
        {
            this.Tags = tags ?? throw new global::System.ArgumentNullException(nameof(tags));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUpdateProjectTagsV1OrganizationsAppsProjectsClaudeProjectIdTagsPostRequest" /> class.
        /// </summary>
        public BetaUpdateProjectTagsV1OrganizationsAppsProjectsClaudeProjectIdTagsPostRequest()
        {
        }

    }
}