
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A Managed Agents `session` on Amazon Bedrock.<br/>
    /// Example: {"type":"session","id":"sesn_011CZkZAtmR3yMPDzynEDxu7","resource_arn":null,"status":"idle","created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z","archived_at":null,"budget":null,"created_by":{"type":"role_actor","role_id":"AROAEXAMPLEID","arn":"arn:aws:iam::111122223333:role/ExampleRole"},"environment_id":"arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5","execution_identity":{"type":"aws_role","role_arn":"arn:aws:iam::111122223333:role/ExampleRole"},"working_directory":"/mnt/workspace","title":"Claim 2291","metadata":{"foo":"bar"},"agent":{"type":"agent","id":"agent_011CZkYpogX7uDKUyvBTophP","version":1,"name":"My First Agent","description":"A general-purpose starter agent.","model":{"id":"us.anthropic.claude-sonnet-5-5","speed":"standard"},"system":"You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user\u0027s task end to end.","tools":[{"type":"agent_toolset_20260401","default_config":{"enabled":true,"permission_policy":{"type":"always_ask"}},"configs":[]}],"mcp_servers":[],"skills":[{"type":"sandbox_path","path":"/opt/company-skills"}],"multiagent":null},"resources":[{"type":"s3_mount","id":"sesrsc_011CZkZB2nPq8yVxKdE4wQ1b","s3_uri":"s3://acme-agents/outputs/sesn_011CZkZAtmR3yMPDzynEDxu7/","region":"us-east-1","mount_path":"/mnt/outputs","mount_as":"read_write","is_output":true,"description":"The finished claim report","instructions":null,"created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z"}],"usage":{"input_tokens":0,"output_tokens":0,"cache_read_input_tokens":0},"stats":{"duration_seconds":0,"active_seconds":0},"outcome_evaluations":[]}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockSession
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"session"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "session";

        /// <summary>
        /// Unique identifier of the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Current status of the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsSessionStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsSessionStatus Status { get; set; }

        /// <summary>
        /// When the session was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the session was last updated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// ARN of the sandbox where the session's built-in tools run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EnvironmentId { get; set; }

        /// <summary>
        /// Human-readable session title. Null until set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// Arbitrary key-value metadata.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// The session's copy of its agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsBedrockSessionAgent Agent { get; set; }

        /// <summary>
        /// Resources of the session's sandbox. They cannot be changed after the session is created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resources")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionResource> Resources { get; set; }

        /// <summary>
        /// Per-outcome evaluation state. Amazon Bedrock does not support outcomes, so the list is empty unless the session already holds one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome_evaluations")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsOutcomeEvaluationResource> OutcomeEvaluations { get; set; }

        /// <summary>
        /// Cumulative token usage for the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsSessionUsage Usage { get; set; }

        /// <summary>
        /// Timing statistics for the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stats")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsSessionStats Stats { get; set; }

        /// <summary>
        /// When the session was archived. Null if not archived.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("archived_at")]
        public global::System.DateTime? ArchivedAt { get; set; }

        /// <summary>
        /// ARN of the session itself, not of an IAM role. It never changes. Null for a session that was created without one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_arn")]
        public string? ResourceArn { get; set; }

        /// <summary>
        /// The caller that created the session. Null when no creator was recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public global::Anthropic.BetaManagedAgentsCallerIdentity? CreatedBy { get; set; }

        /// <summary>
        /// Absolute path in the sandbox where the session's built-in tools start.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("working_directory")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkingDirectory { get; set; }

        /// <summary>
        /// The session's enforced spend ceiling, or null when no budget is set. The field can also be absent: read that as no budget.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("budget")]
        public global::Anthropic.BetaManagedAgentsBudget? Budget { get; set; }

        /// <summary>
        /// The IAM role that the session runs as, as an object: `{"type": "aws_role", "role_arn": "&lt;role ARN&gt;"}`. The role is set when the session is created and does not change. It is not the execution role of the sandbox that `environment_id` names. This field is null only for a session that was stored with no role, which no request can create.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_identity")]
        public global::Anthropic.BetaManagedAgentsBedrockExecutionIdentity? ExecutionIdentity { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSession" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the session.
        /// </param>
        /// <param name="status">
        /// Current status of the session.
        /// </param>
        /// <param name="createdAt">
        /// When the session was created.
        /// </param>
        /// <param name="updatedAt">
        /// When the session was last updated.
        /// </param>
        /// <param name="environmentId">
        /// ARN of the sandbox where the session's built-in tools run.
        /// </param>
        /// <param name="metadata">
        /// Arbitrary key-value metadata.
        /// </param>
        /// <param name="agent">
        /// The session's copy of its agent.
        /// </param>
        /// <param name="resources">
        /// Resources of the session's sandbox. They cannot be changed after the session is created.
        /// </param>
        /// <param name="outcomeEvaluations">
        /// Per-outcome evaluation state. Amazon Bedrock does not support outcomes, so the list is empty unless the session already holds one.
        /// </param>
        /// <param name="usage">
        /// Cumulative token usage for the session.
        /// </param>
        /// <param name="stats">
        /// Timing statistics for the session.
        /// </param>
        /// <param name="workingDirectory">
        /// Absolute path in the sandbox where the session's built-in tools start.
        /// </param>
        /// <param name="title">
        /// Human-readable session title. Null until set.
        /// </param>
        /// <param name="archivedAt">
        /// When the session was archived. Null if not archived.
        /// </param>
        /// <param name="resourceArn">
        /// ARN of the session itself, not of an IAM role. It never changes. Null for a session that was created without one.
        /// </param>
        /// <param name="createdBy">
        /// The caller that created the session. Null when no creator was recorded.
        /// </param>
        /// <param name="budget">
        /// The session's enforced spend ceiling, or null when no budget is set. The field can also be absent: read that as no budget.
        /// </param>
        /// <param name="executionIdentity">
        /// The IAM role that the session runs as, as an object: `{"type": "aws_role", "role_arn": "&lt;role ARN&gt;"}`. The role is set when the session is created and does not change. It is not the execution role of the sandbox that `environment_id` names. This field is null only for a session that was stored with no role, which no request can create.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockSession(
            string id,
            global::Anthropic.BetaManagedAgentsSessionStatus status,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string environmentId,
            global::System.Collections.Generic.Dictionary<string, string> metadata,
            global::Anthropic.BetaManagedAgentsBedrockSessionAgent agent,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionResource> resources,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsOutcomeEvaluationResource> outcomeEvaluations,
            global::Anthropic.BetaManagedAgentsSessionUsage usage,
            global::Anthropic.BetaManagedAgentsSessionStats stats,
            string workingDirectory,
            string? title,
            global::System.DateTime? archivedAt,
            string? resourceArn,
            global::Anthropic.BetaManagedAgentsCallerIdentity? createdBy,
            global::Anthropic.BetaManagedAgentsBudget? budget,
            global::Anthropic.BetaManagedAgentsBedrockExecutionIdentity? executionIdentity,
            string type = "session")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Status = status;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.EnvironmentId = environmentId ?? throw new global::System.ArgumentNullException(nameof(environmentId));
            this.Title = title;
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.Agent = agent ?? throw new global::System.ArgumentNullException(nameof(agent));
            this.Resources = resources ?? throw new global::System.ArgumentNullException(nameof(resources));
            this.OutcomeEvaluations = outcomeEvaluations ?? throw new global::System.ArgumentNullException(nameof(outcomeEvaluations));
            this.Usage = usage ?? throw new global::System.ArgumentNullException(nameof(usage));
            this.Stats = stats ?? throw new global::System.ArgumentNullException(nameof(stats));
            this.ArchivedAt = archivedAt;
            this.ResourceArn = resourceArn;
            this.CreatedBy = createdBy;
            this.WorkingDirectory = workingDirectory ?? throw new global::System.ArgumentNullException(nameof(workingDirectory));
            this.Budget = budget;
            this.ExecutionIdentity = executionIdentity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSession" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockSession()
        {
        }

    }
}