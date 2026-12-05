
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A Managed Agents `agent` on Amazon Bedrock.<br/>
    /// Example: {"type":"agent","id":"agent_011CZkYpogX7uDKUyvBTophP","version":1,"name":"My First Agent","description":"A general-purpose starter agent.","model":{"id":"us.anthropic.claude-sonnet-5-5","speed":"standard"},"system":"You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user\u0027s task end to end.","tools":[{"type":"agent_toolset_20260401","default_config":{"enabled":true,"permission_policy":{"type":"always_ask"}},"configs":[]},{"type":"mcp_toolset","mcp_server_name":"example-mcp","default_config":{"enabled":true,"permission_policy":{"type":"always_ask"}},"configs":[]}],"mcp_servers":[{"type":"aws_agentcore_gateway","name":"example-mcp","gateway_arn":"arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5"}],"skills":[{"type":"sandbox_path","path":"/workspace/skills"}],"metadata":{"foo":"bar"},"created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z","archived_at":null,"multiagent":null,"resource_arn":null,"created_by":{"type":"role_actor","role_id":"AROAEXAMPLEID","arn":"arn:aws:iam::111122223333:role/ExampleRole"},"execution_identity":{"type":"aws_role","role_arn":"arn:aws:iam::111122223333:role/ExampleAgentRole"}}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockAgent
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
        /// The agent's current version. Starts at 1 and increments when an update changes the agent.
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
        /// Description of what the agent does. Null until set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Model the agent uses.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsModelConfig Model { get; set; }

        /// <summary>
        /// System prompt. Null until set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system")]
        public string? System { get; set; }

        /// <summary>
        /// Tool configurations available to the agent, with every default filled in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockAgentTool> Tools { get; set; }

        /// <summary>
        /// MCP servers the agent connects to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_servers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsGatewayMCPServer> McpServers { get; set; }

        /// <summary>
        /// Folders of skills available to the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skills")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsSandboxSkill> Skills { get; set; }

        /// <summary>
        /// Arbitrary key-value metadata.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Metadata { get; set; }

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
        /// Multiagent orchestration configuration. Null when the agent is single-threaded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("multiagent")]
        public global::Anthropic.BetaManagedAgentsBedrockMultiagent? Multiagent { get; set; }

        /// <summary>
        /// ARN of the agent itself, not of an IAM role. It never changes. Null for an agent that was created without one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_arn")]
        public string? ResourceArn { get; set; }

        /// <summary>
        /// The caller that created the agent. The same on every version. Null when no creator was recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public global::Anthropic.BetaManagedAgentsCallerIdentity? CreatedBy { get; set; }

        /// <summary>
        /// The IAM role that a session of this agent can take when its create-session request names no role (see the text of `execution_identity` on create session), as an object: `{"type": "aws_role", "role_arn": "&lt;role ARN&gt;"}`. It is set when the agent is created and never changes, so every version returns the same value. A different role needs a new agent. This field does not limit the roles of the agent's sessions: a create-session request can name another role. It is not the execution role of the session's sandbox. This field is null only for an agent that was stored with no role, which no request can create.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_identity")]
        public global::Anthropic.BetaManagedAgentsBedrockExecutionIdentity? ExecutionIdentity { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockAgent" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the agent.
        /// </param>
        /// <param name="version">
        /// The agent's current version. Starts at 1 and increments when an update changes the agent.
        /// </param>
        /// <param name="name">
        /// Human-readable name of the agent.
        /// </param>
        /// <param name="model">
        /// Model the agent uses.
        /// </param>
        /// <param name="tools">
        /// Tool configurations available to the agent, with every default filled in.
        /// </param>
        /// <param name="mcpServers">
        /// MCP servers the agent connects to.
        /// </param>
        /// <param name="skills">
        /// Folders of skills available to the agent.
        /// </param>
        /// <param name="metadata">
        /// Arbitrary key-value metadata.
        /// </param>
        /// <param name="createdAt">
        /// When version 1 was created. The same on every version.
        /// </param>
        /// <param name="updatedAt">
        /// When this version was written.
        /// </param>
        /// <param name="description">
        /// Description of what the agent does. Null until set.
        /// </param>
        /// <param name="system">
        /// System prompt. Null until set.
        /// </param>
        /// <param name="archivedAt">
        /// When the agent was archived. Null if not archived.
        /// </param>
        /// <param name="multiagent">
        /// Multiagent orchestration configuration. Null when the agent is single-threaded.
        /// </param>
        /// <param name="resourceArn">
        /// ARN of the agent itself, not of an IAM role. It never changes. Null for an agent that was created without one.
        /// </param>
        /// <param name="createdBy">
        /// The caller that created the agent. The same on every version. Null when no creator was recorded.
        /// </param>
        /// <param name="executionIdentity">
        /// The IAM role that a session of this agent can take when its create-session request names no role (see the text of `execution_identity` on create session), as an object: `{"type": "aws_role", "role_arn": "&lt;role ARN&gt;"}`. It is set when the agent is created and never changes, so every version returns the same value. A different role needs a new agent. This field does not limit the roles of the agent's sessions: a create-session request can name another role. It is not the execution role of the session's sandbox. This field is null only for an agent that was stored with no role, which no request can create.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockAgent(
            string id,
            int version,
            string name,
            global::Anthropic.BetaManagedAgentsModelConfig model,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockAgentTool> tools,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsGatewayMCPServer> mcpServers,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsSandboxSkill> skills,
            global::System.Collections.Generic.Dictionary<string, string> metadata,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string? description,
            string? system,
            global::System.DateTime? archivedAt,
            global::Anthropic.BetaManagedAgentsBedrockMultiagent? multiagent,
            string? resourceArn,
            global::Anthropic.BetaManagedAgentsCallerIdentity? createdBy,
            global::Anthropic.BetaManagedAgentsBedrockExecutionIdentity? executionIdentity,
            string type = "agent")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Version = version;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.System = system;
            this.Tools = tools ?? throw new global::System.ArgumentNullException(nameof(tools));
            this.McpServers = mcpServers ?? throw new global::System.ArgumentNullException(nameof(mcpServers));
            this.Skills = skills ?? throw new global::System.ArgumentNullException(nameof(skills));
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.ArchivedAt = archivedAt;
            this.Multiagent = multiagent;
            this.ResourceArn = resourceArn;
            this.CreatedBy = createdBy;
            this.ExecutionIdentity = executionIdentity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockAgent" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockAgent()
        {
        }

    }
}