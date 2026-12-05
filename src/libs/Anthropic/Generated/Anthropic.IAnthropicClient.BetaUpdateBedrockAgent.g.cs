#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Update Agent
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in this header.
        /// </param>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaManagedAgentsBedrockAgent> BetaUpdateBedrockAgentAsync(
            string agentId,

            global::Anthropic.BetaManagedAgentsUpdateBedrockAgentParams request,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Agent
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in this header.
        /// </param>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaManagedAgentsBedrockAgent>> BetaUpdateBedrockAgentAsResponseAsync(
            string agentId,

            global::Anthropic.BetaManagedAgentsUpdateBedrockAgentParams request,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Agent
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in this header.
        /// </param>
        /// <param name="agentId"></param>
        /// <param name="version">
        /// The agent's current version, used to prevent concurrent overwrites. Obtain this value from a create or retrieve response. Must be at least 1 if specified. When supplied, the request fails if it does not match the server's current version; omit, or send null, to apply the update unconditionally.
        /// </param>
        /// <param name="name">
        /// Human-readable name. Must be non-empty. Omit to preserve. Cannot be cleared.
        /// </param>
        /// <param name="description">
        /// Description. Omit to preserve; send null to clear.
        /// </param>
        /// <param name="model">
        /// Model identifier. Amazon Bedrock takes an inference profile ID, such as `us.anthropic.claude-sonnet-5-5`. The prefix of the ID, such as `us.`, `eu.` or `global.`, decides where the model runs. Amazon Bedrock refuses these with a 400 error: a Claude model name (`claude-sonnet-5-5`), an ID with no geography prefix (`anthropic.claude-sonnet-5-5`) and an inference profile ARN. Send the inference profile ID as a string, or as `id` in an object. Full replacement. Omit to preserve. Cannot be cleared.
        /// </param>
        /// <param name="system">
        /// System prompt. Omit to preserve; send null to clear.
        /// </param>
        /// <param name="tools">
        /// Tool configurations available to the agent. Full replacement. Omit to preserve; send empty array or null to clear. Maximum 128. `web_fetch` and `web_search` are not supported on Amazon Bedrock: a `configs` entry that names either fails with a 400 error.
        /// </param>
        /// <param name="mcpServers">
        /// MCP servers. Full replacement. Omit to preserve; send empty array or `null` to clear. Names must be unique. Maximum 20. Every server must be referenced by an `mcp_toolset` in the agent's resulting `tools`; unreferenced servers are rejected.
        /// </param>
        /// <param name="skills">
        /// Folders of skills. Full replacement. Omit to preserve; send empty array or null to clear. Maximum 20.
        /// </param>
        /// <param name="metadata">
        /// Changes to the metadata. Set a key to a string to add or replace it, or to null to delete it. Omit this field to keep the metadata as it is. Do not set the whole field to null. It does not clear the metadata: the service either ignores the null or fails the request with a 400 error and saves nothing. To clear the metadata, set each key to null. The stored metadata is limited to 16 keys (up to 64 characters each) with values up to 512 characters.
        /// </param>
        /// <param name="multiagent">
        /// Multiagent orchestration configuration. Amazon Bedrock supports only the `coordinator` type: a request with any other type fails with a 400 error. Full replacement. Omit to preserve; send null to clear.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaManagedAgentsBedrockAgent> BetaUpdateBedrockAgentAsync(
            string agentId,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            int? version = default,
            string? name = default,
            string? description = default,
            global::Anthropic.BetaManagedAgentsBedrockModelParams? model = default,
            string? system = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockAgentToolParams>? tools = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsGatewayMCPServerParams>? mcpServers = default,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsSandboxSkillParams>? skills = default,
            object? metadata = default,
            global::Anthropic.BetaManagedAgentsBedrockMultiagentParams? multiagent = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}