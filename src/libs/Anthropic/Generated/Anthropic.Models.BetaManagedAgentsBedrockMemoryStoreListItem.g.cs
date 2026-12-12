
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A `memory_store` on Amazon Bedrock, as the list of memory stores returns it. This item has only these fields. To read the other fields, such as `description`, `metadata` and `backend`, retrieve the store by its `id`.<br/>
    /// Example: {"type":"memory_store","id":"memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd","name":"User Preferences","created_by_me":true,"created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z","archived_at":null,"resource_arn":null}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockMemoryStoreListItem
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"memory_store"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "memory_store";

        /// <summary>
        /// The unique ID of the memory store (`memstore_...`). Use it to attach the store to a session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Human-readable name for the store.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// True when the caller that made this list request created the memory store. Otherwise false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by_me")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CreatedByMe { get; set; }

        /// <summary>
        /// When the memory store was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the memory store was last changed. Archiving the store sets it too, the first time only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// When the memory store was archived. Null if it hasn't been.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("archived_at")]
        public global::System.DateTime? ArchivedAt { get; set; }

        /// <summary>
        /// ARN of the memory store itself, not of an IAM role. It never changes. Null for a store that was created without one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_arn")]
        public string? ResourceArn { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockMemoryStoreListItem" /> class.
        /// </summary>
        /// <param name="id">
        /// The unique ID of the memory store (`memstore_...`). Use it to attach the store to a session.
        /// </param>
        /// <param name="name">
        /// Human-readable name for the store.
        /// </param>
        /// <param name="createdByMe">
        /// True when the caller that made this list request created the memory store. Otherwise false.
        /// </param>
        /// <param name="createdAt">
        /// When the memory store was created.
        /// </param>
        /// <param name="updatedAt">
        /// When the memory store was last changed. Archiving the store sets it too, the first time only.
        /// </param>
        /// <param name="archivedAt">
        /// When the memory store was archived. Null if it hasn't been.
        /// </param>
        /// <param name="resourceArn">
        /// ARN of the memory store itself, not of an IAM role. It never changes. Null for a store that was created without one.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockMemoryStoreListItem(
            string id,
            string name,
            bool createdByMe,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            global::System.DateTime? archivedAt,
            string? resourceArn,
            string type = "memory_store")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.CreatedByMe = createdByMe;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.ArchivedAt = archivedAt;
            this.ResourceArn = resourceArn;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockMemoryStoreListItem" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockMemoryStoreListItem()
        {
        }

    }
}