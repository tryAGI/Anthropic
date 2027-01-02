
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The server paused the turn. The caller continues it by sending the request again with the response's content at the end of `messages` in an `assistant` message. That request also sends the token, or disables `resumption`.
    /// </summary>
    public sealed partial class BetaPauseStopDetails
    {
        /// <summary>
        /// Whether this stop has a token.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resumption")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaStopDetailsResumptionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaStopDetailsResumption Resumption { get; set; }

        /// <summary>
        /// Default Value: pause_turn
        /// </summary>
        /// <default>"pause_turn"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "pause_turn";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPauseStopDetails" /> class.
        /// </summary>
        /// <param name="resumption">
        /// Whether this stop has a token.
        /// </param>
        /// <param name="type">
        /// Default Value: pause_turn
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaPauseStopDetails(
            global::Anthropic.BetaStopDetailsResumption resumption,
            string type = "pause_turn")
        {
            this.Resumption = resumption;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPauseStopDetails" /> class.
        /// </summary>
        public BetaPauseStopDetails()
        {
        }

    }
}