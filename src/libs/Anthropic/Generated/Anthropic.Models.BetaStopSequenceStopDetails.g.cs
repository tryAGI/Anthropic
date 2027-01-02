
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The model wrote a stop sequence.
    /// </summary>
    public sealed partial class BetaStopSequenceStopDetails
    {
        /// <summary>
        /// Default Value: stop_sequence
        /// </summary>
        /// <default>"stop_sequence"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "stop_sequence";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaStopSequenceStopDetails" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: stop_sequence
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaStopSequenceStopDetails(
            string type = "stop_sequence")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaStopSequenceStopDetails" /> class.
        /// </summary>
        public BetaStopSequenceStopDetails()
        {
        }

    }
}