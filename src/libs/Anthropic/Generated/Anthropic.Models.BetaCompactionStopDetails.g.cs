
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The server compacted the conversation.
    /// </summary>
    public sealed partial class BetaCompactionStopDetails
    {
        /// <summary>
        /// Default Value: compaction
        /// </summary>
        /// <default>"compaction"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "compaction";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCompactionStopDetails" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: compaction
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCompactionStopDetails(
            string type = "compaction")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCompactionStopDetails" /> class.
        /// </summary>
        public BetaCompactionStopDetails()
        {
        }

    }
}