
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The service manages the memories. You supply no S3 bucket, and nothing is mounted in the sandbox.
    /// </summary>
    public sealed partial class BetaManagedAgentsManagedMemoryStoreBackend
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"managed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "managed";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsManagedMemoryStoreBackend" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsManagedMemoryStoreBackend(
            string type = "managed")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsManagedMemoryStoreBackend" /> class.
        /// </summary>
        public BetaManagedAgentsManagedMemoryStoreBackend()
        {
        }

    }
}