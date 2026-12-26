
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A memory store attached to an agent session on Amazon Bedrock. `name` and `description` are copied from the memory store when the session is created.<br/>
    /// Example: {"type":"memory_store","id":"sesrsc_011CZkZB2nPq8yVxKdE4wQ1a","memory_store_id":"memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd","name":"User Preferences","description":"Per-user preferences and project context.","access":"read_write","instructions":"Check the formatting preferences before you write a report.","created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z"}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockMemoryStoreResource
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"memory_store"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "memory_store";

        /// <summary>
        /// ID of the attached memory store (`memstore_...`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memory_store_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MemoryStoreId { get; set; }

        /// <summary>
        /// Access mode for the store. `read_write` if the request didn't set it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsMountModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsMountMode Access { get; set; }

        /// <summary>
        /// Display name of the memory store when the session was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Description of the memory store when the session was created. Empty string when the store has none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        /// Per-attachment guidance for the agent on how to use this store. Null if unset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Unique identifier of the resource.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// When the resource was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the resource was last updated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockMemoryStoreResource" /> class.
        /// </summary>
        /// <param name="memoryStoreId">
        /// ID of the attached memory store (`memstore_...`).
        /// </param>
        /// <param name="access">
        /// Access mode for the store. `read_write` if the request didn't set it.
        /// </param>
        /// <param name="name">
        /// Display name of the memory store when the session was created.
        /// </param>
        /// <param name="description">
        /// Description of the memory store when the session was created. Empty string when the store has none.
        /// </param>
        /// <param name="id">
        /// Unique identifier of the resource.
        /// </param>
        /// <param name="createdAt">
        /// When the resource was created.
        /// </param>
        /// <param name="updatedAt">
        /// When the resource was last updated.
        /// </param>
        /// <param name="instructions">
        /// Per-attachment guidance for the agent on how to use this store. Null if unset.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockMemoryStoreResource(
            string memoryStoreId,
            global::Anthropic.BetaManagedAgentsMountMode access,
            string name,
            string description,
            string id,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string? instructions,
            string type = "memory_store")
        {
            this.Type = type;
            this.MemoryStoreId = memoryStoreId ?? throw new global::System.ArgumentNullException(nameof(memoryStoreId));
            this.Access = access;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Instructions = instructions;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockMemoryStoreResource" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockMemoryStoreResource()
        {
        }

    }
}