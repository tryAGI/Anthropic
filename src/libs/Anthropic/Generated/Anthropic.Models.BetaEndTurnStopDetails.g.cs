
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The model reached a natural stopping point.
    /// </summary>
    public sealed partial class BetaEndTurnStopDetails
    {
        /// <summary>
        /// Default Value: end_turn
        /// </summary>
        /// <default>"end_turn"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "end_turn";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaEndTurnStopDetails" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: end_turn
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaEndTurnStopDetails(
            string type = "end_turn")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaEndTurnStopDetails" /> class.
        /// </summary>
        public BetaEndTurnStopDetails()
        {
        }

    }
}