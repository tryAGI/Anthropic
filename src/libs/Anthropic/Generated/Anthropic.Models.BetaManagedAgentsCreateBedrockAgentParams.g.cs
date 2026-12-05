
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Request parameters for creating an `agent` on Amazon Bedrock.<br/>
    /// Example: {"name":"My First Agent","model":"us.anthropic.claude-sonnet-5-5","description":"A general-purpose starter agent.","system":"You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user\u0027s task end to end.","tools":[{"type":"agent_toolset_20260401"}],"skills":[{"type":"sandbox_path","path":"/workspace/skills"}],"metadata":{"foo":"bar"},"execution_identity":{"type":"aws_role","role_arn":"arn:aws:iam::111122223333:role/ExampleAgentRole"}}
    /// </summary>
    public sealed partial class BetaManagedAgentsCreateBedrockAgentParams
    {
        /// <summary>
        /// Human-readable name for the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Model identifier. Amazon Bedrock takes an inference profile ID, such as `us.anthropic.claude-sonnet-5-5`. The prefix of the ID, such as `us.`, `eu.` or `global.`, decides where the model runs. Amazon Bedrock refuses these with a 400 error: a Claude model name (`claude-sonnet-5-5`), an ID with no geography prefix (`anthropic.claude-sonnet-5-5`) and an inference profile ARN. Send the inference profile ID as a string, or as `id` in an object.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsBedrockModelParamsJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsBedrockModelParams Model { get; set; }

        /// <summary>
        /// Description of what the agent does.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// System prompt for the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system")]
        public string? System { get; set; }

        /// <summary>
        /// Tool configurations available to the agent. Maximum 128. Null is treated as an empty array. `web_fetch` and `web_search` are not supported on Amazon Bedrock: a `configs` entry that names either fails with a 400 error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockAgentToolParams>? Tools { get; set; }

        /// <summary>
        /// MCP servers this agent connects to. Maximum 20. Names must be unique within the array. Every server must be referenced by an `mcp_toolset` in `tools`; unreferenced servers are rejected. Null is treated as an empty array.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_servers")]
        public global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsGatewayMCPServerParams>? McpServers { get; set; }

        /// <summary>
        /// Folders of skills available to the agent. Maximum 20. Null is treated as an empty array.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skills")]
        public global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsSandboxSkillParams>? Skills { get; set; }

        /// <summary>
        /// Arbitrary key-value metadata. Maximum 16 pairs, keys up to 64 chars, values up to 512 chars.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::System.Collections.Generic.Dictionary<string, string>? Metadata { get; set; }

        /// <summary>
        /// Multiagent orchestration configuration. Amazon Bedrock supports only the `coordinator` type: a request with any other type fails with a 400 error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("multiagent")]
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentParams? Multiagent { get; set; }

        /// <summary>
        /// The IAM role, in your account, that a session of this agent can take when its create-session request names no role (see the text of `execution_identity` on create session), as an object: `{"type": "aws_role", "role_arn": "&lt;role ARN&gt;"}`. This field is required: if a create-agent request names no role, or an empty one, Amazon Bedrock refuses it with a 400 error. The role cannot be set, changed or removed after the agent is created: a different role needs a new agent. This field does not limit the roles of the agent's sessions: a create-session request can name another role. It is not the execution role of the session's sandbox. Only a caller that signs in as an IAM role can send a role, so only such a caller can create an agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_identity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsBedrockExecutionIdentityParamsJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsBedrockExecutionIdentityParams ExecutionIdentity { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsCreateBedrockAgentParams" /> class.
        /// </summary>
        /// <param name="name">
        /// Human-readable name for the agent.
        /// </param>
        /// <param name="model">
        /// Model identifier. Amazon Bedrock takes an inference profile ID, such as `us.anthropic.claude-sonnet-5-5`. The prefix of the ID, such as `us.`, `eu.` or `global.`, decides where the model runs. Amazon Bedrock refuses these with a 400 error: a Claude model name (`claude-sonnet-5-5`), an ID with no geography prefix (`anthropic.claude-sonnet-5-5`) and an inference profile ARN. Send the inference profile ID as a string, or as `id` in an object.
        /// </param>
        /// <param name="executionIdentity">
        /// The IAM role, in your account, that a session of this agent can take when its create-session request names no role (see the text of `execution_identity` on create session), as an object: `{"type": "aws_role", "role_arn": "&lt;role ARN&gt;"}`. This field is required: if a create-agent request names no role, or an empty one, Amazon Bedrock refuses it with a 400 error. The role cannot be set, changed or removed after the agent is created: a different role needs a new agent. This field does not limit the roles of the agent's sessions: a create-session request can name another role. It is not the execution role of the session's sandbox. Only a caller that signs in as an IAM role can send a role, so only such a caller can create an agent.
        /// </param>
        /// <param name="description">
        /// Description of what the agent does.
        /// </param>
        /// <param name="system">
        /// System prompt for the agent.
        /// </param>
        /// <param name="tools">
        /// Tool configurations available to the agent. Maximum 128. Null is treated as an empty array. `web_fetch` and `web_search` are not supported on Amazon Bedrock: a `configs` entry that names either fails with a 400 error.
        /// </param>
        /// <param name="mcpServers">
        /// MCP servers this agent connects to. Maximum 20. Names must be unique within the array. Every server must be referenced by an `mcp_toolset` in `tools`; unreferenced servers are rejected. Null is treated as an empty array.
        /// </param>
        /// <param name="skills">
        /// Folders of skills available to the agent. Maximum 20. Null is treated as an empty array.
        /// </param>
        /// <param name="metadata">
        /// Arbitrary key-value metadata. Maximum 16 pairs, keys up to 64 chars, values up to 512 chars.
        /// </param>
        /// <param name="multiagent">
        /// Multiagent orchestration configuration. Amazon Bedrock supports only the `coordinator` type: a request with any other type fails with a 400 error.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsCreateBedrockAgentParams(
            string name,
            global::Anthropic.BetaManagedAgentsBedrockModelParams model,
            global::Anthropic.BetaManagedAgentsBedrockExecutionIdentityParams executionIdentity,
            string? description,
            string? system,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockAgentToolParams>? tools,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsGatewayMCPServerParams>? mcpServers,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsSandboxSkillParams>? skills,
            global::System.Collections.Generic.Dictionary<string, string>? metadata,
            global::Anthropic.BetaManagedAgentsBedrockMultiagentParams? multiagent)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Model = model;
            this.Description = description;
            this.System = system;
            this.Tools = tools;
            this.McpServers = mcpServers;
            this.Skills = skills;
            this.Metadata = metadata;
            this.Multiagent = multiagent;
            this.ExecutionIdentity = executionIdentity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsCreateBedrockAgentParams" /> class.
        /// </summary>
        public BetaManagedAgentsCreateBedrockAgentParams()
        {
        }

    }
}