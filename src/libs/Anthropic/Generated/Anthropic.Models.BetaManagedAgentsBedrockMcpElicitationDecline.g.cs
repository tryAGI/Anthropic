
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The person said no. The tool call ends with an error result.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockMcpElicitationDecline
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"decline"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "decline";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockMcpElicitationDecline" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockMcpElicitationDecline(
            string type = "decline")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockMcpElicitationDecline" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockMcpElicitationDecline()
        {
        }

    }
}