
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// One tag key the organization defined in claude.ai.
    /// </summary>
    public sealed partial class BetaProjectTagKeySchema
    {
        /// <summary>
        /// Whether a project can be given a value that is not on the key's list. If `true`, it can be given any valid value except the key's archived listed values. If `false`, it can be given only the key's active listed values.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_any_value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AllowAnyValue { get; set; }

        /// <summary>
        /// Whether the tag key is also allowed on chats and sessions. Always `false` while the key is archived.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_on_chats_and_sessions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AllowOnChatsAndSessions { get; set; }

        /// <summary>
        /// RFC 3339 datetime at which the tag key was archived, or `null` while it is active.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("archived_at")]
        public global::System.DateTime? ArchivedAt { get; set; }

        /// <summary>
        /// RFC 3339 datetime at which the tag key was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// ID of the tag key (prefixed `tkey_`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The key's name, as it appears in a project's `tags`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// Object type. Always `project_tag_key`.<br/>
        /// Default Value: project_tag_key
        /// </summary>
        /// <default>"project_tag_key"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "project_tag_key";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaProjectTagKeySchema" /> class.
        /// </summary>
        /// <param name="allowAnyValue">
        /// Whether a project can be given a value that is not on the key's list. If `true`, it can be given any valid value except the key's archived listed values. If `false`, it can be given only the key's active listed values.
        /// </param>
        /// <param name="allowOnChatsAndSessions">
        /// Whether the tag key is also allowed on chats and sessions. Always `false` while the key is archived.
        /// </param>
        /// <param name="createdAt">
        /// RFC 3339 datetime at which the tag key was created.
        /// </param>
        /// <param name="id">
        /// ID of the tag key (prefixed `tkey_`).
        /// </param>
        /// <param name="key">
        /// The key's name, as it appears in a project's `tags`.
        /// </param>
        /// <param name="archivedAt">
        /// RFC 3339 datetime at which the tag key was archived, or `null` while it is active.
        /// </param>
        /// <param name="type">
        /// Object type. Always `project_tag_key`.<br/>
        /// Default Value: project_tag_key
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaProjectTagKeySchema(
            bool allowAnyValue,
            bool allowOnChatsAndSessions,
            global::System.DateTime createdAt,
            string id,
            string key,
            global::System.DateTime? archivedAt,
            string type = "project_tag_key")
        {
            this.AllowAnyValue = allowAnyValue;
            this.AllowOnChatsAndSessions = allowOnChatsAndSessions;
            this.ArchivedAt = archivedAt;
            this.CreatedAt = createdAt;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaProjectTagKeySchema" /> class.
        /// </summary>
        public BetaProjectTagKeySchema()
        {
        }

    }
}