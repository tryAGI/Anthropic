
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A Managed Agents `agent` on Amazon Bedrock, as a list returns it, with only these fields. To read the other fields, such as `system`, `tools` and `metadata`, retrieve the agent by its `id`, with `version` for a version that is not the current one.<br/>
    /// Example: {"type":"agent","id":"agent_011CZkYpogX7uDKUyvBTophP","version":1,"name":"My First Agent","model":{"id":"us.anthropic.claude-sonnet-5-5"},"created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z","archived_at":null,"resource_arn":null}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockAgentListItem
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"agent"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "agent";

        /// <summary>
        /// Unique identifier of the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The version of the agent that this item shows. In the list of agents, it is the agent's current version. In the list of an agent's versions, each item shows a different version. Starts at 1 and increments when an update changes the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Version { get; set; }

        /// <summary>
        /// Human-readable name of the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Model the agent uses. A list returns only the model's `id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsBedrockAgentListItemModel Model { get; set; }

        /// <summary>
        /// When version 1 was created. The same on every version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// When this version was written.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// When the agent was archived. Null if not archived.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("archived_at")]
        public global::System.DateTime? ArchivedAt { get; set; }

        /// <summary>
        /// ARN of the agent itself, not of an IAM role. It never changes. Null for an agent that was created without one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_arn")]
        public string? ResourceArn { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockAgentListItem" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the agent.
        /// </param>
        /// <param name="version">
        /// The version of the agent that this item shows. In the list of agents, it is the agent's current version. In the list of an agent's versions, each item shows a different version. Starts at 1 and increments when an update changes the agent.
        /// </param>
        /// <param name="name">
        /// Human-readable name of the agent.
        /// </param>
        /// <param name="model">
        /// Model the agent uses. A list returns only the model's `id`.
        /// </param>
        /// <param name="createdAt">
        /// When version 1 was created. The same on every version.
        /// </param>
        /// <param name="updatedAt">
        /// When this version was written.
        /// </param>
        /// <param name="archivedAt">
        /// When the agent was archived. Null if not archived.
        /// </param>
        /// <param name="resourceArn">
        /// ARN of the agent itself, not of an IAM role. It never changes. Null for an agent that was created without one.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockAgentListItem(
            string id,
            int version,
            string name,
            global::Anthropic.BetaManagedAgentsBedrockAgentListItemModel model,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            global::System.DateTime? archivedAt,
            string? resourceArn,
            string type = "agent")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Version = version;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.ArchivedAt = archivedAt;
            this.ResourceArn = resourceArn;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockAgentListItem" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockAgentListItem()
        {
        }

    }
}