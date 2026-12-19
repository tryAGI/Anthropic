
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The agent of a `session` in the list of sessions on Amazon Bedrock: its ID and version only.<br/>
    /// Example: {"id":"agent_011CZkYpogX7uDKUyvBTophP","version":1}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockSessionListItemAgent
    {
        /// <summary>
        /// Unique identifier of the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Version of the agent the session was created from.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionListItemAgent" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the agent.
        /// </param>
        /// <param name="version">
        /// Version of the agent the session was created from.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockSessionListItemAgent(
            string id,
            int version)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionListItemAgent" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockSessionListItemAgent()
        {
        }

    }
}