
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Parameters for sending a user message to the session.<br/>
    /// Example: {"type":"user.message","content":[{"type":"text","text":"Where is my order #1234?"}]}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockUserMessageEventParams
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"user.message"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user.message";

        /// <summary>
        /// Array of content blocks for the user message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockUserContentBlock> Content { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserMessageEventParams" /> class.
        /// </summary>
        /// <param name="content">
        /// Array of content blocks for the user message.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockUserMessageEventParams(
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockUserContentBlock> content,
            string type = "user.message")
        {
            this.Type = type;
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockUserMessageEventParams" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockUserMessageEventParams()
        {
        }

    }
}