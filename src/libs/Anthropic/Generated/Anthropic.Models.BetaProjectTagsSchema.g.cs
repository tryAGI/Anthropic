
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A project's tags.
    /// </summary>
    public sealed partial class BetaProjectTagsSchema
    {
        /// <summary>
        /// The project's ID. Treat it as an opaque string.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("claude_project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ClaudeProjectId { get; set; }

        /// <summary>
        /// The project's tags. Each name is a tag key's `key`, and each value is the project's value for that key. Archived keys are included. A key with no value is absent, and the object is empty when the project has no tags.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Tags { get; set; }

        /// <summary>
        /// Object type. Always `project_tags`.<br/>
        /// Default Value: project_tags
        /// </summary>
        /// <default>"project_tags"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "project_tags";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaProjectTagsSchema" /> class.
        /// </summary>
        /// <param name="claudeProjectId">
        /// The project's ID. Treat it as an opaque string.
        /// </param>
        /// <param name="tags">
        /// The project's tags. Each name is a tag key's `key`, and each value is the project's value for that key. Archived keys are included. A key with no value is absent, and the object is empty when the project has no tags.
        /// </param>
        /// <param name="type">
        /// Object type. Always `project_tags`.<br/>
        /// Default Value: project_tags
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaProjectTagsSchema(
            string claudeProjectId,
            global::System.Collections.Generic.Dictionary<string, string> tags,
            string type = "project_tags")
        {
            this.ClaudeProjectId = claudeProjectId ?? throw new global::System.ArgumentNullException(nameof(claudeProjectId));
            this.Tags = tags ?? throw new global::System.ArgumentNullException(nameof(tags));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaProjectTagsSchema" /> class.
        /// </summary>
        public BetaProjectTagsSchema()
        {
        }

    }
}