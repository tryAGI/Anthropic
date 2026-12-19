#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Create Session<br/>
        /// Creates a session. In a session that has an `s3_mount` or `s3_object` resource, a request with `initial_events` tries to start the sandbox and does not wait for it: if the sandbox does not start, the session is still created. In such a session, `session.error` events report a failed mount or copy, or a `working_directory` that cannot be created, and can report other causes. Messages the session accepted in `initial_events` are kept if the sandbox does not start, so do not send them again. In a session with no S3 resource and no S3 skills folder, a request with `initial_events` can wait for the sandbox and fail if it does not start.
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in this header.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaManagedAgentsBedrockSession> BetaCreateBedrockSessionAsync(

            global::Anthropic.BetaManagedAgentsCreateBedrockSessionParams request,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Session<br/>
        /// Creates a session. In a session that has an `s3_mount` or `s3_object` resource, a request with `initial_events` tries to start the sandbox and does not wait for it: if the sandbox does not start, the session is still created. In such a session, `session.error` events report a failed mount or copy, or a `working_directory` that cannot be created, and can report other causes. Messages the session accepted in `initial_events` are kept if the sandbox does not start, so do not send them again. In a session with no S3 resource and no S3 skills folder, a request with `initial_events` can wait for the sandbox and fail if it does not start.
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in this header.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaManagedAgentsBedrockSession>> BetaCreateBedrockSessionAsResponseAsync(

            global::Anthropic.BetaManagedAgentsCreateBedrockSessionParams request,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Session<br/>
        /// Creates a session. In a session that has an `s3_mount` or `s3_object` resource, a request with `initial_events` tries to start the sandbox and does not wait for it: if the sandbox does not start, the session is still created. In such a session, `session.error` events report a failed mount or copy, or a `working_directory` that cannot be created, and can report other causes. Messages the session accepted in `initial_events` are kept if the sandbox does not start, so do not send them again. In a session with no S3 resource and no S3 skills folder, a request with `initial_events` can wait for the sandbox and fail if it does not start.
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in this header.
        /// </param>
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
        /// Enforced spend ceiling for the session. Omit to create an uncapped session. Every model the session can run (the agent's model and the model of each agent in its `multiagent` roster) must have a list price, or the request fails with a 400 error. If the service does not support this field, the request fails with a 400 error that names `budget`, and the session is not created. A retry does not help. A session created without this field has no spend ceiling, so send the request again without it only if you accept that.
        /// </param>
        /// <param name="executionIdentity">
        /// The IAM role that the session runs as, in your account, as an object: `{"type": "aws_role", "role_arn": "&lt;role ARN&gt;"}`. It is not the execution role of the sandbox that `environment_id` names. `role_arn` is the older name for this field. New code uses this field. A request with both fails with a 400 error. If the agent has a list of allowed roles, which no response shows, the role must be in that list, also when the session takes the agent's role, or the request fails with a 400 error. If that happens, use a new agent, which has no list.<br/>
        /// If you sign in as an IAM role, name the role here. If you leave out this field and `role_arn`, Amazon Bedrock can add a role, the session can take the agent's `execution_identity`, or the request can fail with a 400 error. To be sure of the role, name it.<br/>
        /// If you signed in through an identity provider (`person_actor`), you cannot name a role: a request that holds this field or `role_arn` fails. Amazon Bedrock can also refuse every agent operation, such as create agent and list agents. Leave out this field and `role_arn`, and send in `agent` only the ID of an agent that has an `execution_identity`. Only a caller that signs in as an IAM role can create that agent and give you its ID. The session runs as the agent's role. A create-session request on an agent with no role fails with a 400 error.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaManagedAgentsBedrockSession> BetaCreateBedrockSessionAsync(
            global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParams agent,
            string environmentId,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? roleArn = default,
            string? workingDirectory = default,
            string? title = default,
            global::System.Collections.Generic.Dictionary<string, string>? metadata = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionResourceParams>? resources = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionInitialEventParams>? initialEvents = default,
            global::Anthropic.BetaManagedAgentsBudget? budget = default,
            global::Anthropic.BetaManagedAgentsBedrockExecutionIdentityParams? executionIdentity = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}