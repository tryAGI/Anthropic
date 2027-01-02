
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A `memory_store` on Amazon Bedrock: a named container for agent memories. Attach a store to a session via `resources[]`.<br/>
    /// Example: {"type":"memory_store","id":"memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd","name":"User Preferences","description":"Per-user preferences and project context.","metadata":{},"created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z","archived_at":null,"resource_arn":null,"backend":{"type":"managed"},"created_by":{"type":"role_actor","role_id":"AROAEXAMPLEID","arn":"arn:aws:iam::111122223333:role/ExampleRole"}}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockMemoryStore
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
        /// Free-text description of what the store contains. Empty string when unset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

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
        /// Key-value pairs for your own use.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Metadata { get; set; }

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
        /// Where the store's memories are kept. It never changes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backend")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsMemoryStoreBackendJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsMemoryStoreBackend Backend { get; set; }

        /// <summary>
        /// The caller that created the memory store. Null when no creator was recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public global::Anthropic.BetaManagedAgentsCallerIdentity? CreatedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockMemoryStore" /> class.
        /// </summary>
        /// <param name="id">
        /// The unique ID of the memory store (`memstore_...`). Use it to attach the store to a session.
        /// </param>
        /// <param name="name">
        /// Human-readable name for the store.
        /// </param>
        /// <param name="description">
        /// Free-text description of what the store contains. Empty string when unset.
        /// </param>
        /// <param name="createdAt">
        /// When the memory store was created.
        /// </param>
        /// <param name="updatedAt">
        /// When the memory store was last changed. Archiving the store sets it too, the first time only.
        /// </param>
        /// <param name="metadata">
        /// Key-value pairs for your own use.
        /// </param>
        /// <param name="backend">
        /// Where the store's memories are kept. It never changes.
        /// </param>
        /// <param name="archivedAt">
        /// When the memory store was archived. Null if it hasn't been.
        /// </param>
        /// <param name="resourceArn">
        /// ARN of the memory store itself, not of an IAM role. It never changes. Null for a store that was created without one.
        /// </param>
        /// <param name="createdBy">
        /// The caller that created the memory store. Null when no creator was recorded.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockMemoryStore(
            string id,
            string name,
            string description,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            global::System.Collections.Generic.Dictionary<string, string> metadata,
            global::Anthropic.BetaManagedAgentsMemoryStoreBackend backend,
            global::System.DateTime? archivedAt,
            string? resourceArn,
            global::Anthropic.BetaManagedAgentsCallerIdentity? createdBy,
            string type = "memory_store")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.ArchivedAt = archivedAt;
            this.ResourceArn = resourceArn;
            this.Backend = backend;
            this.CreatedBy = createdBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockMemoryStore" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockMemoryStore()
        {
        }

    }
}