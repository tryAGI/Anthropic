
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Cumulative token usage for a `session` in the list of sessions on Amazon Bedrock: the input and output token counts only. Retrieve the session to read the other counts.<br/>
    /// Example: {"input_tokens":0,"output_tokens":0}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockSessionListItemUsage
    {
        /// <summary>
        /// Total input tokens consumed across all turns.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens")]
        public long? InputTokens { get; set; }

        /// <summary>
        /// Total output tokens generated across all turns.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_tokens")]
        public long? OutputTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionListItemUsage" /> class.
        /// </summary>
        /// <param name="inputTokens">
        /// Total input tokens consumed across all turns.
        /// </param>
        /// <param name="outputTokens">
        /// Total output tokens generated across all turns.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockSessionListItemUsage(
            long? inputTokens,
            long? outputTokens)
        {
            this.InputTokens = inputTokens;
            this.OutputTokens = outputTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionListItemUsage" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockSessionListItemUsage()
        {
        }

    }
}