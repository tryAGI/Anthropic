
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// One of a tag key's listed values.
    /// </summary>
    public sealed partial class BetaProjectTagValueSchema
    {
        /// <summary>
        /// RFC 3339 datetime at which the value was archived, or `null` while it is active.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("archived_at")]
        public global::System.DateTime? ArchivedAt { get; set; }

        /// <summary>
        /// RFC 3339 datetime at which the tag key first had this value, whether it was added to the list or set on a project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// ID of the tag key the value belongs to (prefixed `tkey_`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_tag_key_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProjectTagKeyId { get; set; }

        /// <summary>
        /// Object type. Always `project_tag_value`.<br/>
        /// Default Value: project_tag_value
        /// </summary>
        /// <default>"project_tag_value"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "project_tag_value";

        /// <summary>
        /// The value's text. Unique within its tag key and matched exactly, including letter case.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaProjectTagValueSchema" /> class.
        /// </summary>
        /// <param name="createdAt">
        /// RFC 3339 datetime at which the tag key first had this value, whether it was added to the list or set on a project.
        /// </param>
        /// <param name="projectTagKeyId">
        /// ID of the tag key the value belongs to (prefixed `tkey_`).
        /// </param>
        /// <param name="value">
        /// The value's text. Unique within its tag key and matched exactly, including letter case.
        /// </param>
        /// <param name="archivedAt">
        /// RFC 3339 datetime at which the value was archived, or `null` while it is active.
        /// </param>
        /// <param name="type">
        /// Object type. Always `project_tag_value`.<br/>
        /// Default Value: project_tag_value
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaProjectTagValueSchema(
            global::System.DateTime createdAt,
            string projectTagKeyId,
            string value,
            global::System.DateTime? archivedAt,
            string type = "project_tag_value")
        {
            this.ArchivedAt = archivedAt;
            this.CreatedAt = createdAt;
            this.ProjectTagKeyId = projectTagKeyId ?? throw new global::System.ArgumentNullException(nameof(projectTagKeyId));
            this.Type = type;
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaProjectTagValueSchema" /> class.
        /// </summary>
        public BetaProjectTagValueSchema()
        {
        }

    }
}