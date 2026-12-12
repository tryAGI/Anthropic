
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A memory store attached to a `session`, as the list of sessions on Amazon Bedrock returns it: the type tag and the two IDs only. Retrieve the session to read the resource's other fields.<br/>
    /// Example: {"type":"memory_store","id":"sesrsc_011CZkZB2nPq8yVxKdE4wQ1a","memory_store_id":"memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd"}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockSessionListItemMemoryStoreResource
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"memory_store"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "memory_store";

        /// <summary>
        /// Unique identifier of the resource.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// ID of the attached memory store (`memstore_...`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memory_store_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MemoryStoreId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionListItemMemoryStoreResource" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the resource.
        /// </param>
        /// <param name="memoryStoreId">
        /// ID of the attached memory store (`memstore_...`).
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockSessionListItemMemoryStoreResource(
            string id,
            string memoryStoreId,
            string type = "memory_store")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.MemoryStoreId = memoryStoreId ?? throw new global::System.ArgumentNullException(nameof(memoryStoreId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionListItemMemoryStoreResource" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
        {
        }

    }
}