
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Request parameters for creating a `session` on Amazon Bedrock.<br/>
    /// Example: {"agent":"agent_011CZkYpogX7uDKUyvBTophP","environment_id":"arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5","execution_identity":{"type":"aws_role","role_arn":"arn:aws:iam::111122223333:role/ExampleRole"},"title":"Claim 2291","resources":[{"type":"s3_mount","s3_uri":"s3://acme-agents/outputs/{session_id}/","region":"us-east-1","mount_path":"/mnt/outputs","mount_as":"read_write","is_output":true,"description":"The finished claim report"}],"initial_events":[{"type":"user.message","content":[{"type":"text","text":"Summarize claim 2291."}]}]}
    /// </summary>
    public sealed partial class BetaManagedAgentsCreateBedrockSessionParams
    {
        /// <summary>
        /// Agent identifier. Accepts the `agent` ID string, which pins the latest version for the session, or an `agent` object with both id and version specified.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParams Agent { get; set; }

        /// <summary>
        /// ARN of the sandbox where the session's built-in tools run. Up to 2048 printable ASCII characters, with no space and no `#`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EnvironmentId { get; set; }

        /// <summary>
        /// IAM role the session runs as, in your account. Up to 2048 characters. This is the older name for `execution_identity`, and every rule in that field's text applies to it. A request with both fields fails with a 400 error. An empty string does not leave this field out: the request fails with a 400 error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role_arn")]
        public string? RoleArn { get; set; }

        /// <summary>
        /// Absolute path in the sandbox where the session's built-in tools start. Up to 1024 printable ASCII characters, with no ".." segment. Defaults to `/mnt/workspace`, which null and an empty string also select.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("working_directory")]
        public string? WorkingDirectory { get; set; }

        /// <summary>
        /// Human-readable session title.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// Arbitrary key-value metadata attached to the session. Maximum 16 pairs, keys up to 64 chars, values up to 512 chars.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::System.Collections.Generic.Dictionary<string, string>? Metadata { get; set; }

        /// <summary>
        /// Resources for the session's sandbox. Maximum 8 `memory_store` entries, and 20 of the other types together. Null is treated as absent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resources")]
        public global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionResourceParams>? Resources { get; set; }

        /// <summary>
        /// Initial events to send to the `session` at creation, processed in order. Supports only `user.message` events. Maximum 50 events. Null is treated as absent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initial_events")]
        public global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionInitialEventParams>? InitialEvents { get; set; }

        /// <summary>
        /// Enforced spend ceiling for the session. Omit to create an uncapped session. Every model the session can run (the agent's model and the model of each agent in its `multiagent` roster) must have a list price, or the request fails with a 400 error. If the service does not support this field, the request fails with a 400 error that says `budget` is an unknown field, and the session is not created. A retry does not help. A session created without this field has no spend ceiling, so send the request again without it only if you accept that.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("budget")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsBudgetJsonConverter))]
        public global::Anthropic.BetaManagedAgentsBudget? Budget { get; set; }

        /// <summary>
        /// The IAM role that the session runs as, in your account, as an object: `{"type": "aws_role", "role_arn": "&lt;role ARN&gt;"}`. It is not the execution role of the sandbox that `environment_id` names. `role_arn` is the older name for this field. New code uses this field. A request with both fails with a 400 error. If the agent has a list of allowed roles, which no response shows, the role must be in that list, also when the session takes the agent's role, or the request fails with a 400 error. If that happens, use a new agent, which has no list.<br/>
        /// If you sign in as an IAM role, name the role here. If you leave out this field and `role_arn`, Amazon Bedrock can add a role, the session can take the agent's `execution_identity`, or the request can fail with a 400 error. To be sure of the role, name it.<br/>
        /// If you signed in through an identity provider (`person_actor`), you cannot name a role: a request that holds this field or `role_arn` fails. Amazon Bedrock can also refuse every agent operation, such as create agent and list agents. Leave out this field and `role_arn`, and send in `agent` only the ID of an agent that has an `execution_identity`. Only a caller that signs in as an IAM role can create that agent and give you its ID. The session runs as the agent's role. A create-session request on an agent with no role fails with a 400 error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_identity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsBedrockExecutionIdentityParamsJsonConverter))]
        public global::Anthropic.BetaManagedAgentsBedrockExecutionIdentityParams? ExecutionIdentity { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsCreateBedrockSessionParams" /> class.
        /// </summary>
        /// <param name="agent">
        /// Agent identifier. Accepts the `agent` ID string, which pins the latest version for the session, or an `agent` object with both id and version specified.
        /// </param>
        /// <param name="environmentId">
        /// ARN of the sandbox where the session's built-in tools run. Up to 2048 printable ASCII characters, with no space and no `#`.
        /// </param>
        /// <param name="roleArn">
        /// IAM role the session runs as, in your account. Up to 2048 characters. This is the older name for `execution_identity`, and every rule in that field's text applies to it. A request with both fields fails with a 400 error. An empty string does not leave this field out: the request fails with a 400 error.
        /// </param>
        /// <param name="workingDirectory">
        /// Absolute path in the sandbox where the session's built-in tools start. Up to 1024 printable ASCII characters, with no ".." segment. Defaults to `/mnt/workspace`, which null and an empty string also select.
        /// </param>
        /// <param name="title">
        /// Human-readable session title.
        /// </param>
        /// <param name="metadata">
        /// Arbitrary key-value metadata attached to the session. Maximum 16 pairs, keys up to 64 chars, values up to 512 chars.
        /// </param>
        /// <param name="resources">
        /// Resources for the session's sandbox. Maximum 8 `memory_store` entries, and 20 of the other types together. Null is treated as absent.
        /// </param>
        /// <param name="initialEvents">
        /// Initial events to send to the `session` at creation, processed in order. Supports only `user.message` events. Maximum 50 events. Null is treated as absent.
        /// </param>
        /// <param name="budget">
        /// Enforced spend ceiling for the session. Omit to create an uncapped session. Every model the session can run (the agent's model and the model of each agent in its `multiagent` roster) must have a list price, or the request fails with a 400 error. If the service does not support this field, the request fails with a 400 error that says `budget` is an unknown field, and the session is not created. A retry does not help. A session created without this field has no spend ceiling, so send the request again without it only if you accept that.
        /// </param>
        /// <param name="executionIdentity">
        /// The IAM role that the session runs as, in your account, as an object: `{"type": "aws_role", "role_arn": "&lt;role ARN&gt;"}`. It is not the execution role of the sandbox that `environment_id` names. `role_arn` is the older name for this field. New code uses this field. A request with both fails with a 400 error. If the agent has a list of allowed roles, which no response shows, the role must be in that list, also when the session takes the agent's role, or the request fails with a 400 error. If that happens, use a new agent, which has no list.<br/>
        /// If you sign in as an IAM role, name the role here. If you leave out this field and `role_arn`, Amazon Bedrock can add a role, the session can take the agent's `execution_identity`, or the request can fail with a 400 error. To be sure of the role, name it.<br/>
        /// If you signed in through an identity provider (`person_actor`), you cannot name a role: a request that holds this field or `role_arn` fails. Amazon Bedrock can also refuse every agent operation, such as create agent and list agents. Leave out this field and `role_arn`, and send in `agent` only the ID of an agent that has an `execution_identity`. Only a caller that signs in as an IAM role can create that agent and give you its ID. The session runs as the agent's role. A create-session request on an agent with no role fails with a 400 error.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsCreateBedrockSessionParams(
            global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParams agent,
            string environmentId,
            string? roleArn,
            string? workingDirectory,
            string? title,
            global::System.Collections.Generic.Dictionary<string, string>? metadata,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionResourceParams>? resources,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionInitialEventParams>? initialEvents,
            global::Anthropic.BetaManagedAgentsBudget? budget,
            global::Anthropic.BetaManagedAgentsBedrockExecutionIdentityParams? executionIdentity)
        {
            this.Agent = agent;
            this.EnvironmentId = environmentId ?? throw new global::System.ArgumentNullException(nameof(environmentId));
            this.RoleArn = roleArn;
            this.WorkingDirectory = workingDirectory;
            this.Title = title;
            this.Metadata = metadata;
            this.Resources = resources;
            this.InitialEvents = initialEvents;
            this.Budget = budget;
            this.ExecutionIdentity = executionIdentity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsCreateBedrockSessionParams" /> class.
        /// </summary>
        public BetaManagedAgentsCreateBedrockSessionParams()
        {
        }

    }
}