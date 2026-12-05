
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// MCP server connection through an Amazon Bedrock AgentCore gateway.<br/>
    /// Example: {"type":"aws_agentcore_gateway","name":"example-mcp","gateway_arn":"arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5"}
    /// </summary>
    public sealed partial class BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"aws_agentcore_gateway"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "aws_agentcore_gateway";

        /// <summary>
        /// Unique name for this server, referenced by mcp_toolset configurations. 1-255 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// ARN of the gateway. Each server of an agent names a different gateway.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gateway_arn")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string GatewayArn { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams" /> class.
        /// </summary>
        /// <param name="name">
        /// Unique name for this server, referenced by mcp_toolset configurations. 1-255 characters.
        /// </param>
        /// <param name="gatewayArn">
        /// ARN of the gateway. Each server of an agent names a different gateway.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams(
            string name,
            string gatewayArn,
            string type = "aws_agentcore_gateway")
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.GatewayArn = gatewayArn ?? throw new global::System.ArgumentNullException(nameof(gatewayArn));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams" /> class.
        /// </summary>
        public BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams()
        {
        }

    }
}