
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Request parameters for creating a `memory_store` on Amazon Bedrock.<br/>
    /// Example: {"name":"User Preferences","description":"Per-user preferences and project context."}
    /// </summary>
    public sealed partial class BetaManagedAgentsCreateBedrockMemoryStoreParams
    {
        /// <summary>
        /// The name of the memory store, 1 to 255 characters long, without control characters. Names don't have to be unique. Shown to the agent in sessions that attach the store.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Free-text description of what the store contains, up to 1,024 characters. Shown to the agent in sessions that attach the store, so word it to be useful to the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Key-value pairs for your own use. At most 16 pairs, keys up to 64 characters, values up to 512 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::System.Collections.Generic.Dictionary<string, string>? Metadata { get; set; }

        /// <summary>
        /// Where the store's memories are kept. Omitted and null mean `{"type": "managed"}`. Can't be changed after create.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backend")]
        public global::Anthropic.BetaManagedAgentsMemoryStoreBackend? Backend { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsCreateBedrockMemoryStoreParams" /> class.
        /// </summary>
        /// <param name="name">
        /// The name of the memory store, 1 to 255 characters long, without control characters. Names don't have to be unique. Shown to the agent in sessions that attach the store.
        /// </param>
        /// <param name="description">
        /// Free-text description of what the store contains, up to 1,024 characters. Shown to the agent in sessions that attach the store, so word it to be useful to the agent.
        /// </param>
        /// <param name="metadata">
        /// Key-value pairs for your own use. At most 16 pairs, keys up to 64 characters, values up to 512 characters.
        /// </param>
        /// <param name="backend">
        /// Where the store's memories are kept. Omitted and null mean `{"type": "managed"}`. Can't be changed after create.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsCreateBedrockMemoryStoreParams(
            string name,
            string? description,
            global::System.Collections.Generic.Dictionary<string, string>? metadata,
            global::Anthropic.BetaManagedAgentsMemoryStoreBackend? backend)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Metadata = metadata;
            this.Backend = backend;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsCreateBedrockMemoryStoreParams" /> class.
        /// </summary>
        public BetaManagedAgentsCreateBedrockMemoryStoreParams()
        {
        }

    }
}