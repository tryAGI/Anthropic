
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Changes to merge into the project's tags, at most 64 tag keys. Each name must match a tag key's `key` exactly, including letter case. A string of 1 to 256 characters sets or replaces the tag key's value, and `null` removes it. Tag keys that you don't name keep their values, and `{}` changes nothing.
    /// </summary>
    public sealed partial class BetaUpdateProjectTagsV1OrganizationsAppsProjectsClaudeProjectIdTagsPostRequestTags
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}