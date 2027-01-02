
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A link that the MCP server asks the person to open. The MCP server writes both the link and the message, and the service checks the form of the link and its host, not the page that it leads to. Every AWS account shares that host, so the host does not show who made the link or where it leads. Treat the link and the message as untrusted content from the MCP server. Show the person the whole link and which MCP server asks (`mcp_server_name` on the `agent.mcp_elicitation` event). Do not fetch or open the link until the person chooses to. Open it in a browser view that neither your application nor a model can read.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockMcpElicitationUrlRequest
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"url"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "url";

        /// <summary>
        /// Plain text from the MCP server, at most 10,000 characters. Empty when the MCP server gave none. The service takes the link out of this text: a word that holds the link's host reads `[link removed]`, and the whole text reads `[link removed]` when another word holds a part of the link that can be secret. Show it as plain text. Do not turn any address in it into a clickable link.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// The link, an `https` address of at most 8,192 bytes on the host `bedrock-agentcore.{region}.amazonaws.com`, where `{region}` is the AWS Region in the gateway's `gateway_arn`, with no port, user name or password. Only the person who created the session can read it. Every other caller gets null: to get the link, your application must read this event while signed in as that person.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockMcpElicitationUrlRequest" /> class.
        /// </summary>
        /// <param name="message">
        /// Plain text from the MCP server, at most 10,000 characters. Empty when the MCP server gave none. The service takes the link out of this text: a word that holds the link's host reads `[link removed]`, and the whole text reads `[link removed]` when another word holds a part of the link that can be secret. Show it as plain text. Do not turn any address in it into a clickable link.
        /// </param>
        /// <param name="url">
        /// The link, an `https` address of at most 8,192 bytes on the host `bedrock-agentcore.{region}.amazonaws.com`, where `{region}` is the AWS Region in the gateway's `gateway_arn`, with no port, user name or password. Only the person who created the session can read it. Every other caller gets null: to get the link, your application must read this event while signed in as that person.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockMcpElicitationUrlRequest(
            string message,
            string? url,
            string type = "url")
        {
            this.Type = type;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Url = url;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockMcpElicitationUrlRequest" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockMcpElicitationUrlRequest()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaManagedAgentsBedrockMcpElicitationUrlRequest"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaManagedAgentsBedrockMcpElicitationUrlRequest FromMessage(string message)
        {
            return new BetaManagedAgentsBedrockMcpElicitationUrlRequest
            {
                Message = message,
            };
        }

    }
}